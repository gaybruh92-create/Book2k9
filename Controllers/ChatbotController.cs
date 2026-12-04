using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Bookstore2k9.Models.ViewModels;
using Bookstore2k9.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Bookstore2k9.Controllers;

public class ChatbotController : Controller
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static readonly NumberFormatInfo ViPriceFormat = new()
    {
        NumberGroupSeparator = ".",
        NumberDecimalDigits = 0
    };

    private static readonly Dictionary<string, (string Label, string[] Slugs)> ExamBlocks =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["A00"] = ("Khối A00 (Toán - Vật Lí - Hóa Học)", ["toan", "vat-li", "vat-ly", "hoa-hoc"]),
            ["A01"] = ("Khối A01 (Toán - Vật Lí - Tiếng Anh)", ["toan", "vat-li", "vat-ly", "tieng-anh"]),
            ["B00"] = ("Khối B00 (Toán - Hóa Học - Sinh Học)", ["toan", "hoa-hoc", "sinh-hoc"]),
            ["D01"] = ("Khối D01 (Toán - Ngữ Văn - Tiếng Anh)", ["toan", "ngu-van", "van", "tieng-anh"]),
            ["C00"] = ("Khối C00 (Ngữ Văn - Lịch Sử - Địa Lí)", ["ngu-van", "van", "lich-su", "dia-li", "dia-ly"])
        };

    private static readonly (string Slug, string DisplayName, string Pattern)[] SubjectRules =
    [
        ("toan", "Toán", @"\btoan\b(?!\s*(?:bo|dien|phan|quoc|the|van))"),
        ("vat-li", "Vật Lí", @"\b(vat\s*l[iy]|mon\s*l[iy]|sach\s*l[iy])\b"),
        ("hoa-hoc", "Hóa Học", @"\b(hoa\s*hoc|mon\s*hoa|sach\s*hoa|de\s*hoa|on\s*hoa|hoa\s*12|ly\s+hoa|hoa\s+sinh)\b"),
        ("sinh-hoc", "Sinh Học", @"\b(sinh\s*hoc|mon\s*sinh|sach\s*sinh)\b"),
        ("ngu-van", "Ngữ Văn", @"\b(ngu\s*van|mon\s*van|sach\s*van(?!\s*(?:dung|ban)))\b"),
        ("lich-su", "Lịch Sử", @"\b(lich\s*su|mon\s*su|sach\s*su(?!\s*dung))\b"),
        ("dia-li", "Địa Lí", @"\b(dia\s*l[iy]|mon\s*dia|sach\s*dia)\b"),
        ("tieng-anh", "Tiếng Anh", @"\b(tieng\s*anh|anh\s*van|mon\s*anh|sach\s*anh)\b")
    ];

    private readonly AppDbContext _context;
    private readonly SiteInfoService _siteInfo;
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ChatbotController> _logger;

    public ChatbotController(
        AppDbContext context,
        SiteInfoService siteInfo,
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory,
        IMemoryCache cache,
        ILogger<ChatbotController> logger)
    {
        _context = context;
        _siteInfo = siteInfo;
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Ask()
    {
        var message = await ReadUserMessageAsync();
        if (string.IsNullOrWhiteSpace(message))
        {
            return Json(new ChatbotAskResponse
            {
                Reply = "Bạn hãy nhập môn học, khối thi (vd: Khối A00), mục tiêu điểm hoặc loại tài liệu bạn đang tìm để mình tư vấn ngay nhé!",
                Mode = "smart-local",
                SuggestedPrompts = ["Tư vấn sách Toán 9+", "Tìm tài liệu Tiếng Anh", "Cách đặt giữ sách cũ", "Tư vấn sách Khối A00"]
            });
        }

        message = message.Trim();
        if (message.Length > 500)
        {
            message = message[..500];
        }

        var snapshot = await GetCatalogSnapshotAsync();
        var books = snapshot.Books;
        var usedBooks = snapshot.UsedBooks;
        var documents = snapshot.Documents;
        var siteSetting = snapshot.SiteSetting;

        var geminiKey = _configuration["GeminiApiKey"]?.Trim();
        if (!string.IsNullOrWhiteSpace(geminiKey))
        {
            var geminiResponse = await TryAskGeminiAsync(geminiKey, message, books, usedBooks, documents, siteSetting);
            if (geminiResponse != null)
            {
                return Json(geminiResponse);
            }
        }

        var localResponse = BuildSmartLocalResponse(message, books, usedBooks, documents, siteSetting);
        return Json(localResponse);
    }

    private async Task<ChatbotCatalogSnapshot> GetCatalogSnapshotAsync()
    {
        return await _cache.GetOrCreateAsync("bs_chatbot_catalog_v1", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);

            var books = await _context.Books
                .AsNoTracking()
                .Where(b => b.IsActive)
                .OrderByDescending(b => b.IsFeatured)
                .ThenByDescending(b => b.RatingScore)
                .ThenByDescending(b => b.CreatedAt)
                .Select(b => new Book
                {
                    Id = b.Id,
                    Title = b.Title,
                    TargetLevel = b.TargetLevel,
                    TargetAudience = b.TargetAudience,
                    OriginalPrice = b.OriginalPrice,
                    SalePrice = b.SalePrice,
                    ImageUrl = b.ImageUrl,
                    IsFeatured = b.IsFeatured,
                    RatingScore = b.RatingScore,
                    CategoryId = b.CategoryId,
                    Category = b.Category == null ? null : new Category
                    {
                        Name = b.Category.Name,
                        Slug = b.Category.Slug
                    }
                })
                .ToListAsync();

            var usedBooks = await _context.UsedBooks
                .AsNoTracking()
                .Where(u => !u.IsSold)
                .OrderBy(u => u.IsReserved)
                .ThenBy(u => u.SalePrice)
                .Select(u => new UsedBook
                {
                    Id = u.Id,
                    Title = u.Title,
                    Condition = u.Condition,
                    OriginalPrice = u.OriginalPrice,
                    SalePrice = u.SalePrice,
                    ImageUrl = u.ImageUrl,
                    IsReserved = u.IsReserved,
                    CategoryId = u.CategoryId,
                    Category = u.Category == null ? null : new Category
                    {
                        Name = u.Category.Name,
                        Slug = u.Category.Slug
                    }
                })
                .ToListAsync();

            var documents = await _context.Documents
                .AsNoTracking()
                .Where(d => d.IsActive)
                .OrderByDescending(d => d.DownloadCount)
                .ThenByDescending(d => d.CreatedAt)
                .Select(d => new Document
                {
                    Id = d.Id,
                    Title = d.Title,
                    FileType = d.FileType,
                    DownloadCount = d.DownloadCount,
                    CategoryId = d.CategoryId,
                    Category = d.Category == null ? null : new Category
                    {
                        Name = d.Category.Name,
                        Slug = d.Category.Slug
                    }
                })
                .ToListAsync();

            var siteSetting = await _siteInfo.GetSettingsAsync();
            return new ChatbotCatalogSnapshot(books, usedBooks, documents, siteSetting);
        }) ?? new ChatbotCatalogSnapshot([], [], [], new SiteSetting());
    }

    private async Task<string> ReadUserMessageAsync()
    {
        if (Request.HasFormContentType)
        {
            var form = await Request.ReadFormAsync();
            return form["message"].ToString();
        }

        if (Request.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true)
        {
            try
            {
                var body = await JsonSerializer.DeserializeAsync<ChatbotAskRequest>(Request.Body, JsonOpts);
                return body?.Message ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        return Request.Query["message"].ToString();
    }

    private async Task<ChatbotAskResponse?> TryAskGeminiAsync(
        string apiKey,
        string userMessage,
        List<Book> books,
        List<UsedBook> usedBooks,
        List<Document> documents,
        SiteSetting siteSetting)
    {
        try
        {
            var model = _configuration["GeminiModel"];
            if (string.IsNullOrWhiteSpace(model)) model = "gemini-2.0-flash";

            var catalogContext = new
            {
                books = books.Take(24).Select(b => new
                {
                    key = $"B{b.Id}",
                    b.Title,
                    category = b.Category?.Name,
                    b.TargetLevel,
                    b.SalePrice,
                    b.IsFeatured,
                    b.TargetAudience
                }),
                usedBooks = usedBooks.Take(15).Select(u => new
                {
                    key = $"U{u.Id}",
                    u.Title,
                    category = u.Category?.Name,
                    u.Condition,
                    u.SalePrice,
                    u.IsReserved
                }),
                documents = documents.Take(15).Select(d => new
                {
                    key = $"D{d.Id}",
                    d.Title,
                    category = d.Category?.Name,
                    d.FileType,
                    d.DownloadCount
                }),
                contact = new
                {
                    siteSetting.Hotline,
                    siteSetting.Email,
                    siteSetting.Address,
                    siteSetting.ZaloUrl,
                    facebookUrl = string.IsNullOrWhiteSpace(siteSetting.FacebookUrl) ? siteSetting.FanpageUrl : siteSetting.FacebookUrl
                }
            };

            var systemPrompt =
                "Bạn là Trợ lý AI Bookstore chuyên tư vấn sách luyện thi THPT GDPT 2018 cho học sinh 2k9 tại Việt Nam. " +
                "Hãy trả lời ngắn gọn, thân thiện (2-4 câu), dùng đúng dữ liệu từ catalog được cung cấp, KHÔNG tự bịa tên sách hay giá bán. " +
                "Trả về JSON đúng schema: { \"reply\": string, \"recommendedKeys\": string[], \"includeContact\": boolean } với tối đa 3 mã trong recommendedKeys (dạng B1, U2, D3).";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[]
                        {
                            new
                            {
                                text = $"{systemPrompt}\n\nCATALOG:\n{JsonSerializer.Serialize(catalogContext, JsonOpts)}\n\nCÂU HỎI HỌC SINH:\n{userMessage}"
                            }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.4,
                    maxOutputTokens = 450,
                    responseMimeType = "application/json"
                }
            };

            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(12);

            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(model)}:generateContent?key={Uri.EscapeDataString(apiKey)}";
            using var content = new StringContent(JsonSerializer.Serialize(payload, JsonOpts), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(endpoint, content);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Gemini API returned status {StatusCode}. Falling back to local advisor.", response.StatusCode);
                return null;
            }

            var rawJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(rawJson);
            if (!doc.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
            {
                return null;
            }

            var textPart = candidates[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            if (string.IsNullOrWhiteSpace(textPart)) return null;

            var parsed = JsonSerializer.Deserialize<GeminiStructuredReply>(textPart, JsonOpts);
            if (parsed == null || string.IsNullOrWhiteSpace(parsed.Reply)) return null;

            var cards = HydrateCardsByKeys(parsed.RecommendedKeys, books, usedBooks, documents);
            if (parsed.IncludeContact || cards.Count == 0 && IsContactIntent(NormalizeText(userMessage)))
            {
                cards = BuildContactCards(siteSetting);
            }

            return new ChatbotAskResponse
            {
                Reply = parsed.Reply.Trim(),
                Mode = "gemini",
                Items = cards.Take(3).ToList(),
                SuggestedPrompts = ["Sách lấy gốc cho người mới", "Tìm sách cũ pass rẻ", "Tải tài liệu PDF miễn phí"]
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Gemini API call failed. Falling back to smart local engine.");
            return null;
        }
    }

    private ChatbotAskResponse BuildSmartLocalResponse(
        string originalMessage,
        List<Book> books,
        List<UsedBook> usedBooks,
        List<Document> documents,
        SiteSetting siteSetting)
    {
        var norm = NormalizeText(originalMessage);
        var detectedBlock = DetectExamBlock(norm);
        var detectedSubjects = DetectSubjects(norm);
        var maxBudget = DetectBudget(norm);
        var goal = DetectGoal(norm);

        var isContact = IsContactIntent(norm);
        var isReserveGuide = Regex.IsMatch(norm, @"\b(cach|huong\s*dan|lam\s*sao)\b.*\b(dat\s*giu|giu\s*sach|giu\s*24h|sach\s*cu)\b")
                             || Regex.IsMatch(norm, @"\bdat\s*giu\s*sach\s*cu\b");
        var isUsedBook = Regex.IsMatch(norm, @"\b(sach\s*cu|pass\s*re|pass\s*sach|thanh\s*ly|mua\s*lai)\b");
        var isDocument = Regex.IsMatch(norm, @"\b(tai\s*lieu|pdf|de\s*thi|cong\s*thuc|so\s*tay|mien\s*phi|drive)\b");

        if (isReserveGuide)
        {
            var available = usedBooks.Where(u => !u.IsReserved).Take(3).ToList();
            if (available.Count == 0) available = usedBooks.Take(3).ToList();
            return new ChatbotAskResponse
            {
                Reply = "Để **đặt giữ sách cũ 24h**:\n1. Vào mục **Sách cũ** và chọn cuốn bạn ưng ý để xem ảnh chụp thực tế.\n2. Bấm **Đặt giữ sách 24h** rồi nhập Tên + SĐT/Zalo (nếu đã đăng nhập tài khoản học viên sẽ tự động điền).\n3. Bookstore sẽ giữ sách cho bạn trong 24h để chốt đơn qua Zalo/Facebook!",
                Mode = "smart-local",
                Items = available.Select(ToUsedBookCard).ToList(),
                SuggestedPrompts = ["Tìm sách cũ pass rẻ", "Tư vấn sách Toán 9+", "Liên hệ Zalo tư vấn"]
            };
        }

        if (isContact && !isUsedBook && !isDocument && detectedSubjects.Count == 0 && detectedBlock == null)
        {
            var fbUrl = string.IsNullOrWhiteSpace(siteSetting.FacebookUrl) ? siteSetting.FanpageUrl : siteSetting.FacebookUrl;
            return new ChatbotAskResponse
            {
                Reply = $"Bạn có thể liên hệ trực tiếp đội ngũ **{siteSetting.ContactTitle}** qua Hotline/Zalo **{siteSetting.Hotline}** hoặc Email **{siteSetting.Email}** (hoặc quét mã QR tại trang Liên hệ nhé!).",
                Mode = "smart-local",
                Items = BuildContactCards(siteSetting),
                SuggestedPrompts = ["Tư vấn sách Khối A00", "Tìm sách cũ pass rẻ", "Tải tài liệu PDF miễn phí"]
            };
        }

        if (isUsedBook)
        {
            return BuildUsedBookResponse(usedBooks, detectedBlock, detectedSubjects, maxBudget);
        }

        if (isDocument)
        {
            return BuildDocumentResponse(documents, detectedBlock, detectedSubjects);
        }

        return BuildBookResponse(norm, books, detectedBlock, detectedSubjects, goal, maxBudget);
    }

    private ChatbotAskResponse BuildUsedBookResponse(
        List<UsedBook> usedBooks,
        string? blockCode,
        List<(string Slug, string DisplayName)> subjects,
        decimal? maxBudget)
    {
        IEnumerable<UsedBook> filtered = usedBooks;
        filtered = FilterBySubjectOrBlock(filtered, u => u.Category?.Slug, blockCode, subjects);

        var budgetRelaxed = false;
        if (maxBudget.HasValue)
        {
            var underBudget = filtered.Where(u => u.SalePrice <= maxBudget.Value).ToList();
            if (underBudget.Count > 0)
            {
                filtered = underBudget;
            }
            else if (filtered.Any())
            {
                budgetRelaxed = true;
            }
        }

        var selected = filtered.OrderBy(u => u.IsReserved).ThenBy(u => u.SalePrice).Take(3).ToList();
        if (selected.Count == 0 && usedBooks.Count > 0)
        {
            selected = usedBooks.Take(3).ToList();
            return new ChatbotAskResponse
            {
                Reply = "Hiện chưa có sách cũ đúng môn bạn vừa hỏi, nhưng mình gợi ý 3 đầu **sách cũ pass giá mềm** đang còn sẵn trên kệ để bạn tham khảo nhé!",
                Mode = "smart-local",
                Items = selected.Select(ToUsedBookCard).ToList(),
                SuggestedPrompts = ["Tư vấn sách Khối A00", "Tải tài liệu PDF miễn phí", "Liên hệ Zalo tư vấn"]
            };
        }

        if (selected.Count == 0)
        {
            return new ChatbotAskResponse
            {
                Reply = "Hiện tại các đầu sách cũ đã được đặt hết. Bạn có thể xem tủ sách mới ưu đãi hoặc nhắn Zalo để nhận thông báo khi có bạn pass sách mới nhé!",
                Mode = "smart-local",
                SuggestedPrompts = ["Tư vấn sách Khối A00", "Sách lấy gốc cho người mới", "Liên hệ Zalo tư vấn"]
            };
        }

        var budgetNote = budgetRelaxed && maxBudget.HasValue
            ? $" (hiện chưa có cuốn đúng dưới {FormatPrice(maxBudget.Value)}, bạn xem các cuốn giá tốt nhất bên dưới nhé)"
            : maxBudget.HasValue
                ? $" trong tầm giá dưới {FormatPrice(maxBudget.Value)}"
                : string.Empty;

        return new ChatbotAskResponse
        {
            Reply = $"Mình tìm thấy **{selected.Count} cuốn sách cũ pass rẻ**{budgetNote} đang còn hàng cho bạn! Bấm **Xem / Mua ngay** để xem ảnh chụp thực tế và đặt giữ 24h nhé.",
            Mode = "smart-local",
            Items = selected.Select(ToUsedBookCard).ToList(),
            SuggestedPrompts = ["Sách lấy gốc cho người mới", "Tải tài liệu PDF miễn phí", "Liên hệ Zalo tư vấn"]
        };
    }

    private ChatbotAskResponse BuildDocumentResponse(
        List<Document> documents,
        string? blockCode,
        List<(string Slug, string DisplayName)> subjects)
    {
        IEnumerable<Document> filtered = documents;
        filtered = FilterBySubjectOrBlock(filtered, d => d.Category?.Slug, blockCode, subjects);

        var selected = filtered.OrderByDescending(d => d.DownloadCount).Take(3).ToList();
        var fallbackNote = string.Empty;
        if (selected.Count == 0 && documents.Count > 0)
        {
            selected = documents.Take(3).ToList();
            fallbackNote = " (tài liệu hot nhất toàn kho hiện tại)";
        }

        if (selected.Count == 0)
        {
            return new ChatbotAskResponse
            {
                Reply = "Bạn có thể mở mục Kho tài liệu PDF trên thanh menu để tải trọn bộ đề thi và công thức miễn phí nhé!",
                Mode = "smart-local",
                SuggestedPrompts = ["Tư vấn sách Khối A00", "Tìm sách cũ pass rẻ"]
            };
        }

        var scopeLabel = subjects.Count > 0
            ? $"môn **{string.Join(", ", subjects.Select(s => s.DisplayName))}**"
            : blockCode != null
                ? $"**Khối {blockCode}**"
                : "ôn thi THPT 2k9";

        return new ChatbotAskResponse
        {
            Reply = $"Đây là **{selected.Count} bộ tài liệu PDF miễn phí**{fallbackNote} cực chất cho {scopeLabel}. Bạn bấm nút bên dưới để mở link tải Drive ngay nhé!",
            Mode = "smart-local",
            Items = selected.Select(ToDocumentCard).ToList(),
            SuggestedPrompts = ["Tư vấn sách Khối A00", "Sách lấy gốc cho người mới", "Tìm sách cũ pass rẻ"]
        };
    }

    private ChatbotAskResponse BuildBookResponse(
        string norm,
        List<Book> books,
        string? blockCode,
        List<(string Slug, string DisplayName)> subjects,
        string? goal,
        decimal? maxBudget)
    {
        var isGreetingOnly = Regex.IsMatch(norm, @"^(xin\s*chao|chao|hello|hi|hey|alo|tu\s*van|giup\s*minh)\b")
                             && blockCode == null && subjects.Count == 0 && goal == null && maxBudget == null;

        if (isGreetingOnly)
        {
            var topFeatured = books.Take(3).ToList();
            return new ChatbotAskResponse
            {
                Reply = "Chào bạn! Mình là Trợ lý Bookstore. Bạn đang ôn **Khối thi** nào (A00, A01, B00, D01, C00), cần **sách Toán 9+ / lấy gốc**, hay tìm **sách cũ & PDF miễn phí**? Dưới đây là 3 đầu sách nổi bật nhất:",
                Mode = "smart-local",
                Items = topFeatured.Select(ToBookCard).ToList(),
                SuggestedPrompts = ["Tư vấn sách Khối A00", "Sách lấy gốc cho người mới", "Tìm sách cũ pass rẻ", "Tải tài liệu PDF miễn phí"]
            };
        }

        IEnumerable<Book> candidates = books;
        candidates = FilterBySubjectOrBlock(candidates, b => b.Category?.Slug, blockCode, subjects);

        var candidateList = candidates.ToList();
        if (candidateList.Count == 0)
        {
            candidateList = books;
        }

        if (goal == "beginner")
        {
            var beginnerMatches = candidateList.Where(b =>
            {
                var text = NormalizeText($"{b.TargetLevel} {b.Title} {b.TargetAudience}");
                return text.Contains("goc") || text.Contains("nen tang") || text.Contains("tong on") || text.Contains("co ban");
            }).ToList();

            if (beginnerMatches.Count > 0)
            {
                candidateList = beginnerMatches;
            }
        }
        else if (goal == "advanced")
        {
            var advMatches = candidateList.Where(b =>
            {
                var text = NormalizeText($"{b.TargetLevel} {b.Title} {b.TargetAudience}");
                return text.Contains("9+") || text.Contains("van dung cao") || text.Contains("nang cao") || text.Contains("chinh phuc");
            }).ToList();

            if (advMatches.Count > 0)
            {
                candidateList = advMatches;
            }
        }

        var budgetRelaxed = false;
        if (maxBudget.HasValue)
        {
            var affordable = candidateList.Where(b => b.SalePrice <= maxBudget.Value).ToList();
            if (affordable.Count > 0)
            {
                candidateList = affordable;
            }
            else
            {
                budgetRelaxed = true;
            }
        }

        // If ExamBlock selected without forcing a single subject, pick 1 top book per subject in the block first
        List<Book> selected;
        if (blockCode != null && subjects.Count == 0 && ExamBlocks.TryGetValue(blockCode, out var blockInfo))
        {
            selected = candidateList
                .OrderByDescending(b => b.IsFeatured)
                .ThenByDescending(b => b.RatingScore)
                .GroupBy(b => b.CategoryId)
                .Select(g => g.First())
                .Take(3)
                .ToList();

            if (selected.Count < 3)
            {
                var chosenIds = selected.Select(x => x.Id).ToHashSet();
                selected.AddRange(candidateList.Where(b => !chosenIds.Contains(b.Id)).Take(3 - selected.Count));
            }
        }
        else
        {
            selected = candidateList
                .OrderByDescending(b => ScoreBookRelevance(b, norm))
                .ThenByDescending(b => b.IsFeatured)
                .ThenByDescending(b => b.RatingScore)
                .Take(3)
                .ToList();
        }

        var parts = new List<string>();
        if (blockCode != null && ExamBlocks.TryGetValue(blockCode, out var info))
        {
            parts.Add($"**{info.Label}**");
        }
        else if (subjects.Count > 0)
        {
            parts.Add($"môn **{string.Join(", ", subjects.Select(s => s.DisplayName))}**");
        }

        if (goal == "beginner") parts.Add("mục tiêu **lấy gốc / xây nền tảng chắc**");
        else if (goal == "advanced") parts.Add("mục tiêu **vận dụng cao 9+**");

        if (maxBudget.HasValue)
        {
            parts.Add(budgetRelaxed
                ? $"*(chưa có sách dưới {FormatPrice(maxBudget.Value)}, gợi ý mức giá gần nhất)*"
                : $"ngân sách **dưới {FormatPrice(maxBudget.Value)}**");
        }

        var summaryPhrase = parts.Count > 0 ? string.Join(", ", parts) : "nhu cầu bạn vừa mô tả";
        var replyText = selected.Count > 0
            ? $"Dựa trên {summaryPhrase}, mình gợi ý **{selected.Count} đầu sách phù hợp nhất** bên dưới. Bấm **Xem / Mua ngay** để đọc mục lục và xem trang mẫu nhé!"
            : "Hiện tại tủ sách chưa có đầu sách khớp hoàn toàn, bạn có thể nhắn qua Zalo/Facebook để admin gợi ý chi tiết hơn nhé!";

        return new ChatbotAskResponse
        {
            Reply = replyText,
            Mode = "smart-local",
            Items = selected.Select(ToBookCard).ToList(),
            SuggestedPrompts = blockCode != null
                ? ["Tải tài liệu PDF miễn phí", "Tìm sách cũ pass rẻ", "Liên hệ Zalo tư vấn"]
                : ["Tư vấn sách Khối A00", "Sách lấy gốc cho người mới", "Tìm sách cũ pass rẻ"]
        };
    }

    private static IEnumerable<T> FilterBySubjectOrBlock<T>(
        IEnumerable<T> source,
        Func<T, string?> getSlug,
        string? blockCode,
        List<(string Slug, string DisplayName)> subjects)
    {
        if (subjects.Count > 0)
        {
            var wantedSlugs = subjects.SelectMany(s => ExpandSlugVariants(s.Slug)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            return source.Where(item =>
            {
                var slug = getSlug(item);
                return !string.IsNullOrWhiteSpace(slug) && wantedSlugs.Contains(slug);
            });
        }

        if (!string.IsNullOrWhiteSpace(blockCode) && ExamBlocks.TryGetValue(blockCode, out var blockInfo))
        {
            var wantedSlugs = blockInfo.Slugs.ToHashSet(StringComparer.OrdinalIgnoreCase);
            return source.Where(item =>
            {
                var slug = getSlug(item);
                return !string.IsNullOrWhiteSpace(slug) && wantedSlugs.Contains(slug);
            });
        }

        return source;
    }

    private static IEnumerable<string> ExpandSlugVariants(string slug) => slug switch
    {
        "vat-li" => ["vat-li", "vat-ly"],
        "dia-li" => ["dia-li", "dia-ly"],
        "ngu-van" => ["ngu-van", "van"],
        _ => [slug]
    };

    private static int ScoreBookRelevance(Book book, string normQuery)
    {
        var score = 0;
        var titleNorm = NormalizeText(book.Title);
        var tokens = normQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(t => t.Length >= 2)
            .Distinct();

        foreach (var token in tokens)
        {
            if (titleNorm.Contains(token)) score += 2;
        }
        return score;
    }

    private static List<ChatbotCardDto> HydrateCardsByKeys(
        List<string>? keys,
        List<Book> books,
        List<UsedBook> usedBooks,
        List<Document> documents)
    {
        var result = new List<ChatbotCardDto>();
        if (keys == null || keys.Count == 0) return result;

        foreach (var rawKey in keys.Take(5))
        {
            if (string.IsNullOrWhiteSpace(rawKey) || rawKey.Length < 2) continue;
            var prefix = char.ToUpperInvariant(rawKey[0]);
            if (!int.TryParse(rawKey[1..], out var id)) continue;

            switch (prefix)
            {
                case 'B':
                    var book = books.FirstOrDefault(b => b.Id == id);
                    if (book != null) result.Add(ToBookCard(book));
                    break;
                case 'U':
                    var used = usedBooks.FirstOrDefault(u => u.Id == id);
                    if (used != null) result.Add(ToUsedBookCard(used));
                    break;
                case 'D':
                    var doc = documents.FirstOrDefault(d => d.Id == id);
                    if (doc != null) result.Add(ToDocumentCard(doc));
                    break;
            }
        }

        return result;
    }

    private static List<ChatbotCardDto> BuildContactCards(SiteSetting site)
    {
        var facebookUrl = string.IsNullOrWhiteSpace(site.FacebookUrl) ? site.FanpageUrl : site.FacebookUrl;
        var list = new List<ChatbotCardDto>();

        if (!string.IsNullOrWhiteSpace(site.ZaloUrl))
        {
            list.Add(new ChatbotCardDto
            {
                Type = "contact",
                Id = 1,
                Title = "Tư vấn qua Zalo trực tiếp",
                Subtitle = $"Hotline: {site.Hotline}",
                PriceText = "Phản hồi nhanh",
                ImageUrl = string.IsNullOrWhiteSpace(site.ZaloQrImageUrl) ? "/images/placeholder-book.svg" : site.ZaloQrImageUrl,
                Url = site.ZaloUrl,
                ActionLabel = "Mở Zalo ngay",
                Badge = "Zalo"
            });
        }

        if (!string.IsNullOrWhiteSpace(facebookUrl))
        {
            list.Add(new ChatbotCardDto
            {
                Type = "contact",
                Id = 2,
                Title = "Nhắn tin Facebook / Fanpage",
                Subtitle = site.Email,
                PriceText = "Hỗ trợ 2k9",
                ImageUrl = string.IsNullOrWhiteSpace(site.FacebookQrImageUrl) ? "/images/placeholder-book.svg" : site.FacebookQrImageUrl,
                Url = facebookUrl,
                ActionLabel = "Mở Facebook",
                Badge = "Facebook"
            });
        }

        list.Add(new ChatbotCardDto
        {
            Type = "contact",
            Id = 3,
            Title = "Xem mã QR & Địa chỉ liên hệ",
            Subtitle = site.Address,
            PriceText = "Quét mã QR",
            ImageUrl = "/images/placeholder-book.svg",
            Url = "/Home/About#contact-section",
            ActionLabel = "Xem trang Liên hệ",
            Badge = "QR Code"
        });

        return list.Take(3).ToList();
    }

    private static ChatbotCardDto ToBookCard(Book b) => new()
    {
        Type = "book",
        Id = b.Id,
        Title = b.Title,
        Subtitle = $"{b.Category?.Name ?? "Luyện thi"} • {b.TargetLevel}",
        PriceText = FormatPrice(b.SalePrice),
        OriginalPriceText = b.OriginalPrice > b.SalePrice ? FormatPrice(b.OriginalPrice) : null,
        ImageUrl = string.IsNullOrWhiteSpace(b.ImageUrl) ? "/images/placeholder-book.svg" : b.ImageUrl,
        Url = $"/Books/Details/{b.Id}",
        ActionLabel = "Xem / Mua ngay",
        Badge = b.IsFeatured ? "Nổi bật" : null
    };

    private static ChatbotCardDto ToUsedBookCard(UsedBook u) => new()
    {
        Type = "usedbook",
        Id = u.Id,
        Title = u.Title,
        Subtitle = $"Sách cũ • {u.Condition}",
        PriceText = FormatPrice(u.SalePrice),
        OriginalPriceText = u.OriginalPrice > u.SalePrice ? FormatPrice(u.OriginalPrice) : null,
        ImageUrl = string.IsNullOrWhiteSpace(u.ImageUrl) ? "/images/placeholder-book.svg" : u.ImageUrl,
        Url = $"/UsedBooks/Details/{u.Id}",
        ActionLabel = "Xem / Mua ngay",
        Badge = u.IsReserved ? "Đang giữ" : "Pass rẻ"
    };

    private static ChatbotCardDto ToDocumentCard(Document d) => new()
    {
        Type = "document",
        Id = d.Id,
        Title = d.Title,
        Subtitle = $"{d.Category?.Name ?? "Tổng hợp"} • {d.DownloadCount:N0} lượt tải",
        PriceText = "Miễn phí",
        ImageUrl = "/images/placeholder-book.svg",
        Url = $"/Documents/Download/{d.Id}",
        ActionLabel = "Tải PDF ngay",
        Badge = "PDF Free"
    };

    private static string? DetectExamBlock(string norm)
    {
        foreach (var code in ExamBlocks.Keys)
        {
            if (Regex.IsMatch(norm, $@"\b{code.ToLowerInvariant()}\b"))
            {
                return code;
            }
        }

        if (Regex.IsMatch(norm, @"\bkhoi\s*a\b")) return "A00";
        if (Regex.IsMatch(norm, @"\bkhoi\s*b\b")) return "B00";
        if (Regex.IsMatch(norm, @"\bkhoi\s*c\b")) return "C00";
        if (Regex.IsMatch(norm, @"\bkhoi\s*d\b")) return "D01";
        return null;
    }

    private static List<(string Slug, string DisplayName)> DetectSubjects(string norm)
    {
        var matches = new List<(string Slug, string DisplayName)>();
        foreach (var rule in SubjectRules)
        {
            if (Regex.IsMatch(norm, rule.Pattern))
            {
                matches.Add((rule.Slug, rule.DisplayName));
            }
        }
        return matches;
    }

    private static string? DetectGoal(string norm)
    {
        if (Regex.IsMatch(norm, @"\b(mat\s*goc|lay\s*goc|nguoi\s*moi|bat\s*dau|co\s*ban|nen\s*tang|tong\s*on|trung\s*binh|yeu)\b"))
        {
            return "beginner";
        }
        if (Regex.IsMatch(norm, @"(?:\b(?:van\s*dung\s*cao|vdc|nang\s*cao|chuyen\s*sau|thu\s*khoa)\b|(?<!\d)9\+)"))
        {
            return "advanced";
        }
        return null;
    }

    private static decimal? DetectBudget(string norm)
    {
        var kMatch = Regex.Match(norm, @"\b(\d{1,4})\s*(k|nghin|ngan)\b");
        if (kMatch.Success && decimal.TryParse(kMatch.Groups[1].Value, out var kVal))
        {
            return kVal < 1000 ? kVal * 1000 : kVal;
        }

        var dMatch = Regex.Match(norm, @"\b(\d{5,7})\s*(d|dong|vnd)?\b");
        if (dMatch.Success && decimal.TryParse(dMatch.Groups[1].Value, out var dVal))
        {
            return dVal;
        }

        var phraseMatch = Regex.Match(norm, @"\b(?:duoi|toi\s*da|ngan\s*sach|tam|khoang)\s+(\d{2,3})\b");
        if (phraseMatch.Success && decimal.TryParse(phraseMatch.Groups[1].Value, out var pVal))
        {
            return pVal * 1000;
        }

        return null;
    }

    private static bool IsContactIntent(string norm) =>
        Regex.IsMatch(norm, @"\b(zalo|facebook|fb|fanpage|lien\s*he|hotline|sdt|so\s*dien\s*thoai|dia\s*chi|qr)\b");

    private static string NormalizeText(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        var formD = input.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(formD.Length);
        foreach (var ch in formD)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (cat != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }
        return sb.ToString()
            .Normalize(NormalizationForm.FormC)
            .Replace('đ', 'd')
            .Replace('Đ', 'D')
            .ToLowerInvariant();
    }

    private static string FormatPrice(decimal amount) =>
        string.Format(ViPriceFormat, "{0:N0}đ", amount);

    private class GeminiStructuredReply
    {
        public string Reply { get; set; } = string.Empty;
        public List<string>? RecommendedKeys { get; set; }
        public bool IncludeContact { get; set; }
    }

    private sealed record ChatbotCatalogSnapshot(
        List<Book> Books,
        List<UsedBook> UsedBooks,
        List<Document> Documents,
        SiteSetting SiteSetting);
}

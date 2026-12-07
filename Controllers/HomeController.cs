using System.Diagnostics;
using System.Text.RegularExpressions;
using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Bookstore2k9.Models.ViewModels;
using Bookstore2k9.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Controllers;

public partial class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly SiteInfoService _siteInfo;
    private readonly UsedBookReservationService _reservationService;

    public HomeController(
        AppDbContext context,
        SiteInfoService siteInfo,
        UsedBookReservationService reservationService)
    {
        _context = context;
        _siteInfo = siteInfo;
        _reservationService = reservationService;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _siteInfo.GetCategoriesAsync();
        var setting = await _siteInfo.GetSettingsAsync();

        var featuredBooks = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.PreviewPages)
            .Where(b => b.IsActive && b.IsFeatured)
            .OrderByDescending(b => b.CreatedAt)
            .Take(8)
            .ToListAsync();

        if (!featuredBooks.Any())
        {
            featuredBooks = await _context.Books
                .AsNoTracking()
                .Include(b => b.Category)
                .Include(b => b.PreviewPages)
                .Where(b => b.IsActive)
                .OrderByDescending(b => b.CreatedAt)
                .Take(8)
                .ToListAsync();
        }

        var latestDocuments = await _context.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.RecommendedBook)
            .Where(d => d.IsActive)
            .OrderByDescending(d => d.CreatedAt)
            .Take(8)
            .ToListAsync();

        var vm = new HomeViewModel
        {
            SiteSetting = setting,
            Categories = categories,
            FeaturedBooks = featuredBooks,
            LatestDocuments = latestDocuments,
            TotalBooks = await _context.Books.CountAsync(b => b.IsActive),
            TotalDocuments = await _context.Documents.CountAsync(d => d.IsActive),
            TotalDownloads = await _context.Documents.Where(d => d.IsActive).SumAsync(d => (int?)d.DownloadCount) ?? 0
        };

        return View(vm);
    }

    public async Task<IActionResult> About()
    {
        var setting = await _siteInfo.GetSettingsAsync();
        var categories = await _siteInfo.GetCategoriesAsync();
        ViewBag.Categories = categories;
        return View(setting);
    }

    public async Task<IActionResult> Search(string? q)
    {
        var keyword = q?.Trim() ?? string.Empty;
        ViewBag.Keyword = keyword;

        await _reservationService.ReleaseExpiredReservationsAsync();

        var allBooks = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.PreviewPages)
            .Where(b => b.IsActive)
            .OrderByDescending(b => b.IsFeatured)
            .ThenByDescending(b => b.CreatedAt)
            .ToListAsync();

        var allUsedBooks = await _context.UsedBooks
            .AsNoTracking()
            .Include(u => u.Category)
            .Where(u => !u.IsSold)
            .OrderBy(u => u.IsReserved)
            .ThenByDescending(u => u.CreatedAt)
            .ToListAsync();

        var allDocuments = await _context.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.RecommendedBook)
            .Where(d => d.IsActive)
            .OrderByDescending(d => d.DownloadCount)
            .ToListAsync();

        if (string.IsNullOrWhiteSpace(keyword))
        {
            ViewBag.Books = allBooks;
            ViewBag.UsedBooks = allUsedBooks;
            ViewBag.Documents = allDocuments;
            return View();
        }

        var plan = BuildSearchPlan(keyword);

        ViewBag.Books = allBooks
            .Select(b => new
            {
                Item = b,
                Score = ScoreMatch(
                    plan,
                    categoryName: b.Category?.Name,
                    title: b.Title,
                    primaryExtra: $"{b.Author} {b.Publisher}",
                    secondaryText: $"{b.TargetLevel} {b.Description}")
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.Item.IsFeatured)
            .ThenByDescending(x => x.Item.CreatedAt)
            .Select(x => x.Item)
            .ToList();

        ViewBag.UsedBooks = allUsedBooks
            .Select(u => new
            {
                Item = u,
                Score = ScoreMatch(
                    plan,
                    categoryName: u.Category?.Name,
                    title: u.Title,
                    primaryExtra: $"{u.Condition} {u.CoverCondition} {u.WritingLevel} {u.BonusNote}",
                    secondaryText: u.Description)
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Item.IsReserved)
            .ThenByDescending(x => x.Item.CreatedAt)
            .Select(x => x.Item)
            .ToList();

        ViewBag.Documents = allDocuments
            .Select(d => new
            {
                Item = d,
                Score = ScoreMatch(
                    plan,
                    categoryName: d.Category?.Name,
                    title: d.Title,
                    primaryExtra: d.FileType,
                    secondaryText: d.Description)
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.Item.DownloadCount)
            .Select(x => x.Item)
            .ToList();

        return View();
    }

    private static SearchPlan BuildSearchPlan(string rawInput)
    {
        var rawLower = rawInput.Trim().ToLowerInvariant();
        var normalizedFull = VietnameseTextHelper.RemoveDiacritics(rawInput);

        // Loại bỏ từ đệm chung chung nếu còn lại từ khóa cốt lõi phía sau
        var strippedNorm = StopWordsRegex().Replace(normalizedFull, " ");
        strippedNorm = CollapseSpaceRegex().Replace(strippedNorm, " ").Trim();

        var coreNorm = string.IsNullOrWhiteSpace(strippedNorm) ? normalizedFull : strippedNorm;
        var coreRaw = StopWordsRegex().Replace(rawLower, " ");
        coreRaw = CollapseSpaceRegex().Replace(coreRaw, " ").Trim();
        if (string.IsNullOrWhiteSpace(coreRaw))
        {
            coreRaw = rawLower;
        }

        var tokens = coreNorm
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct()
            .ToList();

        return new SearchPlan(coreRaw, coreNorm, tokens);
    }

    private static int ScoreMatch(
        SearchPlan plan,
        string? categoryName,
        string title,
        string primaryExtra,
        string secondaryText)
    {
        var catNorm = VietnameseTextHelper.RemoveDiacritics(categoryName);
        var titleNorm = VietnameseTextHelper.RemoveDiacritics(title);
        var primaryNorm = $"{titleNorm} {catNorm} {VietnameseTextHelper.RemoveDiacritics(primaryExtra)}".Trim();
        var secondaryNorm = VietnameseTextHelper.RemoveDiacritics(secondaryText);
        var combinedNorm = $"{primaryNorm} {secondaryNorm}".Trim();

        var catWords = ExtractWords(catNorm);
        var titleWords = ExtractWords(titleNorm);
        var primaryWords = ExtractWords(primaryNorm);
        var combinedWords = ExtractWords(combinedNorm);

        var phraseMatched = MatchesPhraseOrTokens(combinedNorm, combinedWords, plan.CoreNorm, plan.Tokens);
        if (!phraseMatched)
        {
            return 0;
        }

        var score = 1;
        if (ContainsTarget(catNorm, catWords, plan.CoreNorm))
        {
            score += 200;
        }

        var catRaw = (categoryName ?? string.Empty).ToLowerInvariant();
        var titleRaw = (title ?? string.Empty).ToLowerInvariant();
        if (!string.IsNullOrEmpty(plan.CoreRaw) &&
            (catRaw.Contains(plan.CoreRaw) || titleRaw.Contains(plan.CoreRaw)))
        {
            score += 100;
        }

        if (ContainsTarget(titleNorm, titleWords, plan.CoreNorm))
        {
            score += 80;
        }

        foreach (var token in plan.Tokens)
        {
            if (ContainsTarget(primaryNorm, primaryWords, token))
            {
                score += 25;
            }
            else if (ContainsTarget(combinedNorm, combinedWords, token))
            {
                score += 5;
            }
        }

        return score;
    }

    private static bool MatchesPhraseOrTokens(
        string textNorm,
        HashSet<string> words,
        string corePhrase,
        IReadOnlyList<string> tokens)
    {
        if (!string.IsNullOrEmpty(corePhrase) && ContainsTarget(textNorm, words, corePhrase))
        {
            return true;
        }

        return tokens.Count > 0 && tokens.All(t => ContainsTarget(textNorm, words, t));
    }

    private static bool ContainsTarget(string textNorm, HashSet<string> words, string target)
    {
        if (string.IsNullOrEmpty(target) || string.IsNullOrEmpty(textNorm))
        {
            return false;
        }

        // Xử lý tương đương i/y cho môn Lí/Lý ("tài liệu lý" khớp cả "Vật Lí" lẫn "Lý thuyết")
        if (target is "ly" or "li")
        {
            return words.Contains("ly") || words.Contains("li");
        }

        if (target.Contains(' '))
        {
            if (textNorm.Contains(target, StringComparison.Ordinal))
            {
                return true;
            }

            if (target.EndsWith(" ly", StringComparison.Ordinal))
            {
                return textNorm.Contains(target[..^2] + "li", StringComparison.Ordinal);
            }
            if (target.EndsWith(" li", StringComparison.Ordinal))
            {
                return textNorm.Contains(target[..^2] + "ly", StringComparison.Ordinal);
            }

            return false;
        }

        // Từ có ký tự đặc biệt (vd: "9+") thì so sánh trực tiếp trên chuỗi chuẩn hóa
        if (target.Any(ch => !char.IsAsciiLetterOrDigit(ch)))
        {
            return textNorm.Contains(target, StringComparison.Ordinal);
        }

        if (words.Contains(target))
        {
            return true;
        }

        if (target.Length >= 4 && words.Any(w => w.StartsWith(target, StringComparison.Ordinal)))
        {
            return true;
        }

        return target.Length >= 5 && textNorm.Contains(target, StringComparison.Ordinal);
    }

    private static HashSet<string> ExtractWords(string normalizedText)
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        if (string.IsNullOrEmpty(normalizedText))
        {
            return set;
        }

        foreach (Match match in WordTokenRegex().Matches(normalizedText))
        {
            if (match.Success && !string.IsNullOrEmpty(match.Value))
            {
                set.Add(match.Value);
            }
        }

        return set;
    }

    private sealed record SearchPlan(string CoreRaw, string CoreNorm, List<string> Tokens);

    [GeneratedRegex(@"\b(?:tai lieu|tài liệu|luyen thi|luyện thi|on thi|ôn thi|bo de|bộ đề|sach|sách)\b", RegexOptions.IgnoreCase)]
    private static partial Regex StopWordsRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex CollapseSpaceRegex();

    [GeneratedRegex(@"[a-z0-9]+")]
    private static partial Regex WordTokenRegex();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

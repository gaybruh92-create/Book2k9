using Bookstore2k9.Models;

namespace Bookstore2k9.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (!context.SiteSettings.Any())
        {
            context.SiteSettings.Add(new SiteSetting
            {
                SiteName = "Bookstore",
                Tagline = "Tủ Sách Luyện Thi & Kho Tài Liệu THPT Chuẩn GDPT 2018",
                Description = "Nền tảng đồng hành cùng học sinh 2k9 chinh phục kỳ thi Tốt nghiệp THPT & Đánh giá năng lực. Cam kết sách chính hãng 100%, tặng kèm kho tài liệu PDF chọn lọc miễn phí.",
                ContactTitle = "Liên hệ tư vấn THPT",
                Hotline = "0981498710",
                ZaloUrl = "https://zalo.me/0981498710",
                ZaloQrImageUrl = "/images/zalo-qr.png",
                FacebookUrl = "https://facebook.com/bookstore2k9",
                FanpageUrl = "https://facebook.com/bookstore2k9",
                Email = "hotro@bookstore.vn",
                Address = "Số 18 Tạ Quang Bửu, Hai Bà Trưng, Hà Nội",
                HeroTitle = "Bứt Phá Điểm Số THPT Cùng Tủ Sách & Tài Liệu 2k9",
                HeroSubtitle = "Tổng hợp đầu sách luyện thi chất lượng nhất từ các thầy cô hàng đầu và kho đề thi thử, công thức PDF tải miễn phí mỗi ngày."
            });
            context.SaveChanges();
        }
        else
        {
            var existingSetting = context.SiteSettings.First();
            var dirty = false;
            if (string.IsNullOrWhiteSpace(existingSetting.SiteName) ||
                string.Equals(existingSetting.SiteName.Trim(), "Bookstore 2k9", StringComparison.OrdinalIgnoreCase))
            {
                existingSetting.SiteName = "Bookstore";
                dirty = true;
            }
            if (string.IsNullOrWhiteSpace(existingSetting.ContactTitle))
            {
                existingSetting.ContactTitle = "Liên hệ tư vấn 2k9";
                dirty = true;
            }
            if (string.IsNullOrWhiteSpace(existingSetting.FacebookUrl) && !string.IsNullOrWhiteSpace(existingSetting.FanpageUrl))
            {
                existingSetting.FacebookUrl = existingSetting.FanpageUrl;
                dirty = true;
            }
            if (string.IsNullOrWhiteSpace(existingSetting.Hotline) || existingSetting.Hotline.Contains("0988", StringComparison.OrdinalIgnoreCase))
            {
                existingSetting.Hotline = "0981498710";
                dirty = true;
            }
            if (string.IsNullOrWhiteSpace(existingSetting.ZaloUrl) || existingSetting.ZaloUrl.Contains("0988209209", StringComparison.OrdinalIgnoreCase))
            {
                existingSetting.ZaloUrl = "https://zalo.me/0981498710";
                dirty = true;
            }
            if (string.IsNullOrWhiteSpace(existingSetting.Email) ||
                string.Equals(existingSetting.Email.Trim(), "hotro@bookstore2k9.vn", StringComparison.OrdinalIgnoreCase))
            {
                existingSetting.Email = "hotro@bookstore.vn";
                dirty = true;
            }
            if (dirty)
            {
                context.SaveChanges();
            }
        }

        if (!context.Categories.Any())
        {
            var categories = new List<Category>
            {
                new() { Name = "Toán", Slug = "toan", IconClass = "bi-calculator", DisplayOrder = 1 },
                new() { Name = "Vật Lí", Slug = "vat-li", IconClass = "bi-lightning-charge", DisplayOrder = 2 },
                new() { Name = "Hóa Học", Slug = "hoa-hoc", IconClass = "bi-eyedropper", DisplayOrder = 3 },
                new() { Name = "Sinh Học", Slug = "sinh-hoc", IconClass = "bi-heart-pulse", DisplayOrder = 4 },
                new() { Name = "Lịch Sử", Slug = "lich-su", IconClass = "bi-hourglass-split", DisplayOrder = 5 },
                new() { Name = "Tiếng Anh", Slug = "tieng-anh", IconClass = "bi-translate", DisplayOrder = 6 }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges();

            var toan = categories.First(c => c.Slug == "toan");
            var vatLi = categories.First(c => c.Slug == "vat-li");
            var hoaHoc = categories.First(c => c.Slug == "hoa-hoc");
            var sinhHoc = categories.First(c => c.Slug == "sinh-hoc");
            var lichSu = categories.First(c => c.Slug == "lich-su");
            var tiengAnh = categories.First(c => c.Slug == "tieng-anh");

            var baseDate = new DateTime(2026, 11, 1);

            var books = new List<Book>
            {
                new()
                {
                    Title = "Tổng Ôn Toán Học THPT – Tập 1 (Đại Số & Giải Tích 2k9)",
                    Author = "Thầy Đỗ Văn Đức",
                    Publisher = "NXB Dân Trí",
                    Description = "Hệ thống toàn bộ kiến thức trọng tâm Đại số & Giải tích theo chương trình GDPT 2018 dành riêng cho 2k9. Sách chia lộ trình từ nền tảng đến vận dụng, kèm bài tập trắc nghiệm đúng/sai và trả lời ngắn có video giải chi tiết.",
                    TargetLevel = "Mất gốc -> 8+",
                    TargetAudience = "Học sinh 2k9 bị hổng nền tảng Đại số & Giải tích, muốn hệ thống lại toàn bộ lý thuyết và bài tập chuẩn form mới để chắc chắn đạt 7.5–8.5 điểm.",
                    NotSuitableFor = "Các bạn đã nắm rất vững kiến thức cơ bản và chỉ muốn luyện chuyên sâu các câu vận dụng cao mức 9.5–10 điểm.",
                    PreviewUrl = "https://drive.google.com/drive/folders/demo-preview-toan-tong-on-2k9",
                    RatingScore = 4.9,
                    OriginalPrice = 220000,
                    SalePrice = 149000,
                    ImageUrl = "/images/book-toan-tong-on.svg",
                    AffiliateUrl = "https://shopee.vn/search?keyword=tong+on+toan+hoc+thpt+2k9",
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(1),
                    CategoryId = toan.Id
                },
                new()
                {
                    Title = "Chinh Phục Vận Dụng Cao Toán 9+ (Theo Đề Minh Họa Mới)",
                    Author = "Thầy Nguyễn Tiến Đạt",
                    Publisher = "NXB Đại Học Quốc Gia Hà Nội",
                    Description = "Tuyển chọn 450+ bài toán thực tế, hàm số, tích phân và xác suất mức độ vận dụng cao. Phân tích tư duy giải nhanh, mẹo bấm máy tính Casio và bẫy thường gặp trong đề thi THPT chính thức.",
                    TargetLevel = "Vận dụng cao 9+",
                    TargetAudience = "Sĩ tử 2k9 đã vững nền tảng 8+ muốn bứt phá lên 9–9.8 điểm khối A00, A01, D01 và ôn thi Đánh giá năng lực.",
                    NotSuitableFor = "Học sinh đang mất gốc hoặc chưa thuộc công thức đạo hàm, nguyên hàm và xác suất cơ bản.",
                    PreviewUrl = "https://drive.google.com/drive/folders/demo-preview-toan-vdc-2k9",
                    RatingScore = 4.9,
                    OriginalPrice = 250000,
                    SalePrice = 179000,
                    ImageUrl = "/images/book-toan-vdc.svg",
                    AffiliateUrl = "https://shopee.vn/search?keyword=chinh+phuc+van+dung+cao+toan+9+",
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(2),
                    CategoryId = toan.Id
                },
                new()
                {
                    Title = "Sổ Tay & 50 Đề Thực Chiến Vật Lí THPT 2k9",
                    Author = "Thầy Vũ Ngọc Anh",
                    Publisher = "NXB Hồng Đức",
                    Description = "Kết hợp sổ tay tóm tắt lý thuyết Vật lí nhiệt, Từ trường, Hạt nhân cùng 50 đề thi chuẩn cấu trúc 3 phần mới của Bộ GD&ĐT. Đáp án giải thích cặn kẽ từng câu lý thuyết đếm và bài tập đồ thị.",
                    TargetLevel = "Toàn diện 7+ -> 9+",
                    TargetAudience = "Học sinh 2k9 muốn có vừa sổ tay tra nhanh công thức vừa bộ 50 đề thi thử sát đề minh họa để tăng tốc phản xạ làm bài.",
                    NotSuitableFor = "Các bạn chưa học xong lý thuyết cơ bản lớp 12 hoặc chỉ tìm sách bài tập chuyên đề tách riêng từng chương.",
                    PreviewUrl = "https://drive.google.com/drive/folders/demo-preview-vat-li-2k9",
                    RatingScore = 4.8,
                    OriginalPrice = 210000,
                    SalePrice = 145000,
                    ImageUrl = "/images/book-vat-li.svg",
                    AffiliateUrl = "https://shopee.vn/search?keyword=so+tay+va+50+de+vat+li+thpt",
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(3),
                    CategoryId = vatLi.Id
                },
                new()
                {
                    Title = "Làm Chủ Hóa Học Hữu Cơ & Vô Cơ Theo GDPT 2018",
                    Author = "Thầy Phạm Thắng",
                    Publisher = "NXB Thế Giới",
                    Description = "Cập nhật đầy đủ danh pháp quốc tế IUPAC, chuyên đề Ester - Lipid, Carbohydrate, Polymer, Pin điện và Phức chất. Phù hợp cho học sinh cần xây nền tảng vững chắc và tăng tốc điểm 8+.",
                    TargetLevel = "Mất gốc -> 8+",
                    TargetAudience = "Học sinh 2k9 cần nắm chắc danh pháp IUPAC mới và toàn bộ phản ứng trọng tâm Hóa 12 để tự tin đạt 8+.",
                    NotSuitableFor = "Các bạn đang ôn thi học sinh giỏi cấp tỉnh/quốc gia cần chuyên sâu cơ chế phản ứng nâng cao.",
                    PreviewUrl = "https://drive.google.com/drive/folders/demo-preview-hoa-hoc-2k9",
                    RatingScore = 4.8,
                    OriginalPrice = 195000,
                    SalePrice = 135000,
                    ImageUrl = "/images/book-hoa-hoc.svg",
                    AffiliateUrl = "https://shopee.vn/search?keyword=lam+chu+hoa+hoc+gdpt+2018",
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(4),
                    CategoryId = hoaHoc.Id
                },
                new()
                {
                    Title = "Bứt Phá Điểm 9+ Sinh Học THPT (Di Truyền & Tiến Hóa)",
                    Author = "Thầy Phan Khắc Nghệ",
                    Publisher = "NXB Đại Học Sư Phạm",
                    Description = "Chuyên sâu các dạng bài tập Di truyền học phân tử, Quy luật Menđen, Di truyền quần thể, Phả hệ và Sinh thái học. Có hệ thống câu hỏi đúng/sai phân hóa cao giúp tối đa hóa điểm số.",
                    TargetLevel = "Vận dụng cao 9+",
                    TargetAudience = "Học sinh khối B00 đặt mục tiêu xét tuyển Y Dược cần rèn kỹ các bài toán phả hệ, quần thể và câu hỏi đúng/sai Sinh học.",
                    NotSuitableFor = "Các bạn chỉ thi tốt nghiệp lấy điểm chống liệt hoặc mới bắt đầu học lại từ đầu chương trình Sinh 12.",
                    PreviewUrl = "https://drive.google.com/drive/folders/demo-preview-sinh-hoc-2k9",
                    RatingScore = 4.9,
                    OriginalPrice = 230000,
                    SalePrice = 159000,
                    ImageUrl = "/images/book-sinh-hoc.svg",
                    AffiliateUrl = "https://shopee.vn/search?keyword=but+pha+diem+9+sinh+hoc+thpt",
                    IsFeatured = false,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(5),
                    CategoryId = sinhHoc.Id
                },
                new()
                {
                    Title = "Sơ Đồ Tư Duy Lịch Sử Việt Nam & Thế Giới 2k9",
                    Author = "Cô Hương Sen",
                    Publisher = "NXB Thanh Niên",
                    Description = "Hệ thống hóa sự kiện lịch sử qua sơ đồ tư duy màu sắc trực quan, bảng so sánh giai đoạn và từ khóa ăn điểm. Giúp học sinh 2k9 nhớ nhanh bản chất sự kiện, không cần học vẹt.",
                    TargetLevel = "Mất gốc -> 8+",
                    TargetAudience = "Học sinh khó nhớ mốc thời gian, thích học bằng hình ảnh sơ đồ màu sắc và từ khóa ngắn gọn để đạt 8–9 điểm Sử.",
                    NotSuitableFor = "Các bạn thích đọc tài liệu văn xuôi chi tiết dài dòng hoặc cần bộ đề luyện thi trắc nghiệm đơn thuần.",
                    PreviewUrl = "https://drive.google.com/drive/folders/demo-preview-lich-su-2k9",
                    RatingScore = 4.7,
                    OriginalPrice = 175000,
                    SalePrice = 119000,
                    ImageUrl = "/images/book-lich-su.svg",
                    AffiliateUrl = "https://shopee.vn/search?keyword=so+do+tu+duy+lich+su+thpt",
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(6),
                    CategoryId = lichSu.Id
                },
                new()
                {
                    Title = "25 Chuyên Đề Ngữ Pháp & Đọc Hiểu Tiếng Anh Trọng Tâm",
                    Author = "Cô Trang Anh",
                    Publisher = "NXB Tổng Hợp TP.HCM",
                    Description = "Tổng hợp 25 chuyên đề ngữ pháp cốt lõi, collocations, phrasal verbs và kỹ năng xử lý bài đọc điền khuyết – đọc hiểu 8-10 câu theo định dạng đề thi mới.",
                    TargetLevel = "Toàn diện 7+ -> 9+",
                    TargetAudience = "Mọi học sinh 2k9 muốn hệ thống chắc ngữ pháp, cụm từ cố định và nâng điểm đọc hiểu Tiếng Anh từ 6 lên 8.5–9+.",
                    NotSuitableFor = "Các bạn đã làm hết bộ chuyên đề ngữ pháp cơ bản và chỉ cần sách luyện đề bấm giờ.",
                    PreviewUrl = "https://drive.google.com/drive/folders/demo-preview-tieng-anh-25cd-2k9",
                    RatingScore = 4.9,
                    OriginalPrice = 240000,
                    SalePrice = 165000,
                    ImageUrl = "/images/book-tieng-anh-nguphap.svg",
                    AffiliateUrl = "https://shopee.vn/search?keyword=25+chuyen+de+ngu+phap+tieng+anh",
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(7),
                    CategoryId = tiengAnh.Id
                },
                new()
                {
                    Title = "Bộ Đề Luyện Thi Tiếng Anh THPT Chuẩn Cấu Trúc Mới",
                    Author = "Cô Vũ Thị Mai Phương",
                    Publisher = "NXB Hà Nội",
                    Description = "Gồm 30 đề thi thử sát thực tế với ma trận đề mới: sắp xếp đoạn văn/hội thoại, đọc hiểu suy luận và từ vựng học thuật C1. Kèm bảng từ vựng mở rộng sau mỗi đề.",
                    TargetLevel = "Vận dụng cao 9+",
                    TargetAudience = "Học sinh đã có nền tảng ngữ pháp từ 7+ trở lên, muốn cày đề chuẩn cấu trúc mới để nâng tốc độ đọc hiểu lên 9+.",
                    NotSuitableFor = "Các bạn đang yếu ngữ pháp căn bản (thì, câu bị động, mệnh đề quan hệ) — nên học cuốn 25 Chuyên Đề trước.",
                    PreviewUrl = "https://drive.google.com/drive/folders/demo-preview-tieng-anh-de-2k9",
                    RatingScore = 4.8,
                    OriginalPrice = 200000,
                    SalePrice = 139000,
                    ImageUrl = "/images/book-tieng-anh-de.svg",
                    AffiliateUrl = "https://shopee.vn/search?keyword=bo+de+luyen+thi+tieng+anh+thpt",
                    IsFeatured = false,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(8),
                    CategoryId = tiengAnh.Id
                }
            };

            context.Books.AddRange(books);
            context.SaveChanges();

            var documents = new List<Document>
            {
                new()
                {
                    Title = "Trọn Bộ Công Thức Giải Nhanh Toán 12 Chương Trình Mới",
                    Description = "Tài liệu PDF 45 trang tổng hợp toàn bộ công thức Đạo hàm, Tích phân, Tọa độ Oxyz, Xác suất có điều kiện kèm ví dụ minh họa dễ hiểu.",
                    FileType = "PDF",
                    DriveUrl = "https://drive.google.com/drive/folders/demo-toan-cong-thuc-2k9",
                    DownloadCount = 1240,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(2),
                    CategoryId = toan.Id,
                    RecommendedBookId = books[0].Id
                },
                new()
                {
                    Title = "20 Đề Thi Thử Toán Các Sở GD&ĐT Có Lời Giải Chi Tiết",
                    Description = "Tuyển tập 20 đề thi thử mới nhất từ các trường chuyên & Sở GD&ĐT trên toàn quốc theo cấu trúc 3 phần (Trắc nghiệm 4 lựa chọn, Đúng/Sai, Trả lời ngắn).",
                    FileType = "Đề thi thử",
                    DriveUrl = "https://drive.google.com/drive/folders/demo-toan-de-thi-thu-2k9",
                    DownloadCount = 980,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(3),
                    CategoryId = toan.Id,
                    RecommendedBookId = books[1].Id
                },
                new()
                {
                    Title = "Tóm Tắt Toàn Bộ Lý Thuyết & Công Thức Vật Lí 12",
                    Description = "Tổng hợp ngắn gọn lý thuyết Vật lí nhiệt, Khí lí tưởng, Từ trường và Vật lí hạt nhân giúp ôn nhanh trước kỳ thi.",
                    FileType = "PDF",
                    DriveUrl = "https://drive.google.com/drive/folders/demo-vat-li-ly-thuyet-2k9",
                    DownloadCount = 845,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(4),
                    CategoryId = vatLi.Id,
                    RecommendedBookId = books[2].Id
                },
                new()
                {
                    Title = "Bảng Tuần Hoàn & Sơ Đồ Chuỗi Phản Ứng Hóa Học Trọng Tâm",
                    Description = "Sơ đồ tư duy in màu đẹp mắt giúp tra cứu nhanh tính chất hóa học của Ester, Amin, Amino Acid, Kim loại kiềm và Phức chất.",
                    FileType = "Sơ đồ tư duy",
                    DriveUrl = "https://drive.google.com/drive/folders/demo-hoa-hoc-so-do-2k9",
                    DownloadCount = 760,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(5),
                    CategoryId = hoaHoc.Id,
                    RecommendedBookId = books[3].Id
                },
                new()
                {
                    Title = "Bộ Câu Hỏi Trắc Nghiệm Đúng/Sai Sinh Học 12 Theo Đề Minh Họa",
                    Description = "120 câu hỏi trắc nghiệm Đúng/Sai trọng tâm phần Cơ chế di truyền, Điều hòa biểu hiện gene và Sinh thái học có giải thích từng ý a, b, c, d.",
                    FileType = "Đề thi thử",
                    DriveUrl = "https://drive.google.com/drive/folders/demo-sinh-hoc-trac-nghiem-2k9",
                    DownloadCount = 530,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(6),
                    CategoryId = sinhHoc.Id,
                    RecommendedBookId = books[4].Id
                },
                new()
                {
                    Title = "Mốc Thời Gian Lịch Sử Việt Nam 1945–1975 Dễ Nhớ Qua Sơ Đồ",
                    Description = "Tóm tắt toàn bộ chiến dịch lớn, hội nghị lịch sử và bước ngoặt quan trọng qua timeline trực quan kèm câu hỏi ôn tập nhanh.",
                    FileType = "Sơ đồ tư duy",
                    DriveUrl = "https://drive.google.com/drive/folders/demo-lich-su-timeline-2k9",
                    DownloadCount = 690,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(7),
                    CategoryId = lichSu.Id,
                    RecommendedBookId = books[5].Id
                },
                new()
                {
                    Title = "600 Từ Vựng & Cụm Động Từ Tiếng Anh Hay Gặp Trong Đề Thi THPT",
                    Description = "Danh sách 600 từ vựng chủ đề Giáo dục, Môi trường, Công nghệ, Văn hóa kèm phiên âm, nghĩa tiếng Việt và ví dụ chuẩn ngữ cảnh đề thi.",
                    FileType = "PDF",
                    DriveUrl = "https://drive.google.com/drive/folders/demo-tieng-anh-tu-vung-2k9",
                    DownloadCount = 1520,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(8),
                    CategoryId = tiengAnh.Id,
                    RecommendedBookId = books[6].Id
                },
                new()
                {
                    Title = "15 Đề Đọc Điền & Đọc Hiểu Tiếng Anh Chuẩn Form Mới",
                    Description = "Luyện chuyên sâu dạng bài đọc điền thông báo, tờ rơi, sắp xếp câu và đọc hiểu 8-10 câu giúp bứt tốc điểm 9+ môn Tiếng Anh.",
                    FileType = "Đề thi thử",
                    DriveUrl = "https://drive.google.com/drive/folders/demo-tieng-anh-doc-hieu-2k9",
                    DownloadCount = 910,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(9),
                    CategoryId = tiengAnh.Id,
                    RecommendedBookId = books[7].Id
                }
            };

            context.Documents.AddRange(documents);
            context.SaveChanges();
        }

        if (!context.UsedBooks.Any())
        {
            var catBySlug = context.Categories.ToDictionary(c => c.Slug, c => c.Id);
            var fallbackCatId = catBySlug.Values.FirstOrDefault();
            var allBooks = context.Books.ToList();
            if (fallbackCatId > 0)
            {
                var usedBaseDate = new DateTime(2026, 11, 20);
                var usedBooks = new List<UsedBook>
                {
                    new()
                    {
                        Title = "Tổng Ôn Toán Học THPT – Tập 1 (Sách cũ còn mới 95%)",
                        CategoryId = catBySlug.GetValueOrDefault("toan", fallbackCatId),
                        Condition = "Mới 95% • Không viết vẽ",
                        CoverCondition = "Bìa mềm cán mờ đẹp 96%, đã bọc nilon cẩn thận, gáy vuông không bung keo",
                        WritingLevel = "Sạch 98%, hoàn toàn chưa viết vẽ vào bài tập",
                        BonusNote = "Tặng kèm 5 tờ note công thức giải nhanh Đạo hàm & Tích phân viết tay",
                        PublishYear = 2026,
                        OriginalPrice = 220000,
                        SalePrice = 95000,
                        ImageUrl = "/images/usedbooks/used-toan.svg",
                        ExtraImages = "/images/usedbooks/page-toan-1.svg;/images/usedbooks/page-toan-2.svg",
                        Description = "Sách của anh chị 2k8 giữ rất kỹ, bọc bìa kiếng sạch sẽ, gáy nguyên vẹn, không gạch xóa bên trong. Tặng kèm tờ note công thức giải nhanh.",
                        ContactLink = "https://zalo.me/0981498710",
                        RelatedBookId = allBooks.FirstOrDefault(b => b.Title.Contains("Tổng Ôn Toán"))?.Id,
                        IsSold = false,
                        CreatedAt = usedBaseDate.AddDays(1)
                    },
                    new()
                    {
                        Title = "Sổ Tay & 50 Đề Thực Chiến Vật Lí THPT (Pass giá sinh viên)",
                        CategoryId = catBySlug.GetValueOrDefault("vat-li", fallbackCatId),
                        Condition = "Mới 90% • Có ghi chú bút chì nhẹ",
                        CoverCondition = "Bìa đẹp 92%, mép dưới hơi có nếp gấp nhỏ không ảnh hưởng trang trong",
                        WritingLevel = "Đã làm 6 đề đầu bằng bút chì rất nhạt (tẩy sạch được), 44 đề sau trắng tinh",
                        BonusNote = "Tặng kèm bảng tra nhanh công thức Vật lí nhiệt & Hạt nhân in màu",
                        PublishYear = 2025,
                        OriginalPrice = 210000,
                        SalePrice = 85000,
                        ImageUrl = "/images/usedbooks/used-vat-li.svg",
                        ExtraImages = "/images/usedbooks/page-vat-li-1.svg;/images/usedbooks/page-vat-li-2.svg",
                        Description = "Đã làm khoảng 6 đề đầu bằng bút chì dễ tẩy, 44 đề còn lại trắng tinh. Đầy đủ phần đáp án và giải thích chi tiết từng câu đồ thị.",
                        ContactLink = "https://zalo.me/0981498710",
                        RelatedBookId = allBooks.FirstOrDefault(b => b.Title.Contains("Vật Lí"))?.Id,
                        IsSold = false,
                        CreatedAt = usedBaseDate.AddDays(2)
                    },
                    new()
                    {
                        Title = "Làm Chủ Hóa Học Hữu Cơ & Vô Cơ Theo GDPT 2018 (Mới 98%)",
                        CategoryId = catBySlug.GetValueOrDefault("hoa-hoc", fallbackCatId),
                        Condition = "Mới 98% • Chưa viết vẽ",
                        CoverCondition = "Mới 98%, bìa phẳng lì, không quăn mép, gáy còn cứng như vừa bóc seal",
                        WritingLevel = "Sạch 100%, chưa viết vẽ hay đánh dấu bất kỳ trang nào",
                        BonusNote = "Tặng kèm sơ đồ chuỗi phản ứng Ester & Amino Acid bản in A4",
                        PublishYear = 2026,
                        OriginalPrice = 195000,
                        SalePrice = 89000,
                        ImageUrl = "/images/usedbooks/used-hoa-hoc.svg",
                        ExtraImages = "/images/usedbooks/page-hoa-hoc-1.svg;/images/usedbooks/page-hoa-hoc-2.svg",
                        Description = "Mua dư một cuốn nên pass lại rẻ cho bạn nào cần ôn nền tảng Hóa 12 theo chương trình mới. Giấy dày đẹp, còn nguyên mùi giấy mới.",
                        ContactLink = "https://facebook.com/bookstore2k9",
                        RelatedBookId = allBooks.FirstOrDefault(b => b.Title.Contains("Hóa Học"))?.Id,
                        IsSold = false,
                        CreatedAt = usedBaseDate.AddDays(3)
                    },
                    new()
                    {
                        Title = "Sơ Đồ Tư Duy Lịch Sử Việt Nam & Thế Giới 2k9 (Mới 96%)",
                        CategoryId = catBySlug.GetValueOrDefault("lich-su", fallbackCatId),
                        Condition = "Mới 96% • Sạch như mới",
                        CoverCondition = "Bìa bóng đẹp 96%, góc cạnh vuông vức, không bong tróc",
                        WritingLevel = "Chưa viết vẽ, trang giấy in màu rõ nét như mới",
                        BonusNote = "Tặng kèm bộ flashcard 50 mốc sự kiện lịch sử trọng tâm",
                        PublishYear = 2026,
                        OriginalPrice = 175000,
                        SalePrice = 75000,
                        ImageUrl = "/images/usedbooks/used-lich-su.svg",
                        ExtraImages = "/images/usedbooks/page-lich-su-1.svg",
                        Description = "Sách in màu trực quan rất dễ thuộc, giá pass siêu tiết kiệm dưới 80k cho học sinh 2k9 ôn thi khối C00 hoặc tốt nghiệp.",
                        ContactLink = "https://zalo.me/0981498710",
                        RelatedBookId = allBooks.FirstOrDefault(b => b.Title.Contains("Lịch Sử"))?.Id,
                        IsSold = false,
                        CreatedAt = usedBaseDate.AddDays(4)
                    },
                    new()
                    {
                        Title = "25 Chuyên Đề Ngữ Pháp & Đọc Hiểu Tiếng Anh (Cô Trang Anh)",
                        CategoryId = catBySlug.GetValueOrDefault("tieng-anh", fallbackCatId),
                        Condition = "Mới 92% • Có highlight lý thuyết",
                        CoverCondition = "Bìa cứng đẹp 93%, gáy sách chắc chắn",
                        WritingLevel = "Có highlight lý thuyết gọn gàng, phần bài tập thực hành sạch",
                        BonusNote = "Kèm bảng 150 collocations hay ra thi THPT",
                        PublishYear = 2025,
                        OriginalPrice = 240000,
                        SalePrice = 105000,
                        ImageUrl = "/images/usedbooks/used-tieng-anh.svg",
                        ExtraImages = "/images/usedbooks/page-tieng-anh-1.svg",
                        Description = "Sách đã highlight gọn phần công thức ngữ pháp trọng tâm giúp ôn nhanh, phần bài tập thực hành vẫn sạch sẽ.",
                        ContactLink = "https://zalo.me/0981498710",
                        RelatedBookId = allBooks.FirstOrDefault(b => b.Title.Contains("25 Chuyên Đề"))?.Id,
                        IsSold = true,
                        CreatedAt = usedBaseDate.AddDays(5)
                    }
                };

                context.UsedBooks.AddRange(usedBooks);
                context.SaveChanges();
            }
        }
        else
        {
            var usedMissingInspection = context.UsedBooks
                .Where(u => string.IsNullOrEmpty(u.CoverCondition) || string.IsNullOrEmpty(u.WritingLevel) || u.RelatedBookId == null)
                .ToList();

            if (usedMissingInspection.Any())
            {
                var allBooks = context.Books.ToList();
                var catBySlug = context.Categories.ToDictionary(c => c.Slug, c => c.Id);

                foreach (var ub in usedMissingInspection)
                {
                    if (ub.Title.Contains("Tổng Ôn Toán"))
                    {
                        ub.CoverCondition = "Bìa mềm cán mờ đẹp 96%, đã bọc nilon cẩn thận, gáy vuông không bung keo";
                        ub.WritingLevel = "Sạch 98%, hoàn toàn chưa viết vẽ vào bài tập";
                        ub.BonusNote ??= "Tặng kèm 5 tờ note công thức giải nhanh Đạo hàm & Tích phân viết tay";
                        ub.PublishYear ??= 2026;
                        ub.ExtraImages ??= "/images/usedbooks/page-toan-1.svg;/images/usedbooks/page-toan-2.svg";
                        ub.RelatedBookId ??= allBooks.FirstOrDefault(b => b.Title.Contains("Tổng Ôn Toán"))?.Id;
                    }
                    else if (ub.Title.Contains("Vật Lí"))
                    {
                        ub.CoverCondition = "Bìa đẹp 92%, mép dưới hơi có nếp gấp nhỏ không ảnh hưởng trang trong";
                        ub.WritingLevel = "Đã làm 6 đề đầu bằng bút chì rất nhạt (tẩy sạch được), 44 đề sau trắng tinh";
                        ub.BonusNote ??= "Tặng kèm bảng tra nhanh công thức Vật lí nhiệt & Hạt nhân in màu";
                        ub.PublishYear ??= 2025;
                        ub.ExtraImages ??= "/images/usedbooks/page-vat-li-1.svg;/images/usedbooks/page-vat-li-2.svg";
                        ub.RelatedBookId ??= allBooks.FirstOrDefault(b => b.Title.Contains("Vật Lí"))?.Id;
                    }
                    else if (ub.Title.Contains("Hóa Học"))
                    {
                        ub.CoverCondition = "Mới 98%, bìa phẳng lì, không quăn mép, gáy còn cứng như vừa bóc seal";
                        ub.WritingLevel = "Sạch 100%, chưa viết vẽ hay đánh dấu bất kỳ trang nào";
                        ub.BonusNote ??= "Tặng kèm sơ đồ chuỗi phản ứng Ester & Amino Acid bản in A4";
                        ub.PublishYear ??= 2026;
                        ub.ExtraImages ??= "/images/usedbooks/page-hoa-hoc-1.svg;/images/usedbooks/page-hoa-hoc-2.svg";
                        ub.RelatedBookId ??= allBooks.FirstOrDefault(b => b.Title.Contains("Hóa Học"))?.Id;
                    }
                    else if (ub.Title.Contains("25 Chuyên Đề"))
                    {
                        ub.CoverCondition = "Bìa cứng đẹp 93%, gáy sách chắc chắn";
                        ub.WritingLevel = "Có highlight lý thuyết gọn gàng, phần bài tập thực hành sạch";
                        ub.BonusNote ??= "Kèm bảng 150 collocations hay ra thi THPT";
                        ub.PublishYear ??= 2025;
                        ub.ExtraImages ??= "/images/usedbooks/page-tieng-anh-1.svg";
                        ub.RelatedBookId ??= allBooks.FirstOrDefault(b => b.Title.Contains("25 Chuyên Đề"))?.Id;
                    }
                    else
                    {
                        ub.CoverCondition = string.IsNullOrEmpty(ub.CoverCondition) ? "Bìa đẹp, gáy sách chắc chắn" : ub.CoverCondition;
                        ub.WritingLevel = string.IsNullOrEmpty(ub.WritingLevel) ? "Sạch sẽ, chữ in rõ nét" : ub.WritingLevel;
                        ub.PublishYear ??= 2026;
                        ub.RelatedBookId ??= allBooks.FirstOrDefault(b => b.CategoryId == ub.CategoryId)?.Id;
                    }
                }

                if (catBySlug.TryGetValue("lich-su", out var suCatId) && !context.UsedBooks.Any(u => u.CategoryId == suCatId))
                {
                    context.UsedBooks.Add(new UsedBook
                    {
                        Title = "Sơ Đồ Tư Duy Lịch Sử Việt Nam & Thế Giới 2k9 (Mới 96%)",
                        CategoryId = suCatId,
                        Condition = "Mới 96% • Sạch như mới",
                        CoverCondition = "Bìa bóng đẹp 96%, góc cạnh vuông vức, không bong tróc",
                        WritingLevel = "Chưa viết vẽ, trang giấy in màu rõ nét như mới",
                        BonusNote = "Tặng kèm bộ flashcard 50 mốc sự kiện lịch sử trọng tâm",
                        PublishYear = 2026,
                        OriginalPrice = 175000,
                        SalePrice = 75000,
                        ImageUrl = "/images/usedbooks/used-lich-su.svg",
                        ExtraImages = "/images/usedbooks/page-lich-su-1.svg",
                        Description = "Sách in màu trực quan rất dễ thuộc, giá pass siêu tiết kiệm dưới 80k cho học sinh 2k9 ôn thi khối C00 hoặc tốt nghiệp.",
                        ContactLink = "https://zalo.me/0981498710",
                        RelatedBookId = allBooks.FirstOrDefault(b => b.Title.Contains("Lịch Sử"))?.Id,
                        IsSold = false,
                        CreatedAt = new DateTime(2026, 11, 24)
                    });
                }

                context.SaveChanges();
            }
        }

        // Cập nhật các bản ghi UsedBooks cũ còn lưu SĐT Zalo mặc định trước đây
        var legacyUsedBooks = context.UsedBooks
            .Where(u => u.ContactLink.Contains("0988209209") || u.ContactLink.Contains("0988.209.209"))
            .ToList();
        if (legacyUsedBooks.Any())
        {
            foreach (var ub in legacyUsedBooks)
            {
                ub.ContactLink = "https://zalo.me/0981498710";
            }
            context.SaveChanges();
        }

        // Bổ sung các trường đánh giá chuyên sâu cho dữ liệu sách đã tồn tại trước khi migrate
        var booksMissingReview = context.Books
            .Where(b => string.IsNullOrEmpty(b.TargetAudience) || string.IsNullOrEmpty(b.NotSuitableFor) || b.RatingScore <= 0)
            .ToList();

        if (booksMissingReview.Any())
        {
            foreach (var b in booksMissingReview)
            {
                if (b.Title.Contains("Tổng Ôn Toán"))
                {
                    b.TargetAudience = "Học sinh 2k9 bị hổng nền tảng Đại số & Giải tích, muốn hệ thống lại toàn bộ lý thuyết và bài tập chuẩn form mới để chắc chắn đạt 7.5–8.5 điểm.";
                    b.NotSuitableFor = "Các bạn đã nắm rất vững kiến thức cơ bản và chỉ muốn luyện chuyên sâu các câu vận dụng cao mức 9.5–10 điểm.";
                    b.PreviewUrl ??= "https://drive.google.com/drive/folders/demo-preview-toan-tong-on-2k9";
                    b.RatingScore = 4.9;
                }
                else if (b.Title.Contains("Vận Dụng Cao Toán"))
                {
                    b.TargetAudience = "Sĩ tử 2k9 đã vững nền tảng 8+ muốn bứt phá lên 9–9.8 điểm khối A00, A01, D01 và ôn thi Đánh giá năng lực.";
                    b.NotSuitableFor = "Học sinh đang mất gốc hoặc chưa thuộc công thức đạo hàm, nguyên hàm và xác suất cơ bản.";
                    b.PreviewUrl ??= "https://drive.google.com/drive/folders/demo-preview-toan-vdc-2k9";
                    b.RatingScore = 4.9;
                }
                else if (b.Title.Contains("Vật Lí"))
                {
                    b.TargetAudience = "Học sinh 2k9 muốn có vừa sổ tay tra nhanh công thức vừa bộ 50 đề thi thử sát đề minh họa để tăng tốc phản xạ làm bài.";
                    b.NotSuitableFor = "Các bạn chưa học xong lý thuyết cơ bản lớp 12 hoặc chỉ tìm sách bài tập chuyên đề tách riêng từng chương.";
                    b.PreviewUrl ??= "https://drive.google.com/drive/folders/demo-preview-vat-li-2k9";
                    b.RatingScore = 4.8;
                }
                else if (b.Title.Contains("Hóa Học"))
                {
                    b.TargetAudience = "Học sinh 2k9 cần nắm chắc danh pháp IUPAC mới và toàn bộ phản ứng trọng tâm Hóa 12 để tự tin đạt 8+.";
                    b.NotSuitableFor = "Các bạn đang ôn thi học sinh giỏi cấp tỉnh/quốc gia cần chuyên sâu cơ chế phản ứng nâng cao.";
                    b.PreviewUrl ??= "https://drive.google.com/drive/folders/demo-preview-hoa-hoc-2k9";
                    b.RatingScore = 4.8;
                }
                else if (b.Title.Contains("Sinh Học"))
                {
                    b.TargetAudience = "Học sinh khối B00 đặt mục tiêu xét tuyển Y Dược cần rèn kỹ các bài toán phả hệ, quần thể và câu hỏi đúng/sai Sinh học.";
                    b.NotSuitableFor = "Các bạn chỉ thi tốt nghiệp lấy điểm chống liệt hoặc mới bắt đầu học lại từ đầu chương trình Sinh 12.";
                    b.PreviewUrl ??= "https://drive.google.com/drive/folders/demo-preview-sinh-hoc-2k9";
                    b.RatingScore = 4.9;
                }
                else if (b.Title.Contains("Lịch Sử"))
                {
                    b.TargetAudience = "Học sinh khó nhớ mốc thời gian, thích học bằng hình ảnh sơ đồ màu sắc và từ khóa ngắn gọn để đạt 8–9 điểm Sử.";
                    b.NotSuitableFor = "Các bạn thích đọc tài liệu văn xuôi chi tiết dài dòng hoặc cần bộ đề luyện thi trắc nghiệm đơn thuần.";
                    b.PreviewUrl ??= "https://drive.google.com/drive/folders/demo-preview-lich-su-2k9";
                    b.RatingScore = 4.7;
                }
                else if (b.Title.Contains("25 Chuyên Đề"))
                {
                    b.TargetAudience = "Mọi học sinh 2k9 muốn hệ thống chắc ngữ pháp, cụm từ cố định và nâng điểm đọc hiểu Tiếng Anh từ 6 lên 8.5–9+.";
                    b.NotSuitableFor = "Các bạn đã làm hết bộ chuyên đề ngữ pháp cơ bản và chỉ cần sách luyện đề bấm giờ.";
                    b.PreviewUrl ??= "https://drive.google.com/drive/folders/demo-preview-tieng-anh-25cd-2k9";
                    b.RatingScore = 4.9;
                }
                else if (b.Title.Contains("Bộ Đề Luyện Thi Tiếng Anh"))
                {
                    b.TargetAudience = "Học sinh đã có nền tảng ngữ pháp từ 7+ trở lên, muốn cày đề chuẩn cấu trúc mới để nâng tốc độ đọc hiểu lên 9+.";
                    b.NotSuitableFor = "Các bạn đang yếu ngữ pháp căn bản (thì, câu bị động, mệnh đề quan hệ) — nên học cuốn 25 Chuyên Đề trước.";
                    b.PreviewUrl ??= "https://drive.google.com/drive/folders/demo-preview-tieng-anh-de-2k9";
                    b.RatingScore = 4.8;
                }
                else
                {
                    b.TargetAudience = $"Học sinh 2k9 đang hướng tới mục tiêu {b.TargetLevel} muốn ôn luyện bài bản theo chương trình GDPT 2018.";
                    b.NotSuitableFor = "Các bạn không thuộc nhóm mục tiêu điểm số hoặc đã hoàn thành lộ trình tương đương.";
                    b.RatingScore = b.RatingScore <= 0 ? 4.8 : b.RatingScore;
                }
            }

            context.SaveChanges();
        }

        if (!context.BookPreviewPages.Any())
        {
            var books = context.Books.ToList();
            var pages = new List<BookPreviewPage>();

            void AddPages(Book? book, params (string ImageUrl, string Caption)[] items)
            {
                if (book == null) return;
                for (var i = 0; i < items.Length; i++)
                {
                    pages.Add(new BookPreviewPage
                    {
                        BookId = book.Id,
                        ImageUrl = items[i].ImageUrl,
                        PageOrder = i + 1,
                        Caption = items[i].Caption
                    });
                }
            }

            AddPages(books.FirstOrDefault(b => b.Title.Contains("Tổng Ôn Toán")),
                ("/images/previews/preview-toan1-1.svg", "Mục lục chi tiết các chuyên đề Đại số & Giải tích"),
                ("/images/previews/preview-toan1-2.svg", "Trang lý thuyết mẫu: Tính đơn điệu & Cực trị hàm số"),
                ("/images/previews/preview-toan1-3.svg", "Bài tập vận dụng 3 phần chuẩn cấu trúc đề minh họa"));

            AddPages(books.FirstOrDefault(b => b.Title.Contains("Vận Dụng Cao Toán")),
                ("/images/previews/preview-toan2-1.svg", "Mục lục chuyên đề 9+ & Bài toán thực tế"),
                ("/images/previews/preview-toan2-2.svg", "Phân tích tư duy giải nhanh & Mẹo Casio tốc độ"));

            AddPages(books.FirstOrDefault(b => b.Title.Contains("Vật Lí")),
                ("/images/previews/preview-vatli-1.svg", "Sổ tay tóm tắt công thức Vật lí nhiệt & Từ trường"),
                ("/images/previews/preview-vatli-2.svg", "Trang mẫu Đề thực chiến số 01 chuẩn 28 câu"));

            AddPages(books.FirstOrDefault(b => b.Title.Contains("Hóa Học")),
                ("/images/previews/preview-hoahoc-1.svg", "Bảng quy đổi danh pháp IUPAC 2018 & Pin điện"),
                ("/images/previews/preview-hoahoc-2.svg", "Bài tập thực tiễn Ester – Polymer kèm lời giải"));

            AddPages(books.FirstOrDefault(b => b.Title.Contains("Lịch Sử")),
                ("/images/previews/preview-lichsu-1.svg", "Sơ đồ tư duy màu giai đoạn Lịch sử 1945–1975"),
                ("/images/previews/preview-lichsu-2.svg", "Bảng so sánh các chiến lược chiến tranh dễ nhớ"));

            AddPages(books.FirstOrDefault(b => b.Title.Contains("25 Chuyên Đề")),
                ("/images/previews/preview-tienganh-1.svg", "Mục lục 25 chuyên đề Ngữ pháp, Collocations & Phrasal Verbs"),
                ("/images/previews/preview-tienganh-2.svg", "Chiến thuật xử lý bài đọc hiểu 8–10 câu form mới"));

            if (pages.Any())
            {
                context.BookPreviewPages.AddRange(pages);
                context.SaveChanges();
            }
        }

        // Đồng bộ lịch sử đặt giữ 24h cho các sách cũ đang được đánh dấu giữ chỗ trước khi có bảng UsedBookReservations
        var now = DateTime.Now;
        var reservedBooksWithoutHistory = context.UsedBooks
            .Where(u => u.IsReserved && !u.IsSold && !context.UsedBookReservations.Any(r => r.UsedBookId == u.Id))
            .ToList();

        if (reservedBooksWithoutHistory.Any())
        {
            foreach (var ub in reservedBooksWithoutHistory)
            {
                var reservedAt = ub.ReservedAt ?? now;
                var expiresAt = reservedAt.AddHours(24);
                var isExpired = expiresAt <= now;

                var parts = (ub.ReservedBy ?? string.Empty).Split(" - ", 2, StringSplitOptions.TrimEntries);
                var customerName = parts.Length > 0 && !string.IsNullOrWhiteSpace(parts[0])
                    ? parts[0]
                    : "Khách đặt giữ";
                var customerContact = parts.Length > 1 && !string.IsNullOrWhiteSpace(parts[1])
                    ? parts[1]
                    : "Chưa cập nhật";

                if (customerName.Length > 70) customerName = customerName[..70];
                if (customerContact.Length > 60) customerContact = customerContact[..60];

                context.UsedBookReservations.Add(new UsedBookReservation
                {
                    UsedBookId = ub.Id,
                    CustomerName = customerName,
                    CustomerContact = customerContact,
                    ReservedAt = reservedAt,
                    ExpiresAt = expiresAt,
                    Status = isExpired ? ReservationStatus.Expired : ReservationStatus.Active,
                    EndedAt = isExpired ? expiresAt : null
                });

                if (isExpired)
                {
                    ub.IsReserved = false;
                    ub.ReservedBy = null;
                    ub.ReservedAt = null;
                }
            }

            context.SaveChanges();
        }
    }
}

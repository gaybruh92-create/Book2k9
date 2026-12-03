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
                SiteName = "Bookstore 2k9",
                Tagline = "Tủ Sách Luyện Thi & Kho Tài Liệu THPT Chuẩn GDPT 2018",
                Description = "Nền tảng đồng hành cùng học sinh 2k9 chinh phục kỳ thi Tốt nghiệp THPT & Đánh giá năng lực. Cam kết sách chính hãng 100%, tặng kèm kho tài liệu PDF chọn lọc miễn phí.",
                Hotline = "0988.209.209",
                ZaloUrl = "https://zalo.me/0988209209",
                FanpageUrl = "https://facebook.com/bookstore2k9",
                Email = "hotro@bookstore2k9.vn",
                Address = "Số 18 Tạ Quang Bửu, Hai Bà Trưng, Hà Nội",
                HeroTitle = "Bứt Phá Điểm Số THPT Cùng Tủ Sách & Tài Liệu 2k9",
                HeroSubtitle = "Tổng hợp đầu sách luyện thi chất lượng nhất từ các thầy cô hàng đầu và kho đề thi thử, công thức PDF tải miễn phí mỗi ngày."
            });
            context.SaveChanges();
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
                        OriginalPrice = 220000,
                        SalePrice = 95000,
                        ImageUrl = "/images/usedbooks/used-toan.svg",
                        Description = "Sách của anh chị 2k8 giữ rất kỹ, bọc bìa kiếng sạch sẽ, gáy nguyên vẹn, không gạch xóa bên trong. Tặng kèm tờ note công thức giải nhanh.",
                        ContactLink = "https://zalo.me/0988209209",
                        IsSold = false,
                        CreatedAt = usedBaseDate.AddDays(1)
                    },
                    new()
                    {
                        Title = "Sổ Tay & 50 Đề Thực Chiến Vật Lí THPT (Pass giá sinh viên)",
                        CategoryId = catBySlug.GetValueOrDefault("vat-li", fallbackCatId),
                        Condition = "Mới 90% • Có ghi chú bút chì nhẹ",
                        OriginalPrice = 210000,
                        SalePrice = 85000,
                        ImageUrl = "/images/usedbooks/used-vat-li.svg",
                        Description = "Đã làm khoảng 6 đề đầu bằng bút chì dễ tẩy, 44 đề còn lại trắng tinh. Đầy đủ phần đáp án và giải thích chi tiết từng câu đồ thị.",
                        ContactLink = "https://zalo.me/0988209209",
                        IsSold = false,
                        CreatedAt = usedBaseDate.AddDays(2)
                    },
                    new()
                    {
                        Title = "Làm Chủ Hóa Học Hữu Cơ & Vô Cơ Theo GDPT 2018 (Mới 98%)",
                        CategoryId = catBySlug.GetValueOrDefault("hoa-hoc", fallbackCatId),
                        Condition = "Mới 98% • Gần như chưa dùng",
                        OriginalPrice = 195000,
                        SalePrice = 89000,
                        ImageUrl = "/images/usedbooks/used-hoa-hoc.svg",
                        Description = "Mua dư một cuốn nên pass lại rẻ cho bạn nào cần ôn nền tảng Hóa 12 theo chương trình mới. Giấy dày đẹp, còn nguyên mùi giấy mới.",
                        ContactLink = "https://facebook.com/bookstore2k9",
                        IsSold = false,
                        CreatedAt = usedBaseDate.AddDays(3)
                    },
                    new()
                    {
                        Title = "25 Chuyên Đề Ngữ Pháp & Đọc Hiểu Tiếng Anh (Cô Trang Anh)",
                        CategoryId = catBySlug.GetValueOrDefault("tieng-anh", fallbackCatId),
                        Condition = "Mới 92% • Có highlight lý thuyết",
                        OriginalPrice = 240000,
                        SalePrice = 105000,
                        ImageUrl = "/images/usedbooks/used-tieng-anh.svg",
                        Description = "Sách đã highlight gọn phần công thức ngữ pháp trọng tâm giúp ôn nhanh, phần bài tập thực hành vẫn sạch sẽ.",
                        ContactLink = "https://zalo.me/0988209209",
                        IsSold = true,
                        CreatedAt = usedBaseDate.AddDays(4)
                    }
                };

                context.UsedBooks.AddRange(usedBooks);
                context.SaveChanges();
            }
        }
    }
}

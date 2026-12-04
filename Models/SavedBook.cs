namespace Bookstore2k9.Models;

/// <summary>
/// Sách quan tâm / yêu thích được học viên lưu vào tài khoản.
/// </summary>
public class SavedBook
{
    public int Id { get; set; }

    public int StudentUserId { get; set; }
    public StudentUser? StudentUser { get; set; }

    public int BookId { get; set; }
    public Book? Book { get; set; }

    public DateTime SavedAt { get; set; } = DateTime.Now;
}

namespace Bookstore2k9.Models;

/// <summary>
/// Sách cũ Pass rẻ được học viên lưu vào tủ sách quan tâm cá nhân.
/// </summary>
public class SavedUsedBook
{
    public int Id { get; set; }

    public int StudentUserId { get; set; }
    public StudentUser? StudentUser { get; set; }

    public int UsedBookId { get; set; }
    public UsedBook? UsedBook { get; set; }

    public DateTime SavedAt { get; set; } = DateTime.Now;
}

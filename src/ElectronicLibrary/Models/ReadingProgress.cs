namespace ElectronicLibrary.Models;

public sealed class ReadingProgress
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int? CurrentChapterId { get; set; }
    public BookChapter? CurrentChapter { get; set; }
    public double Percent { get; set; }
    public int ScrollOffset { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

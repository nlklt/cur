namespace ElectronicLibrary.Models;

public sealed class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? AuthorId { get; set; }
    public User? Author { get; set; }
    public string AuthorDisplayName { get; set; } = string.Empty;
    public PublicationStatus Status { get; set; } = PublicationStatus.Published;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? CoverPath { get; set; }

    public ICollection<BookChapter> Chapters { get; set; } = new List<BookChapter>();
    public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    public ICollection<BookRating> Ratings { get; set; } = new List<BookRating>();
    public ICollection<BookReview> Reviews { get; set; } = new List<BookReview>();
    public ICollection<ReadingProgress> ReadingProgresses { get; set; } = new List<ReadingProgress>();
    public ICollection<UserBookListItem> UserBookListItems { get; set; } = new List<UserBookListItem>();
}

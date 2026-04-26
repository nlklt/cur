namespace ElectronicLibrary.Models;

public sealed class User
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Reader;
    public bool IsBlocked { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<Book> AuthoredBooks { get; set; } = new List<Book>();
    public ICollection<BookRating> Ratings { get; set; } = new List<BookRating>();
    public ICollection<BookReview> Reviews { get; set; } = new List<BookReview>();
    public ICollection<ReadingProgress> ReadingProgresses { get; set; } = new List<ReadingProgress>();
    public ICollection<UserBookListItem> BookListItems { get; set; } = new List<UserBookListItem>();
    public ICollection<RoleChangeRequest> RoleChangeRequests { get; set; } = new List<RoleChangeRequest>();
}

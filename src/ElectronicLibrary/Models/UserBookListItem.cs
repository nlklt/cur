namespace ElectronicLibrary.Models;

public sealed class UserBookListItem
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public UserBookListType ListType { get; set; }
    public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;
}

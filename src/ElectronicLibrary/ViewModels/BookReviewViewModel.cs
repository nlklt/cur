using ElectronicLibrary.Services;

namespace ElectronicLibrary.ViewModels;

public sealed class BookReviewViewModel
{
    public BookReviewViewModel(BookReviewItem item)
    {
        Id = item.Id;
        UserLogin = item.UserLogin;
        Text = item.Text;
        CreatedAtUtc = item.CreatedAtUtc;
    }

    public int Id { get; }
    public string UserLogin { get; }
    public string Text { get; }
    public DateTime CreatedAtUtc { get; }
}

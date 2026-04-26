using ElectronicLibrary.Services;

namespace ElectronicLibrary.ViewModels;

public sealed class BookChapterViewModel
{
    public BookChapterViewModel(BookChapterItem item)
    {
        Id = item.Id;
        OrderNumber = item.OrderNumber;
        Title = item.Title;
        Content = item.Content;
    }

    public int Id { get; }
    public int OrderNumber { get; }
    public string Title { get; }
    public string Content { get; }
    public string DisplayTitle => $"Глава {OrderNumber}. {Title}";
}

using ElectronicLibrary.Models;
using ElectronicLibrary.Services;

namespace ElectronicLibrary.ViewModels;

public sealed class BookCardViewModel
{
    public BookCardViewModel(BookCatalogItem item)
    {
        Id = item.Id;
        Title = item.Title;
        Description = item.Description;
        Author = item.Author;
        Genres = item.Genres;
        Status = item.Status;
        ChapterCount = item.ChapterCount;
        AverageRating = item.AverageRating;
        ReviewCount = item.ReviewCount;
        UpdatedAtUtc = item.UpdatedAtUtc;
    }

    public int Id { get; }
    public string Title { get; }
    public string Description { get; }
    public string Author { get; }
    public IReadOnlyCollection<string> Genres { get; }
    public string GenresText => string.Join(", ", Genres);
    public PublicationStatus Status { get; }
    public string StatusText => Status switch
    {
        PublicationStatus.Draft => "Черновик",
        PublicationStatus.Moderation => "На модерации",
        PublicationStatus.Published => "Опубликовано",
        PublicationStatus.Hidden => "Скрыто",
        PublicationStatus.Blocked => "Заблокировано",
        _ => Status.ToString()
    };

    public int ChapterCount { get; }
    public double AverageRating { get; }
    public int ReviewCount { get; }
    public DateTime UpdatedAtUtc { get; }
    public string RatingText => AverageRating == 0 ? "Нет оценок" : $"{AverageRating:0.0} / 5";
}

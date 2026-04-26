using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicLibrary.Models;
using ElectronicLibrary.Services;

namespace ElectronicLibrary.ViewModels;

public sealed partial class BookDetailsViewModel : BaseViewModel
{
    private readonly IBookCatalogService _bookCatalogService;
    private readonly IUserSessionService _userSessionService;
    private readonly INavigationService _navigationService;
    private int _bookId;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private string _author = string.Empty;

    [ObservableProperty]
    private string _genresText = string.Empty;

    [ObservableProperty]
    private string _statusText = string.Empty;

    [ObservableProperty]
    private string _ratingText = string.Empty;

    [ObservableProperty]
    private string _reviewCountText = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _message = string.Empty;

    public BookDetailsViewModel(IBookCatalogService bookCatalogService, IUserSessionService userSessionService, INavigationService navigationService)
    {
        _bookCatalogService = bookCatalogService;
        _userSessionService = userSessionService;
        _navigationService = navigationService;
    }

    public ObservableCollection<BookChapterViewModel> Chapters { get; } = new();
    public ObservableCollection<BookReviewViewModel> Reviews { get; } = new();
    public bool CanUseReaderFeatures => _userSessionService.CurrentUser.Role >= UserRole.Reader;

    public async Task LoadAsync(int bookId)
    {
        _bookId = bookId;
        IsLoading = true;
        Message = string.Empty;
        try
        {
            var includeNonPublished = _userSessionService.CurrentUser.Role == UserRole.Administrator;
            var book = await _bookCatalogService.GetBookDetailsAsync(bookId, includeNonPublished);
            if (book is null)
            {
                Message = "Книга не найдена или недоступна для текущей роли.";
                return;
            }

            Title = book.Title;
            Description = book.Description;
            Author = book.Author;
            GenresText = string.Join(", ", book.Genres);
            StatusText = book.Status switch
            {
                PublicationStatus.Draft => "Черновик",
                PublicationStatus.Moderation => "На модерации",
                PublicationStatus.Published => "Опубликовано",
                PublicationStatus.Hidden => "Скрыто",
                PublicationStatus.Blocked => "Заблокировано",
                _ => book.Status.ToString()
            };
            RatingText = book.AverageRating == 0 ? "Нет оценок" : $"{book.AverageRating:0.0} / 5";
            ReviewCountText = $"Отзывов: {book.ReviewCount}";

            Chapters.Clear();
            foreach (var chapter in book.Chapters)
            {
                Chapters.Add(new BookChapterViewModel(chapter));
            }

            Reviews.Clear();
            foreach (var review in book.Reviews)
            {
                Reviews.Add(new BookReviewViewModel(review));
            }
        }
        catch (Exception exception)
        {
            Message = $"Не удалось открыть книгу: {exception.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void BackToCatalog() => _navigationService.NavigateToCatalog();

    [RelayCommand]
    public void AddToMyBooks()
    {
        Message = CanUseReaderFeatures
            ? "Добавление в личные списки будет реализовано следующим этапом."
            : "Войдите или зарегистрируйтесь, чтобы добавлять книги в личные списки.";
    }

    [RelayCommand]
    public void StartReading()
    {
        if (Chapters.Count == 0)
        {
            Message = "У книги пока нет глав.";
            return;
        }

        _navigationService.NavigateToReader(_bookId);
    }
}

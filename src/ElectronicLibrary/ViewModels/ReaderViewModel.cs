using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicLibrary.Models;
using ElectronicLibrary.Services;

namespace ElectronicLibrary.ViewModels;

public sealed partial class ReaderViewModel : BaseViewModel
{
    private readonly IBookCatalogService _bookCatalogService;
    private readonly IUserSessionService _userSessionService;
    private readonly INavigationService _navigationService;
    private int _bookId;

    [ObservableProperty]
    private string _bookTitle = string.Empty;

    [ObservableProperty]
    private BookChapterViewModel? _selectedChapter;

    [ObservableProperty]
    private double _progressPercent;

    [ObservableProperty]
    private string _message = string.Empty;

    public ReaderViewModel(IBookCatalogService bookCatalogService, IUserSessionService userSessionService, INavigationService navigationService)
    {
        _bookCatalogService = bookCatalogService;
        _userSessionService = userSessionService;
        _navigationService = navigationService;
    }

    public ObservableCollection<BookChapterViewModel> Chapters { get; } = new();

    public async Task LoadAsync(int bookId)
    {
        _bookId = bookId;
        var includeNonPublished = _userSessionService.CurrentUser.Role == UserRole.Administrator;
        var book = await _bookCatalogService.GetBookDetailsAsync(bookId, includeNonPublished);
        if (book is null)
        {
            Message = "Книга не найдена.";
            return;
        }

        BookTitle = book.Title;
        Chapters.Clear();
        foreach (var chapter in book.Chapters)
        {
            Chapters.Add(new BookChapterViewModel(chapter));
        }

        SelectedChapter = Chapters.FirstOrDefault();
        if (_userSessionService.CurrentUser.Id is int userId)
        {
            var progress = await _bookCatalogService.GetReadingProgressAsync(bookId, userId);
            ProgressPercent = progress?.Percent ?? 0;
            SelectedChapter = Chapters.FirstOrDefault(chapter => chapter.Id == progress?.CurrentChapterId) ?? SelectedChapter;
        }
    }

    [RelayCommand]
    public async Task SaveProgressAsync()
    {
        if (_userSessionService.CurrentUser.Id is not int userId)
        {
            Message = "Прогресс чтения сохраняется только для авторизованных пользователей.";
            return;
        }

        if (SelectedChapter is null)
        {
            Message = "Выберите главу.";
            return;
        }

        await _bookCatalogService.SaveReadingProgressAsync(_bookId, userId, SelectedChapter.Id, ProgressPercent, 0);
        Message = "Прогресс чтения сохранен.";
    }

    [RelayCommand]
    public void BackToDetails() => _navigationService.NavigateToBookDetails(_bookId);
}

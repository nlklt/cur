using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicLibrary.Models;
using ElectronicLibrary.Services;

namespace ElectronicLibrary.ViewModels;

public sealed partial class CatalogViewModel : BaseViewModel
{
    private readonly IBookCatalogService _bookCatalogService;
    private readonly IUserSessionService _userSessionService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string? _selectedGenre;

    [ObservableProperty]
    private string? _selectedAuthor;

    [ObservableProperty]
    private string _selectedSortMode = "Название";

    [ObservableProperty]
    private PublicationStatus? _selectedStatus;

    [ObservableProperty]
    private string _writerSearchText = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public CatalogViewModel(IBookCatalogService bookCatalogService, IUserSessionService userSessionService, INavigationService navigationService)
    {
        _bookCatalogService = bookCatalogService;
        _userSessionService = userSessionService;
        _navigationService = navigationService;
        BooksView = CollectionViewSource.GetDefaultView(Books);
        BooksView.Filter = FilterBook;
        BooksView.SortDescriptions.Add(new SortDescription(nameof(BookCardViewModel.Title), ListSortDirection.Ascending));
        _userSessionService.CurrentUserChanged += OnCurrentUserChanged;
    }

    public ObservableCollection<BookCardViewModel> Books { get; } = new();
    public ICollectionView BooksView { get; }
    public ObservableCollection<string> Genres { get; } = new();
    public ObservableCollection<string> Authors { get; } = new();
    public IReadOnlyCollection<string> SortModes { get; } = new[] { "Название", "Автор", "Оценка", "Дата обновления" };
    public IReadOnlyCollection<PublicationStatus> PublicationStatuses { get; } = Enum.GetValues<PublicationStatus>();
    public bool IsAdministrator => _userSessionService.CurrentUser.Role == UserRole.Administrator;

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            Books.Clear();
            var includeNonPublished = _userSessionService.CurrentUser.Role == UserRole.Administrator;
            var items = await _bookCatalogService.GetCatalogAsync(includeNonPublished);
            foreach (var item in items)
            {
                Books.Add(new BookCardViewModel(item));
            }

            RebuildFilterDictionaries();
            BooksView.Refresh();
            StatusMessage = $"Загружено книг: {Books.Count}";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Не удалось загрузить каталог: {exception.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void ResetFilters()
    {
        SearchText = string.Empty;
        SelectedGenre = null;
        SelectedAuthor = null;
        SelectedStatus = null;
        WriterSearchText = string.Empty;
        SelectedSortMode = "Название";
        ApplySorting();
        BooksView.Refresh();
    }

    [RelayCommand]
    public void OpenBook(BookCardViewModel? book)
    {
        if (book is null)
        {
            return;
        }

        _navigationService.NavigateToBookDetails(book.Id);
    }

    [RelayCommand(CanExecute = nameof(CanExecuteAdminAction))]
    public void EditBook(BookCardViewModel? book)
    {
        if (book is not null)
        {
            StatusMessage = $"Редактирование книги '{book.Title}' будет реализовано в разделе администратора.";
        }
    }

    [RelayCommand(CanExecute = nameof(CanExecuteAdminAction))]
    public void DeleteBook(BookCardViewModel? book)
    {
        if (book is not null)
        {
            StatusMessage = $"Удаление книги '{book.Title}' требует диалога подтверждения и будет добавлено позже.";
        }
    }

    partial void OnSearchTextChanged(string value) => BooksView.Refresh();
    partial void OnSelectedGenreChanged(string? value) => BooksView.Refresh();
    partial void OnSelectedAuthorChanged(string? value) => BooksView.Refresh();
    partial void OnSelectedStatusChanged(PublicationStatus? value) => BooksView.Refresh();
    partial void OnWriterSearchTextChanged(string value) => BooksView.Refresh();

    partial void OnSelectedSortModeChanged(string value)
    {
        ApplySorting();
        BooksView.Refresh();
    }

    private bool FilterBook(object item)
    {
        if (item is not BookCardViewModel book)
        {
            return false;
        }

        if (!MatchesSearchText(book))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(SelectedGenre) && !book.Genres.Contains(SelectedGenre))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(SelectedAuthor) && !string.Equals(book.Author, SelectedAuthor, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (IsAdministrator && SelectedStatus.HasValue && book.Status != SelectedStatus.Value)
        {
            return false;
        }

        return !IsAdministrator
            || string.IsNullOrWhiteSpace(WriterSearchText)
            || book.Author.Contains(WriterSearchText, StringComparison.OrdinalIgnoreCase);
    }

    private bool MatchesSearchText(BookCardViewModel book)
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            return true;
        }

        return book.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
            || book.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
            || book.Author.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
            || book.GenresText.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
    }

    private void ApplySorting()
    {
        BooksView.SortDescriptions.Clear();
        switch (SelectedSortMode)
        {
            case "Автор":
                BooksView.SortDescriptions.Add(new SortDescription(nameof(BookCardViewModel.Author), ListSortDirection.Ascending));
                BooksView.SortDescriptions.Add(new SortDescription(nameof(BookCardViewModel.Title), ListSortDirection.Ascending));
                break;
            case "Оценка":
                BooksView.SortDescriptions.Add(new SortDescription(nameof(BookCardViewModel.AverageRating), ListSortDirection.Descending));
                BooksView.SortDescriptions.Add(new SortDescription(nameof(BookCardViewModel.Title), ListSortDirection.Ascending));
                break;
            case "Дата обновления":
                BooksView.SortDescriptions.Add(new SortDescription(nameof(BookCardViewModel.UpdatedAtUtc), ListSortDirection.Descending));
                break;
            default:
                BooksView.SortDescriptions.Add(new SortDescription(nameof(BookCardViewModel.Title), ListSortDirection.Ascending));
                break;
        }
    }

    private void RebuildFilterDictionaries()
    {
        Genres.Clear();
        Authors.Clear();

        foreach (var genre in Books.SelectMany(book => book.Genres).Distinct().OrderBy(name => name))
        {
            Genres.Add(genre);
        }

        foreach (var author in Books.Select(book => book.Author).Distinct().OrderBy(name => name))
        {
            Authors.Add(author);
        }
    }

    private bool CanExecuteAdminAction(BookCardViewModel? book) => IsAdministrator && book is not null;

    private async void OnCurrentUserChanged(object? sender, EventArgs e)
    {
        OnPropertyChanged(nameof(IsAdministrator));
        EditBookCommand.NotifyCanExecuteChanged();
        DeleteBookCommand.NotifyCanExecuteChanged();
        await LoadAsync();
    }
}

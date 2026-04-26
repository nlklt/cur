using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicLibrary.Models;
using ElectronicLibrary.Services;

namespace ElectronicLibrary.ViewModels;

public sealed partial class MainViewModel : BaseViewModel
{
    private readonly INavigationService _navigationService;
    private readonly IUserSessionService _userSessionService;

    [ObservableProperty]
    private BaseViewModel _currentPage;

    public MainViewModel(INavigationService navigationService, IUserSessionService userSessionService)
    {
        _navigationService = navigationService;
        _userSessionService = userSessionService;
        _currentPage = _navigationService.CurrentPage;
        _navigationService.CurrentPageChanged += OnCurrentPageChanged;
        _userSessionService.CurrentUserChanged += OnCurrentUserChanged;
    }

    public CurrentUser CurrentUser => _userSessionService.CurrentUser;
    public UserRole CurrentRole => CurrentUser.Role;
    public string RoleText => CurrentRole switch
    {
        UserRole.Guest => "Роль: гость",
        UserRole.Reader => "Роль: читатель",
        UserRole.Writer => "Роль: писатель",
        UserRole.Administrator => "Роль: администратор",
        _ => "Роль неизвестна"
    };

    public bool IsGuest => CurrentRole == UserRole.Guest;
    public bool IsReaderOrAbove => CurrentRole >= UserRole.Reader;
    public bool IsWriterOrAbove => CurrentRole >= UserRole.Writer;
    public bool IsAdministrator => CurrentRole == UserRole.Administrator;

    [RelayCommand]
    public void ShowCatalog() => _navigationService.NavigateToCatalog();

    [RelayCommand]
    public void ShowLogin() => _navigationService.NavigateToLogin();

    [RelayCommand]
    public void ShowRegister() => _navigationService.NavigateToRegister();

    [RelayCommand]
    public void Logout()
    {
        _userSessionService.Logout();
        _navigationService.NavigateToCatalog();
    }

    private void OnCurrentPageChanged(object? sender, EventArgs e) => CurrentPage = _navigationService.CurrentPage;

    private void OnCurrentUserChanged(object? sender, EventArgs e)
    {
        OnPropertyChanged(nameof(CurrentUser));
        OnPropertyChanged(nameof(CurrentRole));
        OnPropertyChanged(nameof(RoleText));
        OnPropertyChanged(nameof(IsGuest));
        OnPropertyChanged(nameof(IsReaderOrAbove));
        OnPropertyChanged(nameof(IsWriterOrAbove));
        OnPropertyChanged(nameof(IsAdministrator));
    }
}

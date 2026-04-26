using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicLibrary.Services;

namespace ElectronicLibrary.ViewModels;

public sealed partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IUserSessionService _userSessionService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _login = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _message = string.Empty;

    public LoginViewModel(IAuthService authService, IUserSessionService userSessionService, INavigationService navigationService)
    {
        _authService = authService;
        _userSessionService = userSessionService;
        _navigationService = navigationService;
    }

    [RelayCommand]
    public async Task SubmitAsync()
    {
        var result = await _authService.LoginAsync(Login, Password);
        if (!result.IsSuccess || result.User is null)
        {
            Message = result.Message;
            return;
        }

        _userSessionService.SetCurrentUser(result.User);
        _navigationService.NavigateToCatalog();
    }
}

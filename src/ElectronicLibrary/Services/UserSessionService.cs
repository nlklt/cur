namespace ElectronicLibrary.Services;

public sealed class UserSessionService : IUserSessionService
{
    private CurrentUser _currentUser = CurrentUser.Guest;

    public event EventHandler? CurrentUserChanged;

    public CurrentUser CurrentUser => _currentUser;

    public void SetCurrentUser(CurrentUser user)
    {
        _currentUser = user;
        CurrentUserChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Logout() => SetCurrentUser(CurrentUser.Guest);
}

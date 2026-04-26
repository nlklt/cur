namespace ElectronicLibrary.Services;

public interface IUserSessionService
{
    event EventHandler? CurrentUserChanged;
    CurrentUser CurrentUser { get; }
    void SetCurrentUser(CurrentUser user);
    void Logout();
}

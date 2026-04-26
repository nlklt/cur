namespace ElectronicLibrary.Services;

public interface IAuthService
{
    Task<AuthResult> LoginAsync(string login, string password, CancellationToken cancellationToken = default);
    Task<AuthResult> RegisterAsync(string login, string email, string password, CancellationToken cancellationToken = default);
}

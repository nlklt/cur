using ElectronicLibrary.Data;
using ElectronicLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace ElectronicLibrary.Services;

public sealed class AuthService : IAuthService
{
    private readonly LibraryDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(LibraryDbContext dbContext, IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResult> LoginAsync(string login, string password, CancellationToken cancellationToken = default)
    {
        var normalizedLogin = login.Trim();
        var user = await _dbContext.Users.FirstOrDefaultAsync(item => item.Login == normalizedLogin, cancellationToken);
        if (user is null)
        {
            return AuthResult.Failure("Пользователь не найден.");
        }

        if (user.IsBlocked)
        {
            return AuthResult.Failure("Пользователь заблокирован.");
        }

        if (!_passwordHasher.Verify(password, user.PasswordHash))
        {
            return AuthResult.Failure("Неверный пароль.");
        }

        return AuthResult.Success(new CurrentUser(user.Id, user.Login, user.Role));
    }

    public async Task<AuthResult> RegisterAsync(string login, string email, string password, CancellationToken cancellationToken = default)
    {
        var normalizedLogin = login.Trim();
        var normalizedEmail = email.Trim();

        if (normalizedLogin.Length < 3)
        {
            return AuthResult.Failure("Логин должен содержать минимум 3 символа.");
        }

        if (password.Length < 6)
        {
            return AuthResult.Failure("Пароль должен содержать минимум 6 символов.");
        }

        var isLoginUsed = await _dbContext.Users.AnyAsync(user => user.Login == normalizedLogin, cancellationToken);
        if (isLoginUsed)
        {
            return AuthResult.Failure("Этот логин уже занят.");
        }

        var isEmailUsed = await _dbContext.Users.AnyAsync(user => user.Email == normalizedEmail, cancellationToken);
        if (isEmailUsed)
        {
            return AuthResult.Failure("Этот email уже занят.");
        }

        var user = new User
        {
            Login = normalizedLogin,
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(password),
            Role = UserRole.Reader
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return AuthResult.Success(new CurrentUser(user.Id, user.Login, user.Role));
    }
}

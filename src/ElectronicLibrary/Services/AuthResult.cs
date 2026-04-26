namespace ElectronicLibrary.Services;

public sealed record AuthResult(bool IsSuccess, string Message, CurrentUser? User)
{
    public static AuthResult Success(CurrentUser user) => new(true, string.Empty, user);
    public static AuthResult Failure(string message) => new(false, message, null);
}

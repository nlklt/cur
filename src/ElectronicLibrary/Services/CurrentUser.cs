using ElectronicLibrary.Models;

namespace ElectronicLibrary.Services;

public sealed record CurrentUser(int? Id, string Login, UserRole Role)
{
    public static CurrentUser Guest { get; } = new(null, "Гость", UserRole.Guest);
    public bool IsAuthenticated => Id.HasValue;
}

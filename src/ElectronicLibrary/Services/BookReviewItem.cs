namespace ElectronicLibrary.Services;

public sealed record BookReviewItem(int Id, string UserLogin, string Text, DateTime CreatedAtUtc);

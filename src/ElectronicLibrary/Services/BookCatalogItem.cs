using ElectronicLibrary.Models;

namespace ElectronicLibrary.Services;

public sealed record BookCatalogItem(
    int Id,
    string Title,
    string Description,
    string Author,
    IReadOnlyCollection<string> Genres,
    PublicationStatus Status,
    int ChapterCount,
    double AverageRating,
    int ReviewCount,
    DateTime UpdatedAtUtc);

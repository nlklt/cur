using ElectronicLibrary.Models;

namespace ElectronicLibrary.Services;

public sealed record BookDetailsItem(
    int Id,
    string Title,
    string Description,
    string Author,
    IReadOnlyCollection<string> Genres,
    PublicationStatus Status,
    double AverageRating,
    int ReviewCount,
    IReadOnlyCollection<BookChapterItem> Chapters,
    IReadOnlyCollection<BookReviewItem> Reviews);

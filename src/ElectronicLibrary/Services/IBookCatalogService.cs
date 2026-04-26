namespace ElectronicLibrary.Services;

public interface IBookCatalogService
{
    Task<IReadOnlyCollection<BookCatalogItem>> GetCatalogAsync(bool includeNonPublished, CancellationToken cancellationToken = default);
    Task<BookDetailsItem?> GetBookDetailsAsync(int bookId, bool includeNonPublished, CancellationToken cancellationToken = default);
    Task<ReadingProgressItem?> GetReadingProgressAsync(int bookId, int userId, CancellationToken cancellationToken = default);
    Task SaveReadingProgressAsync(int bookId, int userId, int currentChapterId, double percent, int scrollOffset, CancellationToken cancellationToken = default);
}

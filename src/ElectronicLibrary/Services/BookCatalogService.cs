using ElectronicLibrary.Data;
using ElectronicLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace ElectronicLibrary.Services;

public sealed class BookCatalogService : IBookCatalogService
{
    private readonly LibraryDbContext _dbContext;

    public BookCatalogService(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<BookCatalogItem>> GetCatalogAsync(bool includeNonPublished, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Books
            .AsNoTracking()
            .Include(book => book.BookGenres)
            .ThenInclude(bookGenre => bookGenre.Genre)
            .Include(book => book.Chapters)
            .Include(book => book.Ratings)
            .Include(book => book.Reviews)
            .AsQueryable();

        if (!includeNonPublished)
        {
            query = query.Where(book => book.Status == PublicationStatus.Published);
        }

        var books = await query.OrderBy(book => book.Title).ToListAsync(cancellationToken);

        return books.Select(book => new BookCatalogItem(
                book.Id,
                book.Title,
                book.Description,
                book.AuthorDisplayName,
                book.BookGenres.Select(bookGenre => bookGenre.Genre.Name).OrderBy(name => name).ToArray(),
                book.Status,
                book.Chapters.Count,
                book.Ratings.Count == 0 ? 0 : Math.Round(book.Ratings.Average(rating => rating.Stars), 1),
                book.Reviews.Count(review => !review.IsDeletedByAdministrator),
                book.UpdatedAtUtc))
            .ToArray();
    }


    public async Task<BookDetailsItem?> GetBookDetailsAsync(int bookId, bool includeNonPublished, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Books
            .AsNoTracking()
            .Include(book => book.BookGenres)
            .ThenInclude(bookGenre => bookGenre.Genre)
            .Include(book => book.Chapters)
            .Include(book => book.Ratings)
            .Include(book => book.Reviews)
            .ThenInclude(review => review.User)
            .AsQueryable();

        if (!includeNonPublished)
        {
            query = query.Where(book => book.Status == PublicationStatus.Published);
        }

        var book = await query.FirstOrDefaultAsync(item => item.Id == bookId, cancellationToken);
        if (book is null)
        {
            return null;
        }

        var reviews = book.Reviews
            .Where(review => !review.IsDeletedByAdministrator)
            .OrderByDescending(review => review.CreatedAtUtc)
            .Select(review => new BookReviewItem(review.Id, review.User.Login, review.Text, review.CreatedAtUtc))
            .ToArray();

        return new BookDetailsItem(
            book.Id,
            book.Title,
            book.Description,
            book.AuthorDisplayName,
            book.BookGenres.Select(bookGenre => bookGenre.Genre.Name).OrderBy(name => name).ToArray(),
            book.Status,
            book.Ratings.Count == 0 ? 0 : Math.Round(book.Ratings.Average(rating => rating.Stars), 1),
            reviews.Length,
            book.Chapters.OrderBy(chapter => chapter.OrderNumber).Select(chapter => new BookChapterItem(chapter.Id, chapter.OrderNumber, chapter.Title, chapter.Content)).ToArray(),
            reviews);
    }

    public async Task<ReadingProgressItem?> GetReadingProgressAsync(int bookId, int userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ReadingProgresses
            .AsNoTracking()
            .Where(progress => progress.BookId == bookId && progress.UserId == userId)
            .Select(progress => new ReadingProgressItem(progress.CurrentChapterId, progress.Percent, progress.ScrollOffset))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task SaveReadingProgressAsync(int bookId, int userId, int currentChapterId, double percent, int scrollOffset, CancellationToken cancellationToken = default)
    {
        var normalizedPercent = Math.Clamp(percent, 0, 100);
        var progress = await _dbContext.ReadingProgresses
            .FirstOrDefaultAsync(item => item.BookId == bookId && item.UserId == userId, cancellationToken);

        if (progress is null)
        {
            progress = new ReadingProgress
            {
                BookId = bookId,
                UserId = userId
            };
            _dbContext.ReadingProgresses.Add(progress);
        }

        progress.CurrentChapterId = currentChapterId;
        progress.Percent = normalizedPercent;
        progress.ScrollOffset = scrollOffset;
        progress.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

}

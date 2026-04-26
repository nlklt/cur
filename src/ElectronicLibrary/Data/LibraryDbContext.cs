using ElectronicLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace ElectronicLibrary.Data;

public sealed class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookChapter> BookChapters => Set<BookChapter>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<BookGenre> BookGenres => Set<BookGenre>();
    public DbSet<BookRating> BookRatings => Set<BookRating>();
    public DbSet<BookReview> BookReviews => Set<BookReview>();
    public DbSet<ReadingProgress> ReadingProgresses => Set<ReadingProgress>();
    public DbSet<UserBookListItem> UserBookListItems => Set<UserBookListItem>();
    public DbSet<RoleChangeRequest> RoleChangeRequests => Set<RoleChangeRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUsers(modelBuilder);
        ConfigureBooks(modelBuilder);
        ConfigureBookChapters(modelBuilder);
        ConfigureGenres(modelBuilder);
        ConfigureRatings(modelBuilder);
        ConfigureReviews(modelBuilder);
        ConfigureReadingProgress(modelBuilder);
        ConfigureUserBookList(modelBuilder);
        ConfigureRoleChangeRequests(modelBuilder);
        SeedData(modelBuilder);
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(nameof(User.Id)).HasColumnName("id");
            entity.Property(nameof(User.Login)).HasColumnName("login");
            entity.Property(nameof(User.Email)).HasColumnName("email");
            entity.Property(nameof(User.PasswordHash)).HasColumnName("password_hash");
            entity.Property(nameof(User.Role)).HasColumnName("role");
            entity.Property(nameof(User.IsBlocked)).HasColumnName("is_blocked");
            entity.Property(nameof(User.CreatedAtUtc)).HasColumnName("created_at_utc");
            entity.ToTable("users");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Login).HasMaxLength(64).IsRequired();
            entity.Property(user => user.Email).HasMaxLength(256).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(user => user.Role).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.HasIndex(user => user.Login).IsUnique();
            entity.HasIndex(user => user.Email).IsUnique();
        });
    }

    private static void ConfigureBooks(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(nameof(Book.Id)).HasColumnName("id");
            entity.Property(nameof(Book.Title)).HasColumnName("title");
            entity.Property(nameof(Book.Description)).HasColumnName("description");
            entity.Property(nameof(Book.AuthorId)).HasColumnName("author_id");
            entity.Property(nameof(Book.AuthorDisplayName)).HasColumnName("author_display_name");
            entity.Property(nameof(Book.Status)).HasColumnName("status");
            entity.Property(nameof(Book.CreatedAtUtc)).HasColumnName("created_at_utc");
            entity.Property(nameof(Book.UpdatedAtUtc)).HasColumnName("updated_at_utc");
            entity.Property(nameof(Book.CoverPath)).HasColumnName("cover_path");
            entity.ToTable("books");
            entity.HasKey(book => book.Id);
            entity.Property(book => book.Title).HasMaxLength(256).IsRequired();
            entity.Property(book => book.Description).HasMaxLength(4096).IsRequired();
            entity.Property(book => book.AuthorDisplayName).HasMaxLength(256).IsRequired();
            entity.Property(book => book.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(book => book.CoverPath).HasMaxLength(1024);
            entity.HasOne(book => book.Author)
                .WithMany(user => user.AuthoredBooks)
                .HasForeignKey(book => book.AuthorId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    private static void ConfigureBookChapters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookChapter>(entity =>
        {
            entity.Property(nameof(BookChapter.Id)).HasColumnName("id");
            entity.Property(nameof(BookChapter.BookId)).HasColumnName("book_id");
            entity.Property(nameof(BookChapter.OrderNumber)).HasColumnName("order_number");
            entity.Property(nameof(BookChapter.Title)).HasColumnName("title");
            entity.Property(nameof(BookChapter.Content)).HasColumnName("content");
            entity.Property(nameof(BookChapter.CreatedAtUtc)).HasColumnName("created_at_utc");
            entity.Property(nameof(BookChapter.UpdatedAtUtc)).HasColumnName("updated_at_utc");
            entity.ToTable("book_chapters");
            entity.HasKey(chapter => chapter.Id);
            entity.Property(chapter => chapter.Title).HasMaxLength(256).IsRequired();
            entity.Property(chapter => chapter.Content).IsRequired();
            entity.HasOne(chapter => chapter.Book)
                .WithMany(book => book.Chapters)
                .HasForeignKey(chapter => chapter.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(chapter => new { chapter.BookId, chapter.OrderNumber }).IsUnique();
        });
    }

    private static void ConfigureGenres(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.Property(nameof(Genre.Id)).HasColumnName("id");
            entity.Property(nameof(Genre.Name)).HasColumnName("name");
            entity.ToTable("genres");
            entity.HasKey(genre => genre.Id);
            entity.Property(genre => genre.Name).HasMaxLength(128).IsRequired();
            entity.HasIndex(genre => genre.Name).IsUnique();
        });

        modelBuilder.Entity<BookGenre>(entity =>
        {
            entity.Property(nameof(BookGenre.BookId)).HasColumnName("book_id");
            entity.Property(nameof(BookGenre.GenreId)).HasColumnName("genre_id");
            entity.ToTable("book_genres");
            entity.HasKey(bookGenre => new { bookGenre.BookId, bookGenre.GenreId });
            entity.HasOne(bookGenre => bookGenre.Book)
                .WithMany(book => book.BookGenres)
                .HasForeignKey(bookGenre => bookGenre.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(bookGenre => bookGenre.Genre)
                .WithMany(genre => genre.BookGenres)
                .HasForeignKey(bookGenre => bookGenre.GenreId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureRatings(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookRating>(entity =>
        {
            entity.Property(nameof(BookRating.Id)).HasColumnName("id");
            entity.Property(nameof(BookRating.BookId)).HasColumnName("book_id");
            entity.Property(nameof(BookRating.UserId)).HasColumnName("user_id");
            entity.Property(nameof(BookRating.Stars)).HasColumnName("stars");
            entity.Property(nameof(BookRating.CreatedAtUtc)).HasColumnName("created_at_utc");
            entity.Property(nameof(BookRating.UpdatedAtUtc)).HasColumnName("updated_at_utc");
            entity.ToTable("book_ratings");
            entity.HasKey(rating => rating.Id);
            entity.Property(rating => rating.Stars).IsRequired();
            entity.ToTable(table => table.HasCheckConstraint("ck_book_ratings_stars", "stars >= 1 AND stars <= 5"));
            entity.HasIndex(rating => new { rating.UserId, rating.BookId }).IsUnique();
            entity.HasOne(rating => rating.Book)
                .WithMany(book => book.Ratings)
                .HasForeignKey(rating => rating.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(rating => rating.User)
                .WithMany(user => user.Ratings)
                .HasForeignKey(rating => rating.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureReviews(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookReview>(entity =>
        {
            entity.Property(nameof(BookReview.Id)).HasColumnName("id");
            entity.Property(nameof(BookReview.BookId)).HasColumnName("book_id");
            entity.Property(nameof(BookReview.UserId)).HasColumnName("user_id");
            entity.Property(nameof(BookReview.Text)).HasColumnName("text");
            entity.Property(nameof(BookReview.IsDeletedByAdministrator)).HasColumnName("is_deleted_by_administrator");
            entity.Property(nameof(BookReview.CreatedAtUtc)).HasColumnName("created_at_utc");
            entity.Property(nameof(BookReview.UpdatedAtUtc)).HasColumnName("updated_at_utc");
            entity.ToTable("book_reviews");
            entity.HasKey(review => review.Id);
            entity.Property(review => review.Text).HasMaxLength(4096).IsRequired();
            entity.HasIndex(review => new { review.UserId, review.BookId }).IsUnique();
            entity.HasOne(review => review.Book)
                .WithMany(book => book.Reviews)
                .HasForeignKey(review => review.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(review => review.User)
                .WithMany(user => user.Reviews)
                .HasForeignKey(review => review.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureReadingProgress(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReadingProgress>(entity =>
        {
            entity.Property(nameof(ReadingProgress.Id)).HasColumnName("id");
            entity.Property(nameof(ReadingProgress.BookId)).HasColumnName("book_id");
            entity.Property(nameof(ReadingProgress.UserId)).HasColumnName("user_id");
            entity.Property(nameof(ReadingProgress.CurrentChapterId)).HasColumnName("current_chapter_id");
            entity.Property(nameof(ReadingProgress.Percent)).HasColumnName("percent");
            entity.Property(nameof(ReadingProgress.ScrollOffset)).HasColumnName("scroll_offset");
            entity.Property(nameof(ReadingProgress.UpdatedAtUtc)).HasColumnName("updated_at_utc");
            entity.ToTable("reading_progresses");
            entity.HasKey(progress => progress.Id);
            entity.ToTable(table => table.HasCheckConstraint("ck_reading_progress_percent", "percent >= 0 AND percent <= 100"));
            entity.HasIndex(progress => new { progress.UserId, progress.BookId }).IsUnique();
            entity.HasOne(progress => progress.Book)
                .WithMany(book => book.ReadingProgresses)
                .HasForeignKey(progress => progress.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(progress => progress.User)
                .WithMany(user => user.ReadingProgresses)
                .HasForeignKey(progress => progress.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(progress => progress.CurrentChapter)
                .WithMany()
                .HasForeignKey(progress => progress.CurrentChapterId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    private static void ConfigureUserBookList(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserBookListItem>(entity =>
        {
            entity.Property(nameof(UserBookListItem.Id)).HasColumnName("id");
            entity.Property(nameof(UserBookListItem.BookId)).HasColumnName("book_id");
            entity.Property(nameof(UserBookListItem.UserId)).HasColumnName("user_id");
            entity.Property(nameof(UserBookListItem.ListType)).HasColumnName("list_type");
            entity.Property(nameof(UserBookListItem.AddedAtUtc)).HasColumnName("added_at_utc");
            entity.ToTable("user_book_list_items");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.ListType).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.HasIndex(item => new { item.UserId, item.BookId, item.ListType }).IsUnique();
            entity.HasOne(item => item.Book)
                .WithMany(book => book.UserBookListItems)
                .HasForeignKey(item => item.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(item => item.User)
                .WithMany(user => user.BookListItems)
                .HasForeignKey(item => item.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureRoleChangeRequests(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoleChangeRequest>(entity =>
        {
            entity.Property(nameof(RoleChangeRequest.Id)).HasColumnName("id");
            entity.Property(nameof(RoleChangeRequest.UserId)).HasColumnName("user_id");
            entity.Property(nameof(RoleChangeRequest.RequestedRole)).HasColumnName("requested_role");
            entity.Property(nameof(RoleChangeRequest.Status)).HasColumnName("status");
            entity.Property(nameof(RoleChangeRequest.Comment)).HasColumnName("comment");
            entity.Property(nameof(RoleChangeRequest.CreatedAtUtc)).HasColumnName("created_at_utc");
            entity.Property(nameof(RoleChangeRequest.ReviewedAtUtc)).HasColumnName("reviewed_at_utc");
            entity.Property(nameof(RoleChangeRequest.ReviewedByUserId)).HasColumnName("reviewed_by_user_id");
            entity.ToTable("role_change_requests");
            entity.HasKey(request => request.Id);
            entity.Property(request => request.RequestedRole).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(request => request.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(request => request.Comment).HasMaxLength(2048).IsRequired();
            entity.HasOne(request => request.User)
                .WithMany(user => user.RoleChangeRequests)
                .HasForeignKey(request => request.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(request => request.ReviewedByUser)
                .WithMany()
                .HasForeignKey(request => request.ReviewedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Login = "reader", Email = "reader@example.local", PasswordHash = "$2b$11$tskZQygSPqWJtZub.Sjq0.AaOspjkHrlhZlF90MFP7q.qW0XXRgTO", Role = UserRole.Reader, CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 2, Login = "writer", Email = "writer@example.local", PasswordHash = "$2b$11$E7kN28/Qnt0j9xOYdPP.IeygnJU.UplP/mngQOIiiLWXQJTXj6m0y", Role = UserRole.Writer, CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 3, Login = "admin", Email = "admin@example.local", PasswordHash = "$2b$11$OC4/5wmniEvY.RG1aw6i3.8ObBFXesgIJlqzehCP.5v6F6UwUXk4y", Role = UserRole.Administrator, CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) });

        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Фантастика" },
            new Genre { Id = 2, Name = "Приключения" },
            new Genre { Id = 3, Name = "Научная литература" },
            new Genre { Id = 4, Name = "Классика" });

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Город под облаками", Description = "Фантастический роман о библиотеке будущего и людях, которые сохраняют знания.", AuthorId = 2, AuthorDisplayName = "writer", Status = PublicationStatus.Published, CreatedAtUtc = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc) },
            new Book { Id = 2, Title = "Основы объектного проектирования", Description = "Учебное пособие по ООП, MVVM и проектированию настольных приложений.", AuthorDisplayName = "Редакция библиотеки", Status = PublicationStatus.Published, CreatedAtUtc = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc) },
            new Book { Id = 3, Title = "Черновик автора", Description = "Пример книги, которую видит администратор в расширенных фильтрах.", AuthorId = 2, AuthorDisplayName = "writer", Status = PublicationStatus.Draft, CreatedAtUtc = new DateTime(2026, 1, 4, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2026, 1, 4, 0, 0, 0, DateTimeKind.Utc) });

        modelBuilder.Entity<BookGenre>().HasData(
            new BookGenre { BookId = 1, GenreId = 1 },
            new BookGenre { BookId = 1, GenreId = 2 },
            new BookGenre { BookId = 2, GenreId = 3 },
            new BookGenre { BookId = 3, GenreId = 1 });

        modelBuilder.Entity<BookChapter>().HasData(
            new BookChapter { Id = 1, BookId = 1, OrderNumber = 1, Title = "Глава 1. Архив", Content = "Начало истории электронной библиотеки будущего.", CreatedAtUtc = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc) },
            new BookChapter { Id = 2, BookId = 1, OrderNumber = 2, Title = "Глава 2. Каталог", Content = "Герой открывает каталог и находит первую подсказку.", CreatedAtUtc = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc) },
            new BookChapter { Id = 3, BookId = 2, OrderNumber = 1, Title = "Глава 1. Архитектура", Content = "MVVM разделяет представление, состояние экрана и модель данных.", CreatedAtUtc = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc) });

        modelBuilder.Entity<BookRating>().HasData(
            new BookRating { Id = 1, BookId = 1, UserId = 1, Stars = 5, CreatedAtUtc = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc) },
            new BookRating { Id = 2, BookId = 2, UserId = 1, Stars = 4, CreatedAtUtc = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc) });

        modelBuilder.Entity<BookReview>().HasData(
            new BookReview { Id = 1, BookId = 1, UserId = 1, Text = "Интересный пример книги для каталога.", CreatedAtUtc = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc) });

        modelBuilder.Entity<ReadingProgress>().HasData(
            new ReadingProgress { Id = 1, BookId = 1, UserId = 1, CurrentChapterId = 1, Percent = 35, ScrollOffset = 120, UpdatedAtUtc = new DateTime(2026, 1, 6, 0, 0, 0, DateTimeKind.Utc) });
    }
}

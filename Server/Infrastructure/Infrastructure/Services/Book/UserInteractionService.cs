namespace Infrastructure.Services.Book
{
    using Microsoft.Extensions.Logging;
    using Microsoft.EntityFrameworkCore;

    using Application.Interfaces;

    using Domain;
    using Domain.Entities;
    using Domain.Interfaces;

    using Models.Book;

    using Shared;
    using Shared.Interfaces;

    using Mapster;

    public class UserInteractionService : IUserInteractionService
    {
        private readonly IRepository<UserBookInteraction> _interactionRepository;
        private readonly IRepository<Book> _bookRepository;
        private readonly IOpenLibraryService _openLibraryService;
        private readonly IDomainEventDispatcher _eventDispatcher;
        private readonly IRedisCacheService _cacheService;
        private readonly ILogger<UserInteractionService> _logger;

        public UserInteractionService(
            IRepository<UserBookInteraction> interactionRepository,
            IRepository<Book> bookRepository,
            IOpenLibraryService openLibraryService,
            IDomainEventDispatcher eventDispatcher,
            IRedisCacheService cacheService,
            ILogger<UserInteractionService> logger)
        {
            _interactionRepository = interactionRepository;
            _bookRepository = bookRepository;
            _openLibraryService = openLibraryService;
            _eventDispatcher = eventDispatcher;
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task<Result<UserBookInteractionDto>> ToggleWatchlistAsync(
            string userId,
            string openLibraryId,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return Result<UserBookInteractionDto>.Failure("User must be authenticated");
            }

            try
            {
                var book = await _bookRepository.FirstOrDefaultAsync<Book>(
                    b => b.OpenLibraryId == openLibraryId,
                    cancellationToken);

                if (book == null)
                {
                    book = await EnsureBookExistsAsync(openLibraryId, cancellationToken);
                    if (book == null)
                    {
                        return Result<UserBookInteractionDto>.Failure("Book not found");
                    }
                }

                var interaction = await _interactionRepository.AsTracking()
                    .FirstOrDefaultAsync(i => i.UserId == userId && i.BookId == book.Id,
                        cancellationToken);

                if (interaction == null)
                {
                    interaction = new UserBookInteraction(userId, book.Id);
                    await _interactionRepository.AddAsync(interaction, cancellationToken);
                }

                interaction.UpdateInteraction(isWatchlisted: !interaction.IsWatchlisted);

                if (!interaction.IsWatchlisted && !interaction.IsLiked && !interaction.Rating.HasValue)
                {
                    await _interactionRepository.DeleteAsync(interaction, cancellationToken);
                    await CleanupBookIfUnusedAsync(book.Id, cancellationToken);
                }

                await _interactionRepository.SaveChangesAsync(cancellationToken);

                await InvalidateBookCachesAsync(openLibraryId);

                interaction.AddDomainEvent(new UserInteractionUpdatedEvent(userId, openLibraryId));
                await _eventDispatcher.DispatchAndClearEvents(new[] { interaction });

                return Result<UserBookInteractionDto>.SuccessResult(interaction.Adapt<UserBookInteractionDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling watchlist for user {UserId} and book {OpenLibraryId}",
                    userId, openLibraryId);
                return Result<UserBookInteractionDto>.Failure("Error updating watchlist status");
            }
        }

        public async Task<Result<UserBookInteractionDto>> ToggleLikeAsync(
            string userId,
            string openLibraryId,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return Result<UserBookInteractionDto>.Failure("User must be authenticated");
            }

            try
            {
                var book = await _bookRepository.FirstOrDefaultAsync<Book>(
                    b => b.OpenLibraryId == openLibraryId,
                    cancellationToken);

                if (book == null)
                {
                    book = await EnsureBookExistsAsync(openLibraryId, cancellationToken);
                    if (book == null)
                    {
                        return Result<UserBookInteractionDto>.Failure("Book not found");
                    }
                }

                var interaction = await _interactionRepository.AsTracking()
                    .FirstOrDefaultAsync(i => i.UserId == userId && i.BookId == book.Id,
                        cancellationToken);

                if (interaction == null)
                {
                    interaction = new UserBookInteraction(userId, book.Id);
                    await _interactionRepository.AddAsync(interaction, cancellationToken);
                }

                interaction.UpdateInteraction(isLiked: !interaction.IsLiked);

                if (!interaction.IsWatchlisted && !interaction.IsLiked && !interaction.Rating.HasValue)
                {
                    await _interactionRepository.DeleteAsync(interaction, cancellationToken);
                    await CleanupBookIfUnusedAsync(book.Id, cancellationToken);
                }

                await _interactionRepository.SaveChangesAsync(cancellationToken);

                await InvalidateBookCachesAsync(openLibraryId);

                interaction.AddDomainEvent(new UserInteractionUpdatedEvent(userId, openLibraryId));
                await _eventDispatcher.DispatchAndClearEvents(new[] { interaction });

                return Result<UserBookInteractionDto>.SuccessResult(interaction.Adapt<UserBookInteractionDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling like for user {UserId} and book {OpenLibraryId}",
                    userId, openLibraryId);
                return Result<UserBookInteractionDto>.Failure("Error updating like status");
            }
        }

        public async Task<Result<UserBookInteractionDto>> RateBookAsync(
            string userId,
            string openLibraryId,
            int rating,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (rating < 1 || rating > 5)
                {
                    return Result<UserBookInteractionDto>.Failure("Rating must be between 1 and 5");
                }

                var book = await EnsureBookExistsAsync(openLibraryId, cancellationToken);
                if (book == null)
                {
                    return Result<UserBookInteractionDto>.Failure("Book not found");
                }

                var interaction = await _interactionRepository.FirstOrDefaultAsync<UserBookInteraction>(
                    i => i.UserId == userId && i.BookId == book.Id,
                    cancellationToken);

                if (interaction == null)
                {
                    interaction = new UserBookInteraction(userId, book.Id);
                    await _interactionRepository.AddAsync(interaction, cancellationToken);
                }

                interaction.UpdateInteraction(rating: rating);
                await _interactionRepository.SaveChangesAsync(cancellationToken);

                interaction.AddDomainEvent(new UserInteractionUpdatedEvent(userId, openLibraryId));
                await _eventDispatcher.DispatchAndClearEvents(new[] { interaction });

                return Result<UserBookInteractionDto>.SuccessResult(interaction.Adapt<UserBookInteractionDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rating book for user {UserId} and book {OpenLibraryId}",
                    userId, openLibraryId);
                return Result<UserBookInteractionDto>.Failure("Error rating book");
            }
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> GetUserWatchlistAsync(
            string userId,
            int page = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _interactionRepository.AsNoTracking()
                    .Where(i => i.UserId == userId && i.IsWatchlisted)
                    .Include(i => i.Book);

                var totalCount = await query.CountAsync(cancellationToken);
                var interactions = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken);

                var books = new List<OpenLibraryBookDto>();

                foreach (var interaction in interactions)
                {
                    var bookResult = await _openLibraryService.GetBookByIdAsync(
                        interaction.Book.OpenLibraryId,
                        cancellationToken);

                    if (bookResult.Success)
                    {
                        var searchResult = await _openLibraryService.SearchAsync(
                            $"key:/works/{interaction.Book.OpenLibraryId}",
                            null,
                            1,
                            cancellationToken);

                        var bookDto = bookResult.Data.Adapt<OpenLibraryBookDto>();

                        if (searchResult.Success && searchResult.Data.Data.Any())
                        {
                            var searchData = searchResult.Data.Data.First();
                            bookDto.NumberOfPages = searchData.NumberOfPages;
                            bookDto.RatingsCount = searchData.RatingsCount;
                            bookDto.RatingsAverage = searchData.RatingsAverage;
                            bookDto.Languages = searchData.Languages;
                            bookDto.Author = searchData.Author;
                            bookDto.CoverUrl = searchData.CoverUrl;
                            bookDto.PublishYear = searchData.PublishYear;
                            bookDto.Subjects = searchData.Subjects;
                            bookDto.TimePeriod = searchData.TimePeriod;
                            bookDto.AmazonIds = searchData.AmazonIds;
                            bookDto.IsEbookAvailable = searchData.IsEbookAvailable;
                        }

                        bookDto.UserInteraction = interaction.Adapt<UserBookInteractionDto>();
                        books.Add(bookDto);
                    }
                }

                return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(
                    PaginatedResult<OpenLibraryBookDto>.Create(
                        books,
                        totalCount,
                        page,
                        pageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting watchlist for user {UserId}", userId);
                return Result<PaginatedResult<OpenLibraryBookDto>>.Failure("Error retrieving watchlist");
            }
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> GetUserLikedBooksAsync(
            string userId,
            int page = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _interactionRepository.AsNoTracking()
                    .Where(i => i.UserId == userId && i.IsLiked)
                    .Include(i => i.Book);

                var totalCount = await query.CountAsync(cancellationToken);
                var interactions = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken);

                var books = new List<OpenLibraryBookDto>();

                foreach (var interaction in interactions)
                {
                    var bookResult = await _openLibraryService.GetBookByIdAsync(
                        interaction.Book.OpenLibraryId,
                        cancellationToken);

                    if (bookResult.Success)
                    {
                        var searchResult = await _openLibraryService.SearchAsync(
                            $"key:/works/{interaction.Book.OpenLibraryId}",
                            null,
                            1,
                            cancellationToken);

                        var bookDto = bookResult.Data.Adapt<OpenLibraryBookDto>();

                        if (searchResult.Success && searchResult.Data.Data.Any())
                        {
                            var searchData = searchResult.Data.Data.First();
                            bookDto.NumberOfPages = searchData.NumberOfPages;
                            bookDto.RatingsCount = searchData.RatingsCount;
                            bookDto.RatingsAverage = searchData.RatingsAverage;
                            bookDto.Languages = searchData.Languages;
                            bookDto.Author = searchData.Author;
                            bookDto.CoverUrl = searchData.CoverUrl;
                            bookDto.PublishYear = searchData.PublishYear;
                            bookDto.Subjects = searchData.Subjects;
                            bookDto.TimePeriod = searchData.TimePeriod;
                            bookDto.AmazonIds = searchData.AmazonIds;
                            bookDto.IsEbookAvailable = searchData.IsEbookAvailable;
                        }

                        bookDto.UserInteraction = interaction.Adapt<UserBookInteractionDto>();
                        books.Add(bookDto);
                    }
                }

                return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(
                    PaginatedResult<OpenLibraryBookDto>.Create(
                        books,
                        totalCount,
                        page,
                        pageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting liked books for user {UserId}", userId);
                return Result<PaginatedResult<OpenLibraryBookDto>>.Failure("Error retrieving liked books");
            }
        }

        public async Task<Result<OpenLibraryBookDto>> EnrichWithUserInteraction(
            OpenLibraryBookDto book,
            string userId,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return Result<OpenLibraryBookDto>.SuccessResult(book);
            }

            try
            {
                var dbBook = await _bookRepository.FirstOrDefaultAsync<Book>(
                    b => b.OpenLibraryId == book.Id,
                    cancellationToken);

                if (dbBook != null)
                {
                    var interaction = await _interactionRepository.FirstOrDefaultAsync<UserBookInteraction>(
                        i => i.UserId == userId && i.BookId == dbBook.Id,
                        cancellationToken);

                    if (interaction != null)
                    {
                        book.UserInteraction = interaction.Adapt<UserBookInteractionDto>();
                    }
                }

                return Result<OpenLibraryBookDto>.SuccessResult(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enriching book {BookId} with user {UserId} interaction",
                    book.Id, userId);
                return Result<OpenLibraryBookDto>.Failure("Error enriching book with user interaction");
            }
        }

        public async Task<Result<List<OpenLibraryBookDto>>> EnrichWithUserInteractions(
            List<OpenLibraryBookDto> books,
            string userId,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return Result<List<OpenLibraryBookDto>>.SuccessResult(books);
            }

            try
            {
                var openLibraryIds = books.Select(b => b.Id).ToList();
                var dbBooks = await _bookRepository.AsNoTracking()
                    .Where(b => openLibraryIds.Contains(b.OpenLibraryId))
                    .ToListAsync(cancellationToken);

                if (dbBooks.Any())
                {
                    var dbBookIds = dbBooks.Select(b => b.Id).ToList();
                    var interactions = await _interactionRepository.AsNoTracking()
                        .Where(i => i.UserId == userId && dbBookIds.Contains(i.BookId))
                        .ToListAsync(cancellationToken);

                    var interactionDict = interactions
                        .Join(dbBooks,
                            i => i.BookId,
                            b => b.Id,
                            (interaction, book) => new { book.OpenLibraryId, Interaction = interaction })
                        .ToDictionary(
                            x => x.OpenLibraryId,
                            x => x.Interaction.Adapt<UserBookInteractionDto>());

                    foreach (var book in books)
                    {
                        if (interactionDict.TryGetValue(book.Id, out var interaction))
                        {
                            book.UserInteraction = interaction;
                        }
                    }
                }

                return Result<List<OpenLibraryBookDto>>.SuccessResult(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enriching books with user {UserId} interactions", userId);
                return Result<List<OpenLibraryBookDto>>.Failure("Error enriching books with user interactions");
            }
        }

        private async Task InvalidateBookCachesAsync(string openLibraryId)
        {
            try
            {
                await _cacheService.RemoveAsync("books", $"details:{openLibraryId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error invalidating cache for book {OpenLibraryId}", openLibraryId);
            }
        }

        private async Task<Book?> EnsureBookExistsAsync(string openLibraryId, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.FirstOrDefaultAsync<Book>(
                b => b.OpenLibraryId == openLibraryId,
                cancellationToken);

            if (book == null)
            {
                var bookDetails = await _openLibraryService.GetBookByIdAsync(openLibraryId, cancellationToken);
                if (!bookDetails.Success) return null;

                var searchResult = await _openLibraryService.SearchAsync(
                    $"key:/works/{openLibraryId}",
                    null,
                    1,
                    cancellationToken);

                if (!searchResult.Success || !searchResult.Data.Data.Any())
                {
                    book = new Book(openLibraryId, bookDetails.Data.Title);
                    book.UpdateFromOpenLibrary(
                        bookDetails.Data.Title,
                        bookDetails.Data.Authors?.FirstOrDefault()?.Key,
                        bookDetails.Data.CoverUrls?.FirstOrDefault(),
                        bookDetails.Data.FirstSentence,
                        null,
                        null,
                        null,
                        bookDetails.Data.FirstPublishDate,
                        bookDetails.Data.Subjects?.FirstOrDefault()
                    );
                }
                else
                {
                    var searchData = searchResult.Data.Data.First();
                    book = new Book(openLibraryId, searchData.Title);
                    book.UpdateFromOpenLibrary(
                        searchData.Title,
                        searchData.Author,
                        searchData.CoverUrl,
                        searchData.FirstSentence,
                        searchData.NumberOfPages,
                        searchData.RatingsAverage,
                        searchData.RatingsCount,
                        searchData.PublishYear,
                        searchData.Subjects?.FirstOrDefault()
                    );
                }

                await _bookRepository.AddAsync(book, cancellationToken);
                await _bookRepository.SaveChangesAsync(cancellationToken);
            }

            return book;
        }

        private async Task CleanupBookIfUnusedAsync(string bookId, CancellationToken cancellationToken)
        {
            var hasInteractions = await _interactionRepository.AsNoTracking()
                .AnyAsync(i => i.BookId == bookId, cancellationToken);

            if (!hasInteractions)
            {
                var book = await _bookRepository.AsTracking()
                    .FirstOrDefaultAsync(b => b.Id == bookId, cancellationToken);

                if (book != null)
                {
                    await _bookRepository.DeleteAsync(book, cancellationToken);
                    await _bookRepository.SaveChangesAsync(cancellationToken);
                }
            }
        }
    }
}
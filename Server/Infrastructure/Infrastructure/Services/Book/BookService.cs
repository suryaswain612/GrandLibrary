namespace Infrastructure.Services.Book
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using Domain.Entities;

    using Shared;
    using Shared.Interfaces;

    using Models.Book;

    using Mapster;

    public class BookService : IBookService
    {
        private readonly IRepository<Book> _bookRepository;
        private readonly IRepository<UserBookInteraction> _interactionRepository;
        private readonly IOpenLibraryService _openLibraryService;
        private readonly IRedisCacheService _cacheService;
        private readonly ILogger<BookService> _logger;

        public BookService(
            IRepository<Book> bookRepository,
            IRepository<UserBookInteraction> interactionRepository,
            IOpenLibraryService openLibraryService,
            IRedisCacheService cacheService,
            ILogger<BookService> logger)
        {
            _bookRepository = bookRepository;
            _interactionRepository = interactionRepository;
            _openLibraryService = openLibraryService;
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> SearchBooksAsync(
            string query = null,
            string sort = null,
            int page = 1,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = $"search:{query}:{sort}:{page}";
                var cachedResult = await _cacheService.GetAsync<PaginatedResult<OpenLibraryBookDto>>("books", cacheKey);

                if (cachedResult != null)
                {
                    return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(cachedResult);
                }

                var openLibraryResult = await _openLibraryService.SearchAsync(
                    query, sort, page, cancellationToken);

                if (!openLibraryResult.Success)
                {
                    return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(openLibraryResult.Errors);
                }

                foreach (var olBook in openLibraryResult.Data.Data)
                {
                    var book = await EnsureBookExistsInDatabase(olBook, cancellationToken);
                }

                await _cacheService.SetAsync("books", cacheKey, openLibraryResult.Data, TimeSpan.FromHours(1));

                return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(openLibraryResult.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching books with query: {Query}", query);
                return Result<PaginatedResult<OpenLibraryBookDto>>.Failure("Error searching books");
            }
        }

        private async Task<Book> EnsureBookExistsInDatabase(OpenLibraryBookDto bookDto, CancellationToken cancellationToken)
        {
            var existingBook = await _bookRepository.FirstOrDefaultAsync<Book>(
                b => b.OpenLibraryId == bookDto.Id,
                cancellationToken);

            if (existingBook == null)
            {
                var book = new Book(bookDto.Id, bookDto.Title);

                book.UpdateFromOpenLibrary(
                    bookDto.Title,
                    bookDto.Author,
                    bookDto.CoverUrl
                );

                await _bookRepository.AddAsync(book, cancellationToken);
                await _bookRepository.SaveChangesAsync(cancellationToken);

                return book;
            }

            return existingBook;
        }

        public async Task<Result<BookDetailsDto>> GetBookDetailsAsync(
            string bookId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = $"bookDetails:{bookId}";
                var cachedDetails = await _cacheService.GetAsync<BookDetailsDto>("books", cacheKey);

                if (cachedDetails != null)
                {
                    return Result<BookDetailsDto>.SuccessResult(cachedDetails);
                }

                var openLibraryResult = await _openLibraryService.GetBookByIdAsync(bookId, cancellationToken);

                if (!openLibraryResult.Success)
                {
                    return Result<BookDetailsDto>.Failure(openLibraryResult.Errors);
                }

                await _cacheService.SetAsync("books", cacheKey, openLibraryResult.Data, TimeSpan.FromDays(1));

                return Result<BookDetailsDto>.SuccessResult(openLibraryResult.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book details for ID: {BookId}", bookId);
                return Result<BookDetailsDto>.Failure("Error getting book details");
            }
        }

        public async Task<Result<UserBookInteractionDto>> ToggleLikeAsync(
            string userId,
            string bookId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var interaction = await _interactionRepository.FirstOrDefaultAsync<UserBookInteraction>(
                    i => i.UserId == userId && i.BookId == bookId,
                    cancellationToken);

                if (interaction == null)
                {
                    interaction = new UserBookInteraction(userId, bookId);
                    await _interactionRepository.AddAsync(interaction, cancellationToken);
                }

                interaction.UpdateInteraction(isLiked: !interaction.IsLiked);
                await _interactionRepository.SaveChangesAsync(cancellationToken);

                return Result<UserBookInteractionDto>.SuccessResult(interaction.Adapt<UserBookInteractionDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling like for user {UserId} and book {BookId}", userId, bookId);
                return Result<UserBookInteractionDto>.Failure("Error updating like status");
            }
        }

        public async Task<Result<UserBookInteractionDto>> ToggleWatchlistAsync(
            string userId,
            string bookId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var interaction = await _interactionRepository.FirstOrDefaultAsync<UserBookInteraction>(
                    i => i.UserId == userId && i.BookId == bookId,
                    cancellationToken);

                if (interaction == null)
                {
                    interaction = new UserBookInteraction(userId, bookId);
                    await _interactionRepository.AddAsync(interaction, cancellationToken);
                }

                interaction.UpdateInteraction(isWatchlisted: !interaction.IsWatchlisted);
                await _interactionRepository.SaveChangesAsync(cancellationToken);

                return Result<UserBookInteractionDto>.SuccessResult(interaction.Adapt<UserBookInteractionDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling watchlist for user {UserId} and book {BookId}", userId, bookId);
                return Result<UserBookInteractionDto>.Failure("Error updating watchlist status");
            }
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> GetBooksByGenreAsync(
            string genre,
            int page = 1,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = $"genre:{genre}:{page}";
                var cachedResult = await _cacheService.GetAsync<PaginatedResult<OpenLibraryBookDto>>("books", cacheKey);

                if (cachedResult != null)
                {
                    return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(cachedResult);
                }

                var openLibraryResult = await _openLibraryService.SearchBooksByGenreAsync(
                    genre, null, page, cancellationToken);

                if (!openLibraryResult.Success)
                {
                    return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(openLibraryResult.Errors);
                }

                foreach (var olBook in openLibraryResult.Data.Data)
                {
                    var book = await EnsureBookExistsInDatabase(olBook, cancellationToken);
                }

                await _cacheService.SetAsync("books", cacheKey, openLibraryResult.Data, TimeSpan.FromHours(1));

                return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(openLibraryResult.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting books by genre: {Genre}", genre);
                return Result<PaginatedResult<OpenLibraryBookDto>>.Failure("Error getting books by genre");
            }
        }

        public async Task<Result<List<SubjectInfo>>> GetGenresAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = "all_genres";
                var cachedGenres = await _cacheService.GetAsync<List<SubjectInfo>>("genres", cacheKey);

                if (cachedGenres != null)
                {
                    return Result<List<SubjectInfo>>.SuccessResult(cachedGenres);
                }

                var subjectsResult = await _openLibraryService.GetAllSubjectsAsync(cancellationToken);

                await _cacheService.SetAsync("genres", cacheKey, subjectsResult.Data, TimeSpan.FromDays(1));

                return Result<List<SubjectInfo>>.SuccessResult(subjectsResult.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting genres");
                return Result<List<SubjectInfo>>.Failure("Error getting genres");
            }
        }

        public async Task<Result<UserBookInteractionDto>> RateBookAsync(
            string userId,
            string bookId,
            int rating,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (rating < 1 || rating > 5)
                {
                    return Result<UserBookInteractionDto>.Failure("Rating must be between 1 and 5");
                }

                var interaction = await _interactionRepository.FirstOrDefaultAsync<UserBookInteraction>(
                    i => i.UserId == userId && i.BookId == bookId,
                    cancellationToken);

                if (interaction == null)
                {
                    interaction = new UserBookInteraction(userId, bookId);
                    await _interactionRepository.AddAsync(interaction, cancellationToken);
                }

                interaction.UpdateInteraction(rating: rating);
                await _interactionRepository.SaveChangesAsync(cancellationToken);

                return Result<UserBookInteractionDto>.SuccessResult(interaction.Adapt<UserBookInteractionDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rating book for user {UserId} and book {BookId}", userId, bookId);
                return Result<UserBookInteractionDto>.Failure("Error rating book");
            }
        }

        public async Task<Result<AuthorDetailsResponse>> GetAuthorDetailsAsync(
            string authorKey,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(authorKey))
                    return Result<AuthorDetailsResponse>.Failure("Author key is required");

                var cacheKey = $"authorDetails:{authorKey}";
                var cachedAuthor = await _cacheService.GetAsync<AuthorDetailsResponse>("authors", cacheKey);

                if (cachedAuthor != null)
                {
                    return Result<AuthorDetailsResponse>.SuccessResult(cachedAuthor);
                }

                var openLibraryResult = await _openLibraryService.GetAuthorDetailsAsync(authorKey, cancellationToken);

                if (!openLibraryResult.Success)
                {
                    return Result<AuthorDetailsResponse>.Failure(openLibraryResult.Errors);
                }

                await _cacheService.SetAsync("authors", cacheKey, openLibraryResult.Data, TimeSpan.FromDays(7));

                return Result<AuthorDetailsResponse>.SuccessResult(openLibraryResult.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching author details for key: {AuthorKey}", authorKey);
                return Result<AuthorDetailsResponse>.Failure("Error fetching author details");
            }
        }
    }
}
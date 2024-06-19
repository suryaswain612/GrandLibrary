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
        private readonly IRepository<Genre> _genreRepository;
        private readonly IRepository<UserBookInteraction> _interactionRepository;
        private readonly IOpenLibraryService _openLibraryService;
        private readonly IRedisCacheService _cacheService;
        private readonly ILogger<BookService> _logger;

        public BookService(
            IRepository<Book> bookRepository,
            IRepository<Genre> genreRepository,
            IRepository<UserBookInteraction> interactionRepository,
            IOpenLibraryService openLibraryService,
            IRedisCacheService cacheService,
            ILogger<BookService> logger)
        {
            _bookRepository = bookRepository;
            _genreRepository = genreRepository;
            _interactionRepository = interactionRepository;
            _openLibraryService = openLibraryService;
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task<Result<PaginatedResult<BookDto>>> SearchBooksAsync(
            string query,
            int page = 1,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = $"search:{query}:{page}";
                var cachedResult = await _cacheService.GetHashAsync<PaginatedResult<BookDto>>("books", cacheKey);

                if (cachedResult != null)
                {
                    return Result<PaginatedResult<BookDto>>.SuccessResult(cachedResult);
                }

                var openLibraryResult = await _openLibraryService.SearchAsync(
                    query, page, cancellationToken);

                if (!openLibraryResult.Success)
                {
                    return Result<PaginatedResult<BookDto>>.Failure(openLibraryResult.Errors);
                }

                var bookDtos = new List<BookDto>();

                foreach (var olBook in openLibraryResult.Data.Data)
                {
                    var book = await EnsureBookExistsInDatabase(olBook, cancellationToken);

                    if (book != null)
                    {
                        bookDtos.Add(book.Adapt<BookDto>());
                    }
                }

                var paginatedResult = PaginatedResult<BookDto>.Create(
                    bookDtos,
                    openLibraryResult.Data.TotalCount,
                    page,
                    openLibraryResult.Data.PageSize);

                await _cacheService.SetHashAsync("books", cacheKey, paginatedResult, TimeSpan.FromHours(1));

                return Result<PaginatedResult<BookDto>>.SuccessResult(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching books with query: {Query}", query);
                return Result<PaginatedResult<BookDto>>.Failure("Error searching books");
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
                    bookDto.Author,
                    bookDto.AuthorKeys?.FirstOrDefault(),
                    bookDto.CoverUrl,
                    bookDto.PublishYear,
                    bookDto.ISBN?.FirstOrDefault(),
                    bookDto.Languages?.FirstOrDefault(),
                    bookDto.NumberOfPages,
                    bookDto.Rating,
                    bookDto.RatingsCount,
                    bookDto.FirstSentence,
                    bookDto.IsEbookAvailable,
                    bookDto.DeweyDecimal?.FirstOrDefault(),
                    bookDto.AmazonIds?.FirstOrDefault()
                );

                if (bookDto.Subjects?.Any() == true)
                {
                    foreach (var subjectName in bookDto.Subjects)
                    {
                        var genre = await _genreRepository.FirstOrDefaultAsync<Genre>(
                            g => g.Name == subjectName,
                            cancellationToken);

                        if (genre != null)
                        {
                            book.AddGenre(genre);
                        }
                    }
                }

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
                var cachedDetails = await _cacheService.GetHashAsync<BookDetailsDto>("books", cacheKey);

                if (cachedDetails != null)
                {
                    return Result<BookDetailsDto>.SuccessResult(cachedDetails);
                }

                var openLibraryResult = await _openLibraryService.GetBookByIdAsync(bookId, cancellationToken);

                if (!openLibraryResult.Success)
                {
                    return Result<BookDetailsDto>.Failure(openLibraryResult.Errors);
                }

                await _cacheService.SetHashAsync("books", cacheKey, openLibraryResult.Data, TimeSpan.FromDays(1));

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

        public async Task<Result<PaginatedResult<BookDto>>> GetBooksByGenreAsync(
            string genre,
            int page = 1,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = $"genre:{genre}:{page}";
                var cachedResult = await _cacheService.GetHashAsync<PaginatedResult<BookDto>>("books", cacheKey);

                if (cachedResult != null)
                {
                    return Result<PaginatedResult<BookDto>>.SuccessResult(cachedResult);
                }

                var openLibraryResult = await _openLibraryService.GetBooksBySubjectAsync(
                    genre, page: page, cancellationToken: cancellationToken);

                if (!openLibraryResult.Success)
                {
                    return Result<PaginatedResult<BookDto>>.Failure(openLibraryResult.Errors);
                }

                var bookDtos = new List<BookDto>();
                foreach (var olBook in openLibraryResult.Data.Data)
                {
                    var book = await EnsureBookExistsInDatabase(olBook, cancellationToken);
                    if (book != null)
                    {
                        bookDtos.Add(book.Adapt<BookDto>());
                    }
                }

                var paginatedResult = PaginatedResult<BookDto>.Create(
                    bookDtos,
                    openLibraryResult.Data.TotalCount,
                    page,
                    openLibraryResult.Data.PageSize);

                await _cacheService.SetHashAsync("books", cacheKey, paginatedResult, TimeSpan.FromHours(1));

                return Result<PaginatedResult<BookDto>>.SuccessResult(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting books by genre: {Genre}", genre);
                return Result<PaginatedResult<BookDto>>.Failure("Error getting books by genre");
            }
        }

        public async Task<Result<List<GenreDto>>> GetGenresAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = "all_genres";
                var cachedGenres = await _cacheService.GetHashAsync<List<GenreDto>>("genres", cacheKey);

                if (cachedGenres != null)
                {
                    return Result<List<GenreDto>>.SuccessResult(cachedGenres);
                }

                var genres = await _genreRepository.GetAllAsync<GenreDto>(cancellationToken);

                if (!genres.Any())
                {
                    var subjectsResult = await _openLibraryService.GetAllSubjectsAsync(cancellationToken);
                    if (subjectsResult.Success)
                    {
                        genres = subjectsResult.Data
                            .Where(s => s.Count > 1000) // Filter significant genres
                            .Select(s => new GenreDto { Name = s.Name })
                            .ToList();
                    }
                }

                await _cacheService.SetHashAsync("genres", cacheKey, genres, TimeSpan.FromDays(1));

                return Result<List<GenreDto>>.SuccessResult(genres.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting genres");
                return Result<List<GenreDto>>.Failure("Error getting genres");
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
    }
}
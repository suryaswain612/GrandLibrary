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
        private readonly IOpenLibraryService _openLibraryService;
        private readonly IUserInteractionService _userInteractionService;
        private readonly IRedisCacheService _cacheService;
        private readonly ILogger<BookService> _logger;

        public BookService(
            IRepository<Book> bookRepository,
            IOpenLibraryService openLibraryService,
            IUserInteractionService userInteractionService,
            IRedisCacheService cacheService,
            ILogger<BookService> logger)
        {
            _bookRepository = bookRepository;
            _openLibraryService = openLibraryService;
            _userInteractionService = userInteractionService;
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> SearchBooksAsync(
            string query = null,
            string sort = null,
            int page = 1,
            string? userId = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = $"search:{query}:{sort}:{page}";
                var cachedResult = await _cacheService.GetAsync<PaginatedResult<OpenLibraryBookDto>>("books", cacheKey);

                if (cachedResult != null)
                {
                    if (!string.IsNullOrEmpty(userId))
                    {
                        var enrichedBooks = await _userInteractionService.EnrichWithUserInteractions(
                            cachedResult.Data,
                            userId,
                            cancellationToken);

                        if (enrichedBooks.Success)
                        {
                            cachedResult.Data = enrichedBooks.Data;
                        }
                    }
                    return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(cachedResult);
                }

                var openLibraryResult = await _openLibraryService.SearchAsync(
                    query, sort, page, cancellationToken);

                if (!openLibraryResult.Success)
                {
                    return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(openLibraryResult.Errors);
                }

                if (!string.IsNullOrEmpty(userId))
                {
                    var enrichedBooks = await _userInteractionService.EnrichWithUserInteractions(
                        openLibraryResult.Data.Data,
                        userId,
                        cancellationToken);

                    if (enrichedBooks.Success)
                    {
                        openLibraryResult.Data.Data = enrichedBooks.Data;
                    }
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
            string? userId = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = $"bookDetails:{bookId}";
                var cachedDetails = await _cacheService.GetAsync<BookDetailsDto>("books", cacheKey);

                if (cachedDetails != null)
                {
                    if (!string.IsNullOrEmpty(userId))
                    {
                        var enrichedBook = await _userInteractionService.EnrichWithUserInteraction(
                            cachedDetails.Adapt<OpenLibraryBookDto>(),
                            userId,
                            cancellationToken);

                        if (enrichedBook.Success)
                        {
                            cachedDetails.UserInteraction = enrichedBook.Data.UserInteraction;
                        }
                    }
                    return Result<BookDetailsDto>.SuccessResult(cachedDetails);
                }

                var bookDetails = await _openLibraryService.GetBookByIdAsync(bookId, cancellationToken);
                if (!bookDetails.Success)
                {
                    return Result<BookDetailsDto>.Failure(bookDetails.Errors);
                }

                var searchResult = await _openLibraryService.SearchAsync(
                    $"key:/works/{bookId}",
                    null,
                    1,
                    cancellationToken);

                var detailedBook = bookDetails.Data;

                if (searchResult.Success && searchResult.Data.Data.Any())
                {
                    var searchData = searchResult.Data.Data.First();
                    detailedBook.NumberOfPages = searchData.NumberOfPages;
                    detailedBook.RatingsCount = searchData.RatingsCount;
                    detailedBook.RatingsAverage = searchData.RatingsAverage;
                    detailedBook.Languages = searchData.Languages;
                    detailedBook.IsEbookAvailable = searchData.IsEbookAvailable;
                }

                if (!string.IsNullOrEmpty(userId))
                {
                    var enrichedBook = await _userInteractionService.EnrichWithUserInteraction(
                        detailedBook.Adapt<OpenLibraryBookDto>(),
                        userId,
                        cancellationToken);

                    if (enrichedBook.Success)
                    {
                        detailedBook.UserInteraction = enrichedBook.Data.UserInteraction;
                    }
                }

                await _cacheService.SetAsync("books", cacheKey, detailedBook, TimeSpan.FromDays(1));

                return Result<BookDetailsDto>.SuccessResult(detailedBook);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book details for ID: {BookId}", bookId);
                return Result<BookDetailsDto>.Failure("Error getting book details");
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
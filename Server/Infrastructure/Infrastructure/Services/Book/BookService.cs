namespace Infrastructure.Services.Book
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Collections.Generic;

    using Microsoft.Extensions.Logging;

    using Mapster;

    using Application.Interfaces;

    using Shared;

    using Models.Book;

    using Infrastructure.Services.Image;

    public class BookService : IBookService
    {
        private readonly IOpenLibraryService _openLibraryService;
        private readonly IUserInteractionService _userInteractionService;
        private readonly IRedisCacheService _cacheService;
        private readonly IImageCacheService _imageCacheService;
        private readonly ILogger<BookService> _logger;

        public BookService(
            IOpenLibraryService openLibraryService,
            IUserInteractionService userInteractionService,
            IRedisCacheService cacheService,
            IImageCacheService imageCacheService,
            ILogger<BookService> logger)
        {
            _openLibraryService = openLibraryService;
            _userInteractionService = userInteractionService;
            _cacheService = cacheService;
            _imageCacheService = imageCacheService;
            _logger = logger;
        }

        private string GetLocalCoverUrl(int? coverId)
        {
            return coverId.HasValue ? _imageCacheService.GetLocalImageUrl(coverId.Value) : null;
        }

        private void TransformUrlsInBook(OpenLibraryBookDto book)
        {
            if (book?.CoverUrl != null)
            {
                var match = System.Text.RegularExpressions.Regex.Match(book.CoverUrl, @"/b/id/(\d+)");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int coverId))
                {
                    book.CoverUrl = GetLocalCoverUrl(coverId);
                }
            }
        }

        private void TransformUrlsInBookDetails(BookDetailsDto bookDetails)
        {
            if (bookDetails?.CoverUrls != null)
            {
                bookDetails.CoverUrls = bookDetails.CoverUrls
                    .Select(url =>
                    {
                        var match = System.Text.RegularExpressions.Regex.Match(url, @"/b/id/(\d+)");
                        if (match.Success && int.TryParse(match.Groups[1].Value, out int coverId))
                        {
                            return GetLocalCoverUrl(coverId);
                        }
                        return url;
                    })
                    .Where(url => url != null)
                    .ToList();
            }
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

                PaginatedResult<OpenLibraryBookDto> result;
                if (cachedResult != null)
                {
                    result = cachedResult;
                    foreach (var book in result.Data)
                    {
                        TransformUrlsInBook(book);
                    }
                }
                else
                {
                    var searchResult = await _openLibraryService.SearchAsync(query, sort, page, cancellationToken);
                    if (!searchResult.Success)
                    {
                        return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(searchResult.Errors);
                    }
                    result = searchResult.Data;

                    foreach (var book in result.Data)
                    {
                        TransformUrlsInBook(book);
                    }

                    await _cacheService.SetAsync("books", cacheKey, result, TimeSpan.FromHours(1));
                }

                if (!string.IsNullOrEmpty(userId))
                {
                    var enrichedBooks = await _userInteractionService.EnrichWithUserInteractions(
                        result.Data.ToList(),
                        userId,
                        cancellationToken);

                    if (enrichedBooks.Success)
                    {
                        result.Data = enrichedBooks.Data;
                    }
                    else
                    {
                        _logger.LogWarning("Failed to enrich books with user interactions for user {UserId}: {Error}",
                            userId, enrichedBooks.Errors);
                    }
                }

                return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching books with query {Query}", query);
                return Result<PaginatedResult<OpenLibraryBookDto>>.Failure("Error searching books");
            }
        }

        public async Task<Result<BookDetailsDto>> GetBookDetailsAsync(
            string bookId,
            string? userId = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = $"details:{bookId}";
                var cachedResult = await _cacheService.GetAsync<BookDetailsDto>("books", cacheKey);

                BookDetailsDto result;
                if (cachedResult != null)
                {
                    result = cachedResult;
                    TransformUrlsInBookDetails(result);
                }
                else
                {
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

                    result = bookDetails.Data;

                    if (searchResult.Success && searchResult.Data.Data.Any())
                    {
                        var searchData = searchResult.Data.Data.First();
                        result.NumberOfPages = searchData.NumberOfPages;
                        result.RatingsCount = searchData.RatingsCount;
                        result.RatingsAverage = searchData.RatingsAverage;
                        result.Languages = searchData.Languages;
                        result.IsEbookAvailable = searchData.IsEbookAvailable;
                    }

                    TransformUrlsInBookDetails(result);

                    await _cacheService.SetAsync("books", cacheKey, result, TimeSpan.FromHours(1));
                }

                if (!string.IsNullOrEmpty(userId))
                {
                    var enrichedBook = await _userInteractionService.EnrichWithUserInteraction(
                        result.Adapt<OpenLibraryBookDto>(),
                        userId,
                        cancellationToken);

                    if (enrichedBook.Success)
                    {
                        result.UserInteraction = enrichedBook.Data.UserInteraction;
                    }
                    else
                    {
                        _logger.LogWarning("Failed to enrich book with user interactions for user {UserId}: {Error}",
                            userId, enrichedBook.Errors);
                    }
                }

                return Result<BookDetailsDto>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book details for {BookId}", bookId);
                return Result<BookDetailsDto>.Failure("Error getting book details");
            }
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> GetBooksByGenreAsync(
            string genre,
            int page = 1,
            string? userId = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheKey = $"genre:{genre}:{page}";
                var cachedResult = await _cacheService.GetAsync<PaginatedResult<OpenLibraryBookDto>>("books", cacheKey);

                PaginatedResult<OpenLibraryBookDto> result;
                if (cachedResult != null)
                {
                    result = cachedResult;
                    foreach (var book in result.Data)
                    {
                        TransformUrlsInBook(book);
                    }
                }
                else
                {
                    var openLibraryResult = await _openLibraryService.SearchBooksByGenreAsync(
                        genre, null, page, cancellationToken);

                    if (!openLibraryResult.Success)
                    {
                        return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(openLibraryResult.Errors);
                    }
                    result = openLibraryResult.Data;

                    foreach (var book in result.Data)
                    {
                        TransformUrlsInBook(book);
                    }

                    await _cacheService.SetAsync("books", cacheKey, result, TimeSpan.FromHours(1));
                }

                if (!string.IsNullOrEmpty(userId))
                {
                    var enrichedBooks = await _userInteractionService.EnrichWithUserInteractions(
                        result.Data.ToList(),
                        userId,
                        cancellationToken);

                    if (enrichedBooks.Success)
                    {
                        result.Data = enrichedBooks.Data;
                    }
                    else
                    {
                        _logger.LogWarning("Failed to enrich books with user interactions for user {UserId}: {Error}",
                            userId, enrichedBooks.Errors);
                    }
                }

                return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting books for genre {Genre}", genre);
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

                if (!subjectsResult.Success)
                {
                    return Result<List<SubjectInfo>>.Failure(subjectsResult.Errors);
                }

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

                var openLibraryResult = await _openLibraryService.GetAuthorDetailsAsync(
                    authorKey,
                    cancellationToken);

                if (!openLibraryResult.Success)
                {
                    return Result<AuthorDetailsResponse>.Failure(openLibraryResult.Errors);
                }

                await _cacheService.SetAsync(
                    "authors",
                    cacheKey,
                    openLibraryResult.Data,
                    TimeSpan.FromDays(7));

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
namespace Infrastructure.Services.Book
{
    using System.Text.Json;
    using System.Net.Http.Headers;

    using Microsoft.Extensions.Logging;

    using Shared;

    using Mapster;

    using Application.Interfaces;

    using Models.Book;

    public class OpenLibraryService : IOpenLibraryService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<OpenLibraryService> _logger;
        private readonly JsonSerializerOptions _jsonSettings;
        private readonly SemaphoreSlim _rateLimiter;

        public OpenLibraryService(
            HttpClient httpClient,
            ILogger<OpenLibraryService> logger,
            JsonSerializerOptions jsonSettings)
        {
            _httpClient = httpClient;
            _logger = logger;
            _rateLimiter = new SemaphoreSlim(5, 5);

            _httpClient.BaseAddress = new Uri("https://openlibrary.org");
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            _jsonSettings = jsonSettings;
        }

        private async Task ReleaseRateLimiter()
        {
            await Task.Delay(1000 / _rateLimiter.CurrentCount);
            _rateLimiter.Release();
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> SearchAsync(
            string? query = null,
            string? sortBy = null,
            int page = 1,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _rateLimiter.WaitAsync(cancellationToken);

                var limit = 20;
                var offset = (page - 1) * limit;

                string searchQuery = string.IsNullOrWhiteSpace(query) ? "best reads" : query;
                string sortQuery = string.IsNullOrWhiteSpace(sortBy) ? "trending" : sortBy;

                var queryParams = new List<string>
                {
                    $"q={Uri.EscapeDataString(searchQuery)}",
                    $"limit={limit}",
                    $"offset={offset}",
                    "fields=key,title,author_name,first_publish_year,cover_i," +
                    "number_of_pages_median,ratings_average,ratings_count," +
                    "language,first_sentence,ebook_access,subject,time,id_amazon"
                };

                var response = await _httpClient.GetAsync(
                    $"/search.json?{string.Join("&", queryParams)}",
                    cancellationToken);

                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<OpenLibrarySearchResponse>(content, _jsonSettings);

                if (result == null)
                    return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(
                        "Failed to deserialize Open Library response");

                var books = result.Docs.Adapt<List<OpenLibraryBookDto>>();

                if (!string.IsNullOrWhiteSpace(sortBy))
                {
                    books = sortBy.ToLower() switch
                    {
                        "ratings" => books.OrderByDescending(b => b.RatingsAverage ?? 0).ToList(),
                        "popularity" => books.OrderByDescending(b => b.RatingsCount ?? 0).ToList(),
                        "trending" => books.OrderByDescending(b =>
                            ((b.RatingsCount ?? 0) * 0.5) +
                            ((b.RatingsAverage ?? 0) * 10)).ToList(),
                        _ => books
                    };
                }

                return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(
                    PaginatedResult<OpenLibraryBookDto>.Create(
                        books,
                        result.NumFound,
                        page,
                        limit));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching books. Query: {Query}", query);
                return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(
                    $"Open Library API error: {ex.Message}");
            }
            finally
            {
                await ReleaseRateLimiter();
            }
        }

        public async Task<Result<List<SubjectInfo>>> GetAllSubjectsAsync(
             CancellationToken cancellationToken = default)
        {
            try
            {
                var subjects = new List<SubjectInfo>
                {
                    new SubjectInfo { Name = "Fantasy" },
                    new SubjectInfo { Name = "Historical Fiction" },
                    new SubjectInfo { Name = "Horror" },
                    new SubjectInfo { Name = "Humor" },
                    new SubjectInfo { Name = "Literature" },
                    new SubjectInfo { Name = "Magic" },
                    new SubjectInfo { Name = "Mystery and Detective Stories" },
                    new SubjectInfo { Name = "Plays" },
                    new SubjectInfo { Name = "Poetry" },
                    new SubjectInfo { Name = "Romance" },
                    new SubjectInfo { Name = "Science Fiction" },
                    new SubjectInfo { Name = "Short Stories" },
                    new SubjectInfo { Name = "Thriller" },
                    new SubjectInfo { Name = "Young Adult" },
                    new SubjectInfo { Name = "Art" },
                    new SubjectInfo { Name = "Music" },
                    new SubjectInfo { Name = "Cooking" },
                    new SubjectInfo { Name = "Biography" },
                    new SubjectInfo { Name = "History" },
                    new SubjectInfo { Name = "Science" },
                    new SubjectInfo { Name = "Mathematics" },
                    new SubjectInfo { Name = "Programming" },
                    new SubjectInfo { Name = "Religion" },
                    new SubjectInfo { Name = "Psychology" },
                    new SubjectInfo { Name = "Education" },
                    new SubjectInfo { Name = "Business & Finance" },
                };

                return Result<List<SubjectInfo>>.SuccessResult(subjects);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching subjects");
                return Result<List<SubjectInfo>>.Failure($"An error occurred: {ex.Message}");
            }
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> SearchBooksByGenreAsync(
            string subject,
            string? sortBy = null,
            int page = 1,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _rateLimiter.WaitAsync(cancellationToken);

                var limit = 20;
                var offset = (page - 1) * limit;

                var queryParams = new List<string>
                {
                    $"q={Uri.EscapeDataString(subject)}",
                    $"limit={limit}",
                    $"offset={offset}",
                    "fields=key,title,author_name,first_publish_year,cover_i," +
                    "number_of_pages_median,ratings_average,ratings_count," +
                    "language,first_sentence,ebook_access,subject,time,id_amazon"
                };

                var response = await _httpClient.GetAsync(
                    $"/search.json?{string.Join("&", queryParams)}",
                    cancellationToken);

                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<OpenLibrarySearchResponse>(content, _jsonSettings);

                if (result == null || result.Docs == null)
                    return Result<PaginatedResult<OpenLibraryBookDto>>.Failure("No books found for this genre");

                var books = result.Docs.Adapt<List<OpenLibraryBookDto>>();

                if (!string.IsNullOrWhiteSpace(sortBy))
                {
                    books = sortBy.ToLower() switch
                    {
                        "ratings" => books.OrderByDescending(b => b.RatingsAverage ?? 0).ToList(),
                        "popularity" => books.OrderByDescending(b => b.RatingsCount ?? 0).ToList(),
                        "trending" => books.OrderByDescending(b =>
                            ((b.RatingsCount ?? 0) * 0.5) +
                            ((b.RatingsAverage ?? 0) * 10)).ToList(),
                        _ => books
                    };
                }

                return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(
                    PaginatedResult<OpenLibraryBookDto>.Create(
                        books,
                        books.Count,
                        page,
                        limit));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching books for genre: {Genre}", subject);
                return Result<PaginatedResult<OpenLibraryBookDto>>.Failure("Error fetching books");
            }
        }


        public async Task<Result<BookDetailsDto>> GetBookByIdAsync(
           string olid,
           CancellationToken cancellationToken = default)
        {
            try
            {
                await _rateLimiter.WaitAsync(cancellationToken);

                var response = await _httpClient.GetAsync(
                    $"/works/{olid}.json",
                    cancellationToken);

                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<BookDetailsResponse>(content, _jsonSettings);

                if (result == null)
                    return Result<BookDetailsDto>.Failure(
                        "Failed to deserialize Open Library response");

                var bookDetails = result.Adapt<BookDetailsDto>();
                return Result<BookDetailsDto>.SuccessResult(bookDetails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching book details. OLID: {Olid}", olid);
                return Result<BookDetailsDto>.Failure(
                    $"Open Library API error: {ex.Message}");
            }
            finally
            {
                await ReleaseRateLimiter();
            }
        }

        public async Task<Result<AuthorDetailsResponse>> GetAuthorDetailsAsync(
            string authorId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _rateLimiter.WaitAsync(cancellationToken);

                var response = await _httpClient.GetAsync(
                    $"/authors/{authorId}.json",
                    cancellationToken);

                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<AuthorDetailsResponse>(content, _jsonSettings);

                if (result == null)
                    return Result<AuthorDetailsResponse>.Failure(
                        "Failed to deserialize Open Library response");

                return Result<AuthorDetailsResponse>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching author details. AuthorId: {AuthorId}", authorId);
                return Result<AuthorDetailsResponse>.Failure(
                    $"Open Library API error: {ex.Message}");
            }
            finally
            {
                await ReleaseRateLimiter();
            }
        }
    }
}
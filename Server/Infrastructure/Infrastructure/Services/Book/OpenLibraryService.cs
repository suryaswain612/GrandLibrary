namespace Infrastructure.Services.Book
{
    using System.Net.Http.Headers;

    using Microsoft.Extensions.Logging;

    using Shared;

    using Mapster;

    using Newtonsoft.Json;

    using Application.Interfaces;

    using Models.Book;

    public class OpenLibraryService : IOpenLibraryService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<OpenLibraryService> _logger;
        private readonly JsonSerializerSettings _jsonSettings;
        private readonly SemaphoreSlim _rateLimiter;

        public OpenLibraryService(
            HttpClient httpClient,
            ILogger<OpenLibraryService> logger,
            JsonSerializerSettings jsonSettings)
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
             string query,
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
                    $"q={Uri.EscapeDataString(query)}",
                    $"limit={limit}",
                    $"offset={offset}",
                    "fields=key,title,author_name,author_key,first_publish_year,cover_i," +
                    "cover_edition_key,language,number_of_pages_median,ratings_average," +
                    //"cover_edition_key,isbn,language,number_of_pages_median,ratings_average," +
                    "ratings_count,first_sentence,ebook_access,subject,time,ddc,id_amazon"
                };

                var response = await _httpClient.GetAsync(
                    $"/search.json?{string.Join("&", queryParams)}",
                    cancellationToken);

                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonConvert.DeserializeObject<OpenLibrarySearchResponse>(content, _jsonSettings);

                if (result == null)
                    return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(
                        "Failed to deserialize Open Library response");

                var books = result.Docs.Adapt<List<OpenLibraryBookDto>>();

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
                await _rateLimiter.WaitAsync(cancellationToken);

                var response = await _httpClient.GetAsync(
                    "/subjects.json",
                    cancellationToken);

                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonConvert.DeserializeObject<Dictionary<string, SubjectInfo>>(content, _jsonSettings);

                if (result == null)
                    return Result<List<SubjectInfo>>.Failure(
                        "Failed to deserialize Open Library response");

                return Result<List<SubjectInfo>>.SuccessResult(result.Values.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching subjects");
                return Result<List<SubjectInfo>>.Failure(
                    $"Open Library API error: {ex.Message}");
            }
            finally
            {
                await ReleaseRateLimiter();
            }
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> GetBooksBySubjectAsync(
            string subject,
            string sortBy = "relevance",
            string sortDirection = "desc",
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
                    $"limit={limit}",
                    $"offset={offset}",
                    $"sort={sortBy}",
                    $"sort_order={sortDirection}"
                };

                var response = await _httpClient.GetAsync(
                    $"/subjects/{Uri.EscapeDataString(subject.ToLower())}.json?{string.Join("&", queryParams)}",
                    cancellationToken);

                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonConvert.DeserializeObject<SubjectResponse>(content, _jsonSettings);

                if (result == null)
                    return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(
                        "Failed to deserialize Open Library response");

                var books = result.Works.Adapt<List<OpenLibraryBookDto>>();
                return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(
                    PaginatedResult<OpenLibraryBookDto>.Create(
                        books,
                        result.WorkCount,
                        page,
                        limit));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching books by subject. Subject: {Subject}", subject);
                return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(
                    $"Open Library API error: {ex.Message}");
            }
            finally
            {
                await ReleaseRateLimiter();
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
                var result = JsonConvert.DeserializeObject<BookDetailsResponse>(content, _jsonSettings);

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

        public async Task<Result<List<string>>> GetBookSubjectsAsync(
            string olid,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _rateLimiter.WaitAsync(cancellationToken);

                var response = await _httpClient.GetAsync(
                    $"/works/{olid}/subjects.json",
                    cancellationToken);

                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonConvert.DeserializeObject<BookDetailsResponse>(content, _jsonSettings);

                if (result == null)
                    return Result<List<string>>.Failure(
                        "Failed to deserialize Open Library response");

                return Result<List<string>>.SuccessResult(result.Subjects);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching book subjects. OLID: {Olid}", olid);
                return Result<List<string>>.Failure(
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
                var result = JsonConvert.DeserializeObject<AuthorDetailsResponse>(content, _jsonSettings);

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
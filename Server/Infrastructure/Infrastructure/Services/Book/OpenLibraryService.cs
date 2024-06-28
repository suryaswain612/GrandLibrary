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

        //public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> SearchAsync(
        //     string query,
        //     int page = 1,
        //     CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        await _rateLimiter.WaitAsync(cancellationToken);

        //        var limit = 20;
        //        var offset = (page - 1) * limit;

        //        var queryParams = new List<string>
        //        {
        //            $"q={Uri.EscapeDataString(query)}",
        //            $"limit={limit}",
        //            $"offset={offset}",
        //            "fields=key,title,author_name,author_key,first_publish_year,cover_i," +
        //            "cover_edition_key,language,number_of_pages_median,ratings_average," +
        //            //"cover_edition_key,isbn,language,number_of_pages_median,ratings_average," +
        //            "ratings_count,first_sentence,ebook_access,subject,time,ddc,id_amazon"
        //        };

        //        var response = await _httpClient.GetAsync(
        //            $"/search.json?{string.Join("&", queryParams)}",
        //            cancellationToken);

        //        response.EnsureSuccessStatusCode();

        //        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        //        var result = JsonSerializer.Deserialize<OpenLibrarySearchResponse>(content, _jsonSettings);

        //        if (result == null)
        //            return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(
        //                "Failed to deserialize Open Library response");

        //        var books = result.Docs.Adapt<List<OpenLibraryBookDto>>();

        //        return Result<PaginatedResult<OpenLibraryBookDto>>.SuccessResult(
        //            PaginatedResult<OpenLibraryBookDto>.Create(
        //                books,
        //                result.NumFound,
        //                page,
        //                limit));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error searching books. Query: {Query}", query);
        //        return Result<PaginatedResult<OpenLibraryBookDto>>.Failure(
        //            $"Open Library API error: {ex.Message}");
        //    }
        //    finally
        //    {
        //        await ReleaseRateLimiter();
        //    }
        //}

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

        //public async Task<Result<List<SubjectInfo>>> GetAllSubjectsAsync(
        //    CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        await _rateLimiter.WaitAsync(cancellationToken);

        //        var response = await _httpClient.GetAsync(
        //            "/subjects.json",
        //            cancellationToken);

        //        response.EnsureSuccessStatusCode();
        //        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        //        var result = JsonSerializer.Deserialize<Dictionary<string, SubjectInfo>>(content, _jsonSettings);

        //        if (result == null)
        //            return Result<List<SubjectInfo>>.Failure(
        //                "Failed to deserialize Open Library response");

        //        return Result<List<SubjectInfo>>.SuccessResult(result.Values.ToList());
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error fetching subjects");
        //        return Result<List<SubjectInfo>>.Failure(
        //            $"Open Library API error: {ex.Message}");
        //    }
        //    finally
        //    {
        //        await ReleaseRateLimiter();
        //    }
        //}

        //public async Task<Result<List<SubjectInfo>>> GetAllSubjectsAsync(
        //    CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        await _rateLimiter.WaitAsync(cancellationToken);

        //        var predefinedSubjects = new List<string>
        //        {
        //            "fiction", "non-fiction", "history", "fantasy", "science_fiction",
        //            "biography", "mystery", "romance", "horror", "philosophy",
        //            "self-help", "psychology", "poetry", "business", "education",
        //            "technology", "art", "science", "religion", "comics", "sports"
        //        };

        //        var subjectsList = new List<SubjectInfo>();

        //        foreach (var subject in predefinedSubjects)
        //        {
        //            var url = $"/subjects/{subject}.json";
        //            var response = await _httpClient.GetAsync(url, cancellationToken);

        //            if (!response.IsSuccessStatusCode)
        //            {
        //                _logger.LogWarning($"Skipping subject {subject}. Status: {response.StatusCode}");
        //                continue;
        //            }

        //            var content = await response.Content.ReadAsStringAsync(cancellationToken);
        //            var result = JsonSerializer.Deserialize<SubjectResponse>(content, _jsonSettings);

        //            if (result != null)
        //            {
        //                subjectsList.Add(new SubjectInfo
        //                {
        //                    Name = result.Name,
        //                });
        //            }
        //        }

        //        return Result<List<SubjectInfo>>.SuccessResult(subjectsList);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error fetching subjects dynamically");
        //        return Result<List<SubjectInfo>>.Failure($"Open Library API error: {ex.Message}");
        //    }
        //    finally
        //    {
        //        await ReleaseRateLimiter();
        //    }
        //}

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
                var result = JsonSerializer.Deserialize<SubjectResponse>(content, _jsonSettings);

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
                var result = JsonSerializer.Deserialize<BookDetailsResponse>(content, _jsonSettings);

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
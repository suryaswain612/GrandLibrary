namespace Infrastructure.Services.Image
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Caching.Distributed;

    public interface IImageCacheService
    {
        Task<byte[]> GetCachedImageAsync(int coverId, string size = "M", bool bypassCache = false, CancellationToken cancellationToken = default);
        string GetLocalImageUrl(int coverId, string size = "M");
    }

    public class ImageCacheService : IImageCacheService
    {
        private readonly IDistributedCache _cache;
        private readonly HttpClient _httpClient;
        private readonly ILogger<ImageCacheService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly DistributedCacheEntryOptions _defaultCacheOptions;
        private static readonly SemaphoreSlim _throttler = new(3);
        private const int CACHE_DAYS = 7;

        private static readonly HashSet<string> _validSizes = new(StringComparer.OrdinalIgnoreCase)
        {
            "S", "M", "L"
        };

        public ImageCacheService(
            IDistributedCache cache,
            HttpClient httpClient,
            ILogger<ImageCacheService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

            _defaultCacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(CACHE_DAYS),
                SlidingExpiration = TimeSpan.FromDays(1)
            };
        }

        public string GetLocalImageUrl(int coverId, string size = "M")
        {
            if (!_validSizes.Contains(size))
            {
                throw new ArgumentException($"Invalid size parameter. Valid values are: {string.Join(", ", _validSizes)}", nameof(size));
            }

            var request = _httpContextAccessor.HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";
            return $"{baseUrl}/api/image/cover/{coverId}?size={size}";
        }

        public async Task<byte[]> GetCachedImageAsync(
            int coverId,
            string size = "M",
            bool bypassCache = false,
            CancellationToken cancellationToken = default)
        {
            if (!_validSizes.Contains(size))
            {
                throw new ArgumentException($"Invalid size parameter. Valid values are: {string.Join(", ", _validSizes)}", nameof(size));
            }

            if (bypassCache)
            {
                return await FetchImageAsync(coverId, size, cancellationToken);
            }

            var cacheKey = GetCacheKey(coverId, size);
            var cachedImage = await _cache.GetAsync(cacheKey, cancellationToken);

            if (cachedImage != null)
            {
                _logger.LogInformation("Image cache hit for cover ID {CoverId}", coverId);
                return cachedImage;
            }

            var imageBytes = await FetchImageAsync(coverId, size, cancellationToken);

            if (imageBytes != null)
            {
                await _cache.SetAsync(cacheKey, imageBytes, _defaultCacheOptions, cancellationToken);
                _logger.LogInformation("Cached cover image for ID {CoverId}", coverId);
            }

            return imageBytes;
        }

        private async Task<byte[]> FetchImageAsync(int coverId, string size, CancellationToken cancellationToken)
        {
            await _throttler.WaitAsync(cancellationToken);

            try
            {
                var openLibraryUrl = $"https://covers.openlibrary.org/b/id/{coverId}-{size}.jpg";
                using var response = await _httpClient.GetAsync(openLibraryUrl, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to fetch image for cover ID {CoverId}. Status: {Status}",
                        coverId, response.StatusCode);
                    return null;
                }

                var imageBytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);

                if (IsDefaultNoCoverImage(imageBytes))
                {
                    _logger.LogInformation("No cover image found for ID {CoverId}", coverId);
                    return null;
                }

                return imageBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cover image for ID {CoverId}", coverId);
                return null;
            }
            finally
            {
                _throttler.Release();
            }
        }

        private static string GetCacheKey(int coverId, string size)
        {
            return $"cover:{coverId}:{size}";
        }

        private static bool IsDefaultNoCoverImage(byte[] imageBytes)
        {
            return imageBytes == null || imageBytes.Length < 1000;
        }
    }
}
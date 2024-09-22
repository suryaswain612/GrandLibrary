namespace Web.Controllers.Image
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    using Infrastructure.Services.Image;

    public class ImageController : ApiController
    {
        private readonly IImageCacheService _imageCacheService;
        private readonly ILogger<ImageController> _logger;
        private const int CACHE_DAYS = 7;

        public ImageController(IImageCacheService imageCacheService, ILogger<ImageController> logger)
        {
            _imageCacheService = imageCacheService;
            _logger = logger;
        }

        /// <summary>
        /// Get a book cover image by its OpenLibrary cover ID
        /// </summary>
        [HttpGet("cover/{coverId}")]
        public async Task<IActionResult> GetCoverImage(
            [FromRoute] int coverId,
            [FromQuery] string size = "M",
            CancellationToken cancellationToken = default)
        {
            try
            {
                var imageBytes = await _imageCacheService.GetCachedImageAsync(coverId, size, false, cancellationToken);
                if (imageBytes == null)
                {
                    _logger.LogWarning("Cover image not found for ID {CoverId}", coverId);
                    return NotFound();
                }

                var cacheDuration = CACHE_DAYS * 24 * 60 * 60;
                var expirationDate = DateTimeOffset.UtcNow.AddDays(CACHE_DAYS);

                Response.Headers["Cache-Control"] = $"public, max-age={cacheDuration}";
                Response.Headers["Expires"] = expirationDate.ToString("R");
                Response.Headers["ETag"] = $"W/\"{coverId}-{size}\"";

                return File(imageBytes, "image/jpeg");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cover image for ID {CoverId}", coverId);
                return StatusCode(500, "Error fetching image");
            }
        }

        /// <summary>
        /// Get a book cover image as base64 string
        /// </summary>
        [HttpGet("cover/{coverId}/base64")]
        public async Task<IActionResult> GetCoverImageBase64(
            [FromRoute] int coverId,
            [FromQuery] string size = "M",
            CancellationToken cancellationToken = default)
        {
            try
            {
                var imageBytes = await _imageCacheService.GetCachedImageAsync(coverId, size, false, cancellationToken);
                if (imageBytes == null)
                {
                    _logger.LogWarning("Cover image not found for ID {CoverId}", coverId);
                    return NotFound();
                }

                var base64Image = Convert.ToBase64String(imageBytes);

                var cacheDuration = CACHE_DAYS * 24 * 60 * 60;
                Response.Headers["Cache-Control"] = $"public, max-age={cacheDuration}";

                return Ok(new { data = $"data:image/jpeg;base64,{base64Image}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cover image for ID {CoverId}", coverId);
                return StatusCode(500, "Error fetching image");
            }
        }

        /// <summary>
        /// Check if a cover image exists in the cache
        /// </summary>
        [HttpHead("cover/{coverId}")]
        public async Task<IActionResult> CheckCoverImage(
            [FromRoute] int coverId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var imageBytes = await _imageCacheService.GetCachedImageAsync(coverId, "M", false, cancellationToken);
                return imageBytes != null ? Ok() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking cover image for ID {CoverId}", coverId);
                return StatusCode(500, "Error fetching image");
            }
        }
    }
}
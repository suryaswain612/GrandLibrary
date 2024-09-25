namespace Web.Controllers.Image
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    using Application.Handlers.Image.Query;

    public class ImageController : ApiController
    {
        private const int CACHE_DAYS = 7;

        [HttpGet("cover/{coverId}")]
        public async Task<IActionResult> GetCoverImage(
            [FromRoute] int coverId,
            [FromQuery] string size = "M",
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetImageQuery(coverId, size), cancellationToken);

            if (!result.Success)
            {
                return NotFound();
            }

            var cacheDuration = CACHE_DAYS * 24 * 60 * 60;
            var expirationDate = DateTimeOffset.UtcNow.AddDays(CACHE_DAYS);

            Response.Headers["Cache-Control"] = $"public, max-age={cacheDuration}";
            Response.Headers["Expires"] = expirationDate.ToString("R");
            Response.Headers["ETag"] = $"W/\"{coverId}-{size}\"";

            return File(result.Data, "image/jpeg");
        }

        [HttpGet("cover/{coverId}/base64")]
        public async Task<IActionResult> GetCoverImageBase64(
            [FromRoute] int coverId,
            [FromQuery] string size = "M",
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetBase64ImageQuery(coverId, size),
                cancellationToken);

            if (!result.Success)
            {
                return NotFound();
            }

            var cacheDuration = CACHE_DAYS * 24 * 60 * 60;
            Response.Headers["Cache-Control"] = $"public, max-age={cacheDuration}";

            return Ok(new { data = result.Data });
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
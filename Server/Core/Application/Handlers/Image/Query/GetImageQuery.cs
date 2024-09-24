namespace Application.Handlers.Image.Query
{
    using Microsoft.Extensions.Logging;

    using MediatR;

    using Shared;

    using Application.Interfaces;

    public record GetImageQuery(int CoverId, string Size = "M", bool BypassCache = false) : IRequest<Result<byte[]>>;

    public class GetImageQueryHandler : IRequestHandler<GetImageQuery, Result<byte[]>>
    {
        private readonly IImageCacheService _imageService;
        private readonly ILogger<GetImageQueryHandler> _logger;

        public GetImageQueryHandler(IImageCacheService imageService, ILogger<GetImageQueryHandler> logger)
        {
            _imageService = imageService;
            _logger = logger;
        }

        public async Task<Result<byte[]>> Handle(GetImageQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var imageBytes = await _imageService.GetCachedImageAsync(
                    request.CoverId,
                    request.Size,
                    request.BypassCache,
                    cancellationToken);

                if (imageBytes == null)
                {
                    return Result<byte[]>.Failure("Image not found");
                }

                return Result<byte[]>.SuccessResult(imageBytes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting image for cover ID {CoverId}", request.CoverId);
                return Result<byte[]>.Failure($"Error retrieving image: {ex.Message}");
            }
        }
    }
}
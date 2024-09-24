namespace Application.Interfaces
{
    public interface IImageCacheService
    {
        Task<byte[]> GetCachedImageAsync(int coverId, string size = "M", bool bypassCache = false, CancellationToken cancellationToken = default);
        string GetLocalImageUrl(int coverId, string size = "M");
    }
}
namespace Application.Interfaces
{
    using Models.Book;

    using Shared;

    public interface IOpenLibraryService
    {
        Task<Result<PaginatedResult<OpenLibraryBookDto>>> SearchAsync(
            string query,
            int page = 1,
            CancellationToken cancellationToken = default);
    }
}

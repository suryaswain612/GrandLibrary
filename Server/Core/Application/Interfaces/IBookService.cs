namespace Application.Interfaces
{
    using Models.Book;

    using Shared;

    public interface IBookService
    {
        Task<Result<PaginatedResult<BookDto>>> SearchBooksAsync(
            string query,
            int page = 1,
            CancellationToken cancellationToken = default);
    }
}
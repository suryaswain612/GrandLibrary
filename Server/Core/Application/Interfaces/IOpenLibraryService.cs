namespace Application.Interfaces
{
    using Models.Book;

    using Shared;

    public interface IOpenLibraryService
    {
        Task<Result<PaginatedResult<OpenLibraryBookDto>>> SearchAsync(
            string? query = null,
            string? sortBy = null,
            int page = 1,
            CancellationToken cancellationToken = default);

        Task<Result<List<SubjectInfo>>> GetAllSubjectsAsync(
            CancellationToken cancellationToken = default);

        Task<Result<BookDetailsDto>> GetBookByIdAsync(
            string olid,
            CancellationToken cancellationToken = default);

        Task<Result<AuthorDetailsResponse>> GetAuthorDetailsAsync(
            string authorId,
            CancellationToken cancellationToken = default);

        Task<Result<PaginatedResult<OpenLibraryBookDto>>> SearchBooksByGenreAsync(
            string subject,
            string? sortBy = null,
            int page = 1,
            CancellationToken cancellationToken = default);
    }
}
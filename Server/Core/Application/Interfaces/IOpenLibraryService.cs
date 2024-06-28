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

        Task<Result<PaginatedResult<OpenLibraryBookDto>>> GetBooksBySubjectAsync(
            string subject,
            string sortBy = "relevance",
            string sortDirection = "desc",
            int page = 1,
            CancellationToken cancellationToken = default);

        Task<Result<BookDetailsDto>> GetBookByIdAsync(
            string olid,
            CancellationToken cancellationToken = default);

        Task<Result<List<string>>> GetBookSubjectsAsync(
            string olid,
            CancellationToken cancellationToken = default);

        Task<Result<AuthorDetailsResponse>> GetAuthorDetailsAsync(
            string authorId,
            CancellationToken cancellationToken = default);
    }
}
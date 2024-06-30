namespace Application.Interfaces
{
    using Shared;

    using Models.Book;

    public interface IBookService
    {
        Task<Result<PaginatedResult<OpenLibraryBookDto>>> SearchBooksAsync(
            string query = null,
            string sort = null,
            int page = 1,
            CancellationToken cancellationToken = default);

        Task<Result<BookDetailsDto>> GetBookDetailsAsync(
            string bookId,
            CancellationToken cancellationToken = default);

        Task<Result<PaginatedResult<OpenLibraryBookDto>>> GetBooksByGenreAsync(
            string genre,
            int page = 1,
            CancellationToken cancellationToken = default);

        Task<Result<List<SubjectInfo>>> GetGenresAsync(
            CancellationToken cancellationToken = default);

        Task<Result<UserBookInteractionDto>> ToggleLikeAsync(
            string userId,
            string bookId,
            CancellationToken cancellationToken = default);

        Task<Result<UserBookInteractionDto>> ToggleWatchlistAsync(
            string userId,
            string bookId,
            CancellationToken cancellationToken = default);

        Task<Result<UserBookInteractionDto>> RateBookAsync(
            string userId,
            string bookId,
            int rating,
            CancellationToken cancellationToken = default);

        Task<Result<AuthorDetailsResponse>> GetAuthorDetailsAsync(
            string authorKey,
            CancellationToken cancellationToken = default);
    }
}
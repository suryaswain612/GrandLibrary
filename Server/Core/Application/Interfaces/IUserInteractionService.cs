namespace Application.Interfaces
{
    using Models.Book;

    using Shared;

    public interface IUserInteractionService
    {
        Task<Result<UserBookInteractionDto>> ToggleWatchlistAsync(
            string userId,
            string bookId,
            CancellationToken cancellationToken = default);

        Task<Result<UserBookInteractionDto>> ToggleLikeAsync(
            string userId,
            string bookId,
            CancellationToken cancellationToken = default);

        Task<Result<UserBookInteractionDto>> RateBookAsync(
            string userId,
            string bookId,
            int rating,
            CancellationToken cancellationToken = default);

        Task<Result<PaginatedResult<OpenLibraryBookDto>>> GetUserWatchlistAsync(
            string userId,
            int page = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default);

        Task<Result<PaginatedResult<OpenLibraryBookDto>>> GetUserLikedBooksAsync(
            string userId,
            int page = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default);

        Task<Result<OpenLibraryBookDto>> EnrichWithUserInteraction(
            OpenLibraryBookDto book,
            string userId,
            CancellationToken cancellationToken = default);

        Task<Result<List<OpenLibraryBookDto>>> EnrichWithUserInteractions(
            List<OpenLibraryBookDto> books,
            string userId,
            CancellationToken cancellationToken = default);
    }
}
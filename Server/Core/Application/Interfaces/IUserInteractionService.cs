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
    }
}
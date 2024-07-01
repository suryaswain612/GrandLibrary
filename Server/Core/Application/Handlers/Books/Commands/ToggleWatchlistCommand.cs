namespace Application.Handlers.Books.Commands
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record ToggleWatchlistCommand(string UserId, string BookId) : IRequest<Result<UserBookInteractionDto>>;

    public class ToggleWatchlistCommandHandler
        : IRequestHandler<ToggleWatchlistCommand, Result<UserBookInteractionDto>>
    {
        private readonly IUserInteractionService _userInteractionService;
        private readonly ILogger<ToggleWatchlistCommandHandler> _logger;

        public ToggleWatchlistCommandHandler(
            IUserInteractionService userInteractionService,
            ILogger<ToggleWatchlistCommandHandler> logger)
        {
            _userInteractionService = userInteractionService;
            _logger = logger;
        }

        public async Task<Result<UserBookInteractionDto>> Handle(
            ToggleWatchlistCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _userInteractionService.ToggleWatchlistAsync(
                    request.UserId,
                    request.BookId,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling watchlist for user {UserId} and book {BookId}",
                    request.UserId, request.BookId);
                throw;
            }
        }
    }
}
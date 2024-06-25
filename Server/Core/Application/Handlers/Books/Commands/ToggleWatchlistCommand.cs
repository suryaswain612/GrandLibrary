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
        private readonly IBookService _bookService;
        private readonly ILogger<ToggleWatchlistCommandHandler> _logger;

        public ToggleWatchlistCommandHandler(
            IBookService bookService,
            ILogger<ToggleWatchlistCommandHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<UserBookInteractionDto>> Handle(
            ToggleWatchlistCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _bookService.ToggleWatchlistAsync(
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
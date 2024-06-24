namespace Application.Handlers.Books.Commands
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record ToggleLikeCommand(string UserId, string BookId) : IRequest<Result<UserBookInteractionDto>>;

    public class ToggleLikeCommandHandler
        : IRequestHandler<ToggleLikeCommand, Result<UserBookInteractionDto>>
    {
        private readonly IBookService _bookService;
        private readonly ILogger<ToggleLikeCommandHandler> _logger;

        public ToggleLikeCommandHandler(
            IBookService bookService,
            ILogger<ToggleLikeCommandHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<UserBookInteractionDto>> Handle(
            ToggleLikeCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _bookService.ToggleLikeAsync(
                    request.UserId,
                    request.BookId,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling like for user {UserId} and book {BookId}",
                    request.UserId, request.BookId);
                throw;
            }
        }
    }
}
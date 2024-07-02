namespace Application.Handlers.Books.Commands
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record RateBookCommand(string UserId, string BookId, int Rating) : IRequest<Result<UserBookInteractionDto>>;

    public class RateBookCommandHandler
        : IRequestHandler<RateBookCommand, Result<UserBookInteractionDto>>
    {
        private readonly IUserInteractionService _userInteractionService;
        private readonly ILogger<RateBookCommandHandler> _logger;

        public RateBookCommandHandler(
            IUserInteractionService userInteractionService,
            ILogger<RateBookCommandHandler> logger)
        {
            _userInteractionService = userInteractionService;
            _logger = logger;
        }

        public async Task<Result<UserBookInteractionDto>> Handle(
            RateBookCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _userInteractionService.RateBookAsync(
                    request.UserId,
                    request.BookId,
                    request.Rating,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rating book for user {UserId} and book {BookId}",
                    request.UserId, request.BookId);
                throw;
            }
        }
    }
}
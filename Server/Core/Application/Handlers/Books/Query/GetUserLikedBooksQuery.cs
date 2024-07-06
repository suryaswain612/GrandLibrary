namespace Application.Handlers.Books.Query
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record GetUserLikedBooksQuery(int Page = 1) : IRequest<Result<PaginatedResult<OpenLibraryBookDto>>>;

    public class GetUserLikedBooksQueryHandler
        : IRequestHandler<GetUserLikedBooksQuery, Result<PaginatedResult<OpenLibraryBookDto>>>
    {
        private readonly IUserInteractionService _userInteractionService;
        private readonly IUser _user;
        private readonly ILogger<GetUserLikedBooksQueryHandler> _logger;

        public GetUserLikedBooksQueryHandler(
            IUserInteractionService userInteractionService,
            IUser user,
            ILogger<GetUserLikedBooksQueryHandler> logger)
        {
            _userInteractionService = userInteractionService;
            _user = user;
            _logger = logger;
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> Handle(
            GetUserLikedBooksQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _userInteractionService.GetUserLikedBooksAsync(
                    _user.Id,
                    request.Page,
                    cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting liked books for user {UserId}", _user.Id);
                throw;
            }
        }
    }
}

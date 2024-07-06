namespace Application.Handlers.Books.Query
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record GetUserWatchlistQuery(int Page = 1) : IRequest<Result<PaginatedResult<OpenLibraryBookDto>>>;

    public class GetUserWatchlistQueryHandler
        : IRequestHandler<GetUserWatchlistQuery, Result<PaginatedResult<OpenLibraryBookDto>>>
    {
        private readonly IUserInteractionService _userInteractionService;
        private readonly IUser _user;
        private readonly ILogger<GetUserWatchlistQueryHandler> _logger;

        public GetUserWatchlistQueryHandler(
            IUserInteractionService userInteractionService,
            IUser user,
            ILogger<GetUserWatchlistQueryHandler> logger)
        {
            _userInteractionService = userInteractionService;
            _user = user;
            _logger = logger;
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> Handle(
            GetUserWatchlistQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _userInteractionService.GetUserWatchlistAsync(
                    _user.Id,
                    request.Page,
                    cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting watchlist for user {UserId}", _user.Id);
                throw;
            }
        }
    }
}
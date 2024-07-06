namespace Application.Handlers.Books.Query
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record GetBooksByGenreQuery(string Genre, int Page = 1) : IRequest<Result<PaginatedResult<OpenLibraryBookDto>>>;

    public class GetBooksByGenreQueryHandler
        : IRequestHandler<GetBooksByGenreQuery, Result<PaginatedResult<OpenLibraryBookDto>>>
    {
        private readonly IBookService _bookService;
        private readonly IUser _user;
        private readonly ILogger<GetBooksByGenreQueryHandler> _logger;

        public GetBooksByGenreQueryHandler(
            IBookService bookService,
            ILogger<GetBooksByGenreQueryHandler> logger,
            IUser user)
        {
            _bookService = bookService;
            _logger = logger;
            _user = user;
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> Handle(
            GetBooksByGenreQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _bookService.GetBooksByGenreAsync(
                    request.Genre,
                    request.Page,
                    _user?.Id,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting books by genre: {Genre}", request.Genre);
                throw;
            }
        }
    }
}
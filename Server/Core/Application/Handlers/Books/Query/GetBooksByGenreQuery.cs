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
        private readonly ILogger<GetBooksByGenreQueryHandler> _logger;

        public GetBooksByGenreQueryHandler(
            IBookService bookService,
            ILogger<GetBooksByGenreQueryHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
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
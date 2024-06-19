namespace Application.Handlers.Books.Query
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record SearchBooksQuery(string Query, int Page = 1) : IRequest<Result<PaginatedResult<BookDto>>>;

    public class SearchBooksQueryHandler : IRequestHandler<SearchBooksQuery, Result<PaginatedResult<BookDto>>>
    {
        private readonly IBookService _bookService;
        private readonly ILogger<SearchBooksQueryHandler> _logger;

        public SearchBooksQueryHandler(
            IBookService bookService,
            ILogger<SearchBooksQueryHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<PaginatedResult<BookDto>>> Handle(
            SearchBooksQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _bookService.SearchBooksAsync(
                    request.Query,
                    request.Page,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching books with query: {Query}", request.Query);
                throw;
            }
        }
    }
}
namespace Application.Handlers.Books.Query
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record SearchBooksQuery(string Query = null, string Sort = null, int Page = 1) : IRequest<Result<PaginatedResult<OpenLibraryBookDto>>>;

    public class SearchBooksQueryHandler : IRequestHandler<SearchBooksQuery, Result<PaginatedResult<OpenLibraryBookDto>>>
    {
        private readonly IBookService _bookService;
        private readonly IUser _user;
        private readonly ILogger<SearchBooksQueryHandler> _logger;

        public SearchBooksQueryHandler(
            IBookService bookService,
            IUser user,
            ILogger<SearchBooksQueryHandler> logger)
        {
            _bookService = bookService;
            _user = user;
            _logger = logger;
        }

        public async Task<Result<PaginatedResult<OpenLibraryBookDto>>> Handle(
            SearchBooksQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _bookService.SearchBooksAsync(
                    request.Query,
                    request.Sort,
                    request.Page,
                    _user?.Id,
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
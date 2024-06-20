namespace Application.Handlers.Books.Query
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record GetBookDetailsQuery(string BookId) : IRequest<Result<BookDetailsDto>>;

    public class GetBookDetailsQueryHandler : IRequestHandler<GetBookDetailsQuery, Result<BookDetailsDto>>
    {
        private readonly IBookService _bookService;
        private readonly ILogger<GetBookDetailsQueryHandler> _logger;

        public GetBookDetailsQueryHandler(
            IBookService bookService,
            ILogger<GetBookDetailsQueryHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<BookDetailsDto>> Handle(
            GetBookDetailsQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _bookService.GetBookDetailsAsync(
                    request.BookId,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book details for ID: {BookId}", request.BookId);
                throw;
            }
        }
    }
}
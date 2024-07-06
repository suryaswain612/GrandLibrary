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
        private readonly IUser _user;
        private readonly ILogger<GetBookDetailsQueryHandler> _logger;

        public GetBookDetailsQueryHandler(
            IBookService bookService,
            ILogger<GetBookDetailsQueryHandler> logger,
            IUser user)
        {
            _bookService = bookService;
            _logger = logger;
            _user = user;
        }

        public async Task<Result<BookDetailsDto>> Handle(
            GetBookDetailsQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _bookService.GetBookDetailsAsync(
                    request.BookId,
                    _user?.Id,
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
namespace Application.Handlers.Books.Query
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record GetGenresQuery : IRequest<Result<List<SubjectInfo>>>;

    public class GetGenresQueryHandler : IRequestHandler<GetGenresQuery, Result<List<SubjectInfo>>>
    {
        private readonly IBookService _bookService;
        private readonly ILogger<GetGenresQueryHandler> _logger;

        public GetGenresQueryHandler(
            IBookService bookService,
            ILogger<GetGenresQueryHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<List<SubjectInfo>>> Handle(
            GetGenresQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _bookService.GetGenresAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting genres");
                throw;
            }
        }
    }
}
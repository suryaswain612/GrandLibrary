namespace Application.Handlers.Books.Query
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using MediatR;

    using Models.Book;

    using Shared;

    public record GetAuthorDetailsQuery(string AuthorKey) : IRequest<Result<AuthorDetailsResponse>>;

    public class GetAuthorDetailsQueryHandler : IRequestHandler<GetAuthorDetailsQuery, Result<AuthorDetailsResponse>>
    {
        private readonly IBookService _bookService;
        private readonly ILogger<GetAuthorDetailsQueryHandler> _logger;

        public GetAuthorDetailsQueryHandler(
            IBookService bookService,
            ILogger<GetAuthorDetailsQueryHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<AuthorDetailsResponse>> Handle(
            GetAuthorDetailsQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _bookService.GetAuthorDetailsAsync(
                    request.AuthorKey,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching author details for key: {AuthorKey}", request.AuthorKey);
                throw;
            }
        }
    }
}

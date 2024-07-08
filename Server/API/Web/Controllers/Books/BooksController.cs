namespace Web.Controllers.Books
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Authorization;

    using Application.Interfaces;
    using Application.Handlers.Books.Query;
    using Application.Handlers.Books.Commands;

    using Models.Book;

    using Shared;

    using Web.Extensions;

    public class BooksController : ApiController
    {
        private readonly IUser _user;

        public BooksController(IUser user)
        {
            _user = user;
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(Result<PaginatedResult<OpenLibraryBookDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<Result<PaginatedResult<OpenLibraryBookDto>>>> Search(
            [FromQuery] string? query,
            [FromQuery] string? sort,
            [FromQuery] int page = 1)
        {
            return await Mediator.Send(new SearchBooksQuery(query, sort, page)).ToActionResult();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Result<BookDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result<BookDetailsDto>>> GetById(string id)
        {
            return await Mediator.Send(new GetBookDetailsQuery(id)).ToActionResult();
        }

        [HttpGet("genres")]
        [ProducesResponseType(typeof(Result<List<SubjectInfo>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<Result<List<SubjectInfo>>>> GetGenres()
        {
            return await Mediator.Send(new GetGenresQuery()).ToActionResult();
        }

        [HttpGet("by-genre/{genre}")]
        [ProducesResponseType(typeof(Result<PaginatedResult<OpenLibraryBookDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<Result<PaginatedResult<OpenLibraryBookDto>>>> GetByGenre(
            string genre,
            [FromQuery] int page = 1)
        {
            return await Mediator.Send(new GetBooksByGenreQuery(genre, page)).ToActionResult();
        }

        [HttpGet("author/{authorKey}")]
        [ProducesResponseType(typeof(Result<AuthorDetailsResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result<AuthorDetailsResponse>>> GetAuthorDetails(string authorKey)
        {
            return await Mediator.Send(new GetAuthorDetailsQuery(authorKey)).ToActionResult();
        }

        [Authorize]
        [HttpPost("{bookId}/like")]
        [ProducesResponseType(typeof(Result<UserBookInteractionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result<UserBookInteractionDto>>> ToggleLike(string bookId)
        {
            return await Mediator.Send(new ToggleLikeCommand(_user.Id, bookId)).ToActionResult();
        }

        [Authorize]
        [HttpPost("{bookId}/watchlist")]
        [ProducesResponseType(typeof(Result<UserBookInteractionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result<UserBookInteractionDto>>> ToggleWatchlist(string bookId)
        {
            return await Mediator.Send(new ToggleWatchlistCommand(_user.Id, bookId)).ToActionResult();
        }

        [Authorize]
        [HttpPost("{bookId}/rate")]
        [ProducesResponseType(typeof(Result<UserBookInteractionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Result<UserBookInteractionDto>>> RateBook(
            string bookId,
            [FromBody] RateBookRequest request)
        {
            if (request.Rating < 1 || request.Rating > 5)
            {
                return BadRequest(Result<UserBookInteractionDto>.Failure(
                    new List<string> { "Rating must be between 1 and 5." }));
            }

            return await Mediator.Send(
                new RateBookCommand(_user.Id, bookId, request.Rating)).ToActionResult();
        }

        [Authorize]
        [HttpGet("watchlist")]
        [ProducesResponseType(typeof(Result<PaginatedResult<OpenLibraryBookDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<Result<PaginatedResult<OpenLibraryBookDto>>>> GetWatchlist(
            [FromQuery] int page = 1)
        {
            return await Mediator.Send(new GetUserWatchlistQuery(page)).ToActionResult();
        }

        [Authorize]
        [HttpGet("liked")]
        [ProducesResponseType(typeof(Result<PaginatedResult<OpenLibraryBookDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<Result<PaginatedResult<OpenLibraryBookDto>>>> GetLikedBooks(
            [FromQuery] int page = 1)
        {
            return await Mediator.Send(new GetUserLikedBooksQuery(page)).ToActionResult();
        }
    }

    public class RateBookRequest
    {
        public int Rating { get; set; }
    }
}

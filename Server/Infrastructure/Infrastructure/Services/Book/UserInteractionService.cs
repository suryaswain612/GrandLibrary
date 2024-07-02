namespace Infrastructure.Services.Book
{
    using Microsoft.Extensions.Logging;
    using Microsoft.EntityFrameworkCore;

    using Application.Interfaces;

    using Domain;
    using Domain.Entities;
    using Domain.Interfaces;

    using Models.Book;

    using Shared;
    using Shared.Interfaces;

    using Mapster;

    public class UserInteractionService : IUserInteractionService
    {
        private readonly IRepository<UserBookInteraction> _interactionRepository;
        private readonly IRepository<Book> _bookRepository;
        private readonly IOpenLibraryService _openLibraryService;
        private readonly IDomainEventDispatcher _eventDispatcher;
        private readonly ILogger<UserInteractionService> _logger;

        public UserInteractionService(
            IRepository<UserBookInteraction> interactionRepository,
            IRepository<Book> bookRepository,
            IOpenLibraryService openLibraryService,
            IDomainEventDispatcher eventDispatcher,
            ILogger<UserInteractionService> logger)
        {
            _interactionRepository = interactionRepository;
            _bookRepository = bookRepository;
            _openLibraryService = openLibraryService;
            _eventDispatcher = eventDispatcher;
            _logger = logger;
        }

        public async Task<Result<UserBookInteractionDto>> ToggleWatchlistAsync(
                    string userId,
                    string bookId,
                    CancellationToken cancellationToken = default)
        {
            try
            {
                var interaction = await _interactionRepository.FirstOrDefaultAsync<UserBookInteraction>(
                    i => i.UserId == userId && i.BookId == bookId,
                    cancellationToken);

                if (interaction == null)
                {
                    var book = await EnsureBookExistsAsync(bookId, cancellationToken);
                    if (book == null)
                    {
                        return Result<UserBookInteractionDto>.Failure("Book not found");
                    }

                    interaction = new UserBookInteraction(userId, book.Id);
                    await _interactionRepository.AddAsync(interaction, cancellationToken);
                }

                interaction.UpdateInteraction(isWatchlisted: !interaction.IsWatchlisted);

                if (!interaction.IsWatchlisted && !interaction.IsLiked && !interaction.Rating.HasValue)
                {
                    await _interactionRepository.DeleteAsync(interaction, cancellationToken);
                    await CleanupBookIfUnusedAsync(bookId, cancellationToken);
                }
                else
                {
                    await _interactionRepository.SaveChangesAsync(cancellationToken);
                }

                interaction.AddDomainEvent(new UserInteractionUpdatedEvent(userId, bookId));
                await _eventDispatcher.DispatchAndClearEvents(new[] { interaction });

                return Result<UserBookInteractionDto>.SuccessResult(interaction.Adapt<UserBookInteractionDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling watchlist for user {UserId} and book {BookId}", userId, bookId);
                return Result<UserBookInteractionDto>.Failure("Error updating watchlist status");
            }
        }

        public async Task<Result<UserBookInteractionDto>> ToggleLikeAsync(
            string userId,
            string bookId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var interaction = await _interactionRepository.FirstOrDefaultAsync<UserBookInteraction>(
                    i => i.UserId == userId && i.BookId == bookId,
                    cancellationToken);

                if (interaction == null)
                {
                    var book = await EnsureBookExistsAsync(bookId, cancellationToken);
                    if (book == null)
                    {
                        return Result<UserBookInteractionDto>.Failure("Book not found");
                    }

                    interaction = new UserBookInteraction(userId, book.Id);
                    await _interactionRepository.AddAsync(interaction, cancellationToken);
                }

                interaction.UpdateInteraction(isLiked: !interaction.IsLiked);

                if (!interaction.IsWatchlisted && !interaction.IsLiked && !interaction.Rating.HasValue)
                {
                    await _interactionRepository.DeleteAsync(interaction, cancellationToken);
                    await CleanupBookIfUnusedAsync(bookId, cancellationToken);
                }
                else
                {
                    await _interactionRepository.SaveChangesAsync(cancellationToken);
                }

                interaction.AddDomainEvent(new UserInteractionUpdatedEvent(userId, bookId));
                await _eventDispatcher.DispatchAndClearEvents(new[] { interaction });

                return Result<UserBookInteractionDto>.SuccessResult(interaction.Adapt<UserBookInteractionDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling like for user {UserId} and book {BookId}", userId, bookId);
                return Result<UserBookInteractionDto>.Failure("Error updating like status");
            }
        }
        public async Task<Result<UserBookInteractionDto>> RateBookAsync(
            string userId,
            string bookId,
            int rating,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (rating < 1 || rating > 5)
                {
                    return Result<UserBookInteractionDto>.Failure("Rating must be between 1 and 5");
                }

                var interaction = await _interactionRepository.FirstOrDefaultAsync<UserBookInteraction>(
                    i => i.UserId == userId && i.BookId == bookId,
                    cancellationToken);

                if (interaction == null)
                {
                    var book = await EnsureBookExistsAsync(bookId, cancellationToken);
                    if (book == null)
                    {
                        return Result<UserBookInteractionDto>.Failure("Book not found");
                    }

                    interaction = new UserBookInteraction(userId, book.Id);
                    await _interactionRepository.AddAsync(interaction, cancellationToken);
                }

                interaction.UpdateInteraction(rating: rating);
                await _interactionRepository.SaveChangesAsync(cancellationToken);

                interaction.AddDomainEvent(new UserInteractionUpdatedEvent(userId, bookId));
                await _eventDispatcher.DispatchAndClearEvents(new[] { interaction });

                return Result<UserBookInteractionDto>.SuccessResult(interaction.Adapt<UserBookInteractionDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rating book for user {UserId} and book {BookId}", userId, bookId);
                return Result<UserBookInteractionDto>.Failure("Error rating book");
            }
        }

        private async Task<Book?> EnsureBookExistsAsync(string openLibraryId, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.FirstOrDefaultAsync<Book>(
                b => b.OpenLibraryId == openLibraryId,
                cancellationToken);

            if (book == null)
            {
                var bookDetails = await _openLibraryService.GetBookByIdAsync(openLibraryId, cancellationToken);
                if (!bookDetails.Success) return null;

                var searchResult = await _openLibraryService.SearchAsync(
                    $"key:/works/{openLibraryId}",
                    null,
                    1,
                    cancellationToken);

                if (!searchResult.Success || !searchResult.Data.Data.Any())
                {
                    book = new Book(openLibraryId, bookDetails.Data.Title);
                    book.UpdateFromOpenLibrary(
                        bookDetails.Data.Title,
                        bookDetails.Data.Authors?.FirstOrDefault()?.Key,
                        bookDetails.Data.CoverUrls?.FirstOrDefault(),
                        bookDetails.Data.FirstSentence,
                        null,
                        null,
                        null,
                        bookDetails.Data.FirstPublishDate,
                        bookDetails.Data.Subjects?.FirstOrDefault()
                    );
                }
                else
                {
                    var searchData = searchResult.Data.Data.First();
                    book = new Book(openLibraryId, searchData.Title);
                    book.UpdateFromOpenLibrary(
                        searchData.Title,
                        searchData.Author,
                        searchData.CoverUrl,
                        searchData.FirstSentence,
                        searchData.NumberOfPages,
                        searchData.RatingsAverage,
                        searchData.RatingsCount,
                        searchData.PublishYear,
                        searchData.Subjects?.FirstOrDefault()
                    );
                }

                await _bookRepository.AddAsync(book, cancellationToken);
                await _bookRepository.SaveChangesAsync(cancellationToken);
            }

            return book;
        }

        private async Task CleanupBookIfUnusedAsync(string bookId, CancellationToken cancellationToken)
        {
            var hasInteractions = await _interactionRepository.AsNoTracking()
                .AnyAsync(i => i.BookId == bookId, cancellationToken);

            if (!hasInteractions)
            {
                var book = await _bookRepository.GetByIdAsync<Book>(bookId, cancellationToken);
                if (book != null)
                {
                    await _bookRepository.DeleteAsync(book, cancellationToken);
                    await _bookRepository.SaveChangesAsync(cancellationToken);
                }
            }
        }
    }
}

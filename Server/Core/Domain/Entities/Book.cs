namespace Domain.Entities
{
    using System.ComponentModel.DataAnnotations;

    public class Book : BaseAuditableEntity
    {
        public Book() {}

        public Book(string openLibraryId, string title)
        {
            OpenLibraryId = openLibraryId;
            Title = title;
        }

        [Required]
        public string OpenLibraryId { get; private set; }

        [Required]
        public string Title { get; private set; }

        public string? AuthorName { get; private set; }
        public string? CoverUrl { get; private set; }
        public string? FirstSentence { get; private set; }
        public int? PageCount { get; private set; }
        public int? RatingsAverage { get; private set; }
        public int? RatingsCount { get; private set; }
        public string? PublishYear { get; private set; }
        public string? MainGenre { get; private set; }

        public ICollection<UserBookInteraction> UserInteractions { get; private set; } = new List<UserBookInteraction>();

        public void UpdateFromOpenLibrary(
            string title,
            string? authorName,
            string? coverUrl,
            string? firstSentence,
            int? pageCount,
            int? ratingsAverage,
            int? ratingsCount,
            string? publishYear,
            string? mainGenre)
        {
            Title = title;
            AuthorName = authorName;
            CoverUrl = coverUrl;
            FirstSentence = firstSentence;
            PageCount = pageCount;
            RatingsAverage = ratingsAverage;
            RatingsCount = ratingsCount;
            PublishYear = publishYear;
            MainGenre = mainGenre;

            UpdatedDate = DateTimeOffset.UtcNow;
        }
    }
}
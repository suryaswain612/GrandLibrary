namespace Domain.Entities
{
    using System.ComponentModel.DataAnnotations;

    public class Book : BaseAuditableEntity
    {
        public Book(string openLibraryId, string title)
        {
            OpenLibraryId = openLibraryId;
            Title = title;
        }

        public Book() { } // For EF Core

        [Required]
        public string OpenLibraryId { get; private set; }

        [Required]
        public string Title { get; private set; }

        public string AuthorName { get; private set; }
        public string AuthorKey { get; private set; }
        public string CoverUrl { get; private set; }
        public int? PublishYear { get; private set; }
        public string ISBN { get; private set; }
        public string Language { get; private set; }
        public int? NumberOfPages { get; private set; }
        public decimal? Rating { get; private set; }
        public int? RatingsCount { get; private set; }
        public string FirstSentence { get; private set; }
        public bool IsEbookAvailable { get; private set; }
        public string DeweyDecimal { get; private set; }
        public string AmazonId { get; private set; }

        public ICollection<BookGenre> BookGenres { get; private set; } = new List<BookGenre>();
        public ICollection<UserBookInteraction> UserInteractions { get; private set; } = new List<UserBookInteraction>();

        public void UpdateFromOpenLibrary(
            string authorName,
            string authorKey,
            string coverUrl,
            int? publishYear,
            string isbn,
            string language,
            int? numberOfPages,
            decimal? rating,
            int? ratingsCount,
            string firstSentence,
            bool isEbookAvailable,
            string deweyDecimal,
            string amazonId)
        {
            AuthorName = authorName;
            AuthorKey = authorKey;
            CoverUrl = coverUrl;
            PublishYear = publishYear;
            ISBN = isbn;
            Language = language;
            NumberOfPages = numberOfPages;
            Rating = rating;
            RatingsCount = ratingsCount;
            FirstSentence = firstSentence;
            IsEbookAvailable = isEbookAvailable;
            DeweyDecimal = deweyDecimal;
            AmazonId = amazonId;
        }

        public void AddGenre(Genre genre)
        {
            if (genre == null) return;

            if (BookGenres.All(bg => bg.GenreId != genre.Id))
            {
                BookGenres.Add(new BookGenre(this, genre));
            }
        }

        public void RemoveGenre(Genre genre)
        {
            if (genre == null) return;

            var bookGenre = BookGenres.FirstOrDefault(bg => bg.GenreId == genre.Id);
            if (bookGenre != null)
            {
                BookGenres.Remove(bookGenre);
            }
        }
    }
}

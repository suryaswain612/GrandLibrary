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

        public Book() { }

        [Required]
        public string OpenLibraryId { get; private set; }

        [Required]
        public string Title { get; private set; }
        public string? AuthorName { get; private set; }
        public string? CoverUrl { get; private set; }
        public ICollection<BookGenre> BookGenres { get; private set; } = new List<BookGenre>();
        public ICollection<UserBookInteraction> UserInteractions { get; private set; } = new List<UserBookInteraction>();

        public void UpdateFromOpenLibrary(
            string title,
            string? authorName,
            string? coverUrl)
        {
            Title = title;
            AuthorName = authorName;
            CoverUrl = coverUrl;
            CreatedDate = DateTimeOffset.UtcNow;
            UpdatedDate = DateTimeOffset.UtcNow;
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

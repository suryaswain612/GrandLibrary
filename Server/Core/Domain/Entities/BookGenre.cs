namespace Domain.Entities
{
    public class BookGenre
    {
        private BookGenre() { } // For EF Core

        public BookGenre(Book book, Genre genre)
        {
            Book = book;
            Genre = genre;
            BookId = book.Id;
            GenreId = genre.Id;
        }

        public string BookId { get; private set; }
        public string GenreId { get; private set; }

        public Book Book { get; private set; }
        public Genre Genre { get; private set; }
    }
}
namespace Models.Book
{
    using Mapster;

    using Domain.Entities;

    public class BookDto : BaseDto<BookDto, Book>, IMapFrom<Book>
    {
        public string Id { get; set; }
        public string OpenLibraryId { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public string AuthorKey { get; set; }
        public string CoverUrl { get; set; }
        public int? PublishYear { get; set; }
        public string ISBN { get; set; }
        public string Language { get; set; }
        public int? NumberOfPages { get; set; }
        public decimal? Rating { get; set; }
        public int? RatingsCount { get; set; }
        public string FirstSentence { get; set; }
        public bool IsEbookAvailable { get; set; }
        public string DeweyDecimal { get; set; }
        public string AmazonId { get; set; }
        public List<GenreDto> Genres { get; set; } = new();
        public UserBookInteractionDto UserInteraction { get; set; }

        public override void Mapping(TypeAdapterConfig config)
        {
            base.Mapping(config);
            config.NewConfig<Book, BookDto>()
                .Map(dest => dest.Genres, src => src.BookGenres.Select(bg => bg.Genre))
                .Compile();
        }
    }
}
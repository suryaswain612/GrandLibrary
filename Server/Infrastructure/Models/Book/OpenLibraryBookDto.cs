namespace Models.Book
{
    using Mapster;

    using Domain.Entities;

    public class OpenLibraryBookDto : BaseDto<OpenLibraryBookDto, Book>, IMapFrom<Book>
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string CoverUrl { get; set; }
        public string? PublishYear { get; set; }
        public List<string> Languages { get; set; }
        public int? NumberOfPages { get; set; }
        public int? RatingsCount { get; set; }
        public int? RatingsAverage { get; set; }
        public string FirstSentence { get; set; }
        public bool IsEbookAvailable { get; set; }
        public List<string> Subjects { get; set; }
        public List<string> TimePeriod { get; set; }
        public List<string> AmazonIds { get; set; }
        public UserBookInteractionDto? UserInteraction { get; set; }
        public override void Mapping(TypeAdapterConfig config)
        {
            base.Mapping(config);

            config.NewConfig<OpenLibraryDoc, OpenLibraryBookDto>()
                .Map(dest => dest.Id, src => src.Key.Replace("/works/", ""))
                .Map(dest => dest.Title, src => src.Title)
                .Map(dest => dest.Author, src => src.AuthorNames != null && src.AuthorNames.Any() ? src.AuthorNames[0] : null)
                .Map(dest => dest.CoverUrl, src => GetCoverUrl(src))
                .Map(dest => dest.PublishYear, src => src.FirstPublishYear.ToString())
                .Map(dest => dest.Languages, src => src.Language)
                .Map(dest => dest.NumberOfPages, src => src.NumberOfPages)
                .Map(dest => dest.RatingsAverage, src => src.RatingAverage)
                .Map(dest => dest.RatingsCount, src => src.RatingsCount)
                .Map(dest => dest.FirstSentence, src => src.FirstSentence != null && src.FirstSentence.Any() ? src.FirstSentence[0] : null)
                .Map(dest => dest.IsEbookAvailable, src => src.EbookAccess == "borrowable")
                .Map(dest => dest.Subjects, src => src.Subjects)
                .Map(dest => dest.TimePeriod, src => src.TimePeriod)
                .Map(dest => dest.AmazonIds, src => src.AmazonIds)
                .Compile();
        }

        private static string GetCoverUrl(OpenLibraryDoc doc)
        {
            if (doc.CoverId.HasValue)
                return $"https://covers.openlibrary.org/b/id/{doc.CoverId}-L.jpg";

            return null;
        }
    }
}
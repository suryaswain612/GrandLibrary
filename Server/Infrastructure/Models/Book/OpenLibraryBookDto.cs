namespace Models.Book
{
    using Mapster;

    using Domain.Entities;

    public class OpenLibraryBookDto : BaseDto<OpenLibraryBookDto, Book>, IMapFrom<Book>
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public List<string> AuthorKeys { get; set; }
        public string CoverUrl { get; set; }
        public int? PublishYear { get; set; }
        public List<string> ISBN { get; set; }
        public List<string> Languages { get; set; }
        public int? NumberOfPages { get; set; }
        public decimal? Rating { get; set; }
        public int? RatingsCount { get; set; }
        public string FirstSentence { get; set; }
        public bool IsEbookAvailable { get; set; }
        public List<string> Subjects { get; set; }
        public List<string> TimePeriod { get; set; }
        public List<string> DeweyDecimal { get; set; }
        public List<string> AmazonIds { get; set; }

        public override void Mapping(TypeAdapterConfig config)
        {
            base.Mapping(config);

            config.NewConfig<OpenLibraryDoc, OpenLibraryBookDto>()
                .Map(dest => dest.Id, src => src.Key.Replace("/works/", ""))
                .Map(dest => dest.Title, src => src.Title)
                .Map(dest => dest.Author, src => src.AuthorNames != null && src.AuthorNames.Any() ? src.AuthorNames[0] : null)
                .Map(dest => dest.AuthorKeys, src => src.AuthorKeys)
                .Map(dest => dest.CoverUrl, src => GetCoverUrl(src))
                .Map(dest => dest.PublishYear, src => src.FirstPublishYear)
                //.Map(dest => dest.ISBN, src => src.ISBN)
                .Map(dest => dest.Languages, src => src.Language)
                .Map(dest => dest.NumberOfPages, src => src.NumberOfPages)
                .Map(dest => dest.Rating, src => src.RatingAverage)
                .Map(dest => dest.RatingsCount, src => src.RatingsCount)
                .Map(dest => dest.FirstSentence, src => src.FirstSentence != null && src.FirstSentence.Any() ? src.FirstSentence[0] : null)
                .Map(dest => dest.IsEbookAvailable, src => src.EbookAccess == "borrowable")
                .Map(dest => dest.Subjects, src => src.Subjects)
                .Map(dest => dest.TimePeriod, src => src.TimePeriod)
                .Map(dest => dest.DeweyDecimal, src => src.DeweyDecimal)
                .Map(dest => dest.AmazonIds, src => src.AmazonIds)
                .Compile();
        }

        private static string GetCoverUrl(OpenLibraryDoc doc)
        {
            if (doc.CoverId.HasValue)
                return $"https://covers.openlibrary.org/b/id/{doc.CoverId}-L.jpg";

            if (!string.IsNullOrEmpty(doc.CoverEditionKey))
                return $"https://covers.openlibrary.org/b/olid/{doc.CoverEditionKey}-L.jpg";

            return null;
        }
    }
}
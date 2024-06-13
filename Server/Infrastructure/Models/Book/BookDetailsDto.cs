namespace Models.Book
{
    using Mapster;

    using Newtonsoft.Json;

    using Domain.Entities;

    public class BookDetailsDto : BaseDto<BookDetailsDto, Book>, IMapFrom<Book>
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> CoverUrls { get; set; } = new();
        public List<string> Subjects { get; set; } = new();
        public List<string> Places { get; set; } = new();
        public List<string> TimePeriods { get; set; } = new();
        public List<AuthorInfo> Authors { get; set; } = new();
        public string FirstPublishDate { get; set; }
        public string FirstSentence { get; set; }
        public List<BookExcerpt> Excerpts { get; set; } = new();

        public override void Mapping(TypeAdapterConfig config)
        {
            base.Mapping(config);
            config.NewConfig<BookDetailsResponse, BookDetailsDto>()
                .Map(dest => dest.Id, src => src.Key.Replace("/works/", ""))
                .Map(dest => dest.Title, src => src.Title)
                .Map(dest => dest.Description, src => GetDescription(src.Description))
                .Map(dest => dest.CoverUrls, src => src.Covers.Select(c => GetCoverUrl(c)).ToList())
                .Map(dest => dest.Subjects, src => src.Subjects)
                .Map(dest => dest.Places, src => src.SubjectPlaces)
                .Map(dest => dest.TimePeriods, src => src.SubjectTimes)
                .Map(dest => dest.Authors, src => src.Authors.Select(a => a.Author).ToList())
                .Map(dest => dest.FirstPublishDate, src => src.FirstPublishDate)
                .Map(dest => dest.FirstSentence, src => GetDescription(src.FirstSentence))
                .Map(dest => dest.Excerpts, src => src.Excerpts.Select(e => new BookExcerpt
                {
                    Text = e.Text,
                    Comment = e.Comment,
                    AuthorKey = e.Author.Key
                }).ToList())
                .Compile();
        }

        private static string GetDescription(object description)
        {
            if (description == null) return null;
            if (description is string str) return str;
            try
            {
                var json = JsonConvert.SerializeObject(description);
                var descObj = JsonConvert.DeserializeAnonymousType(json, new { value = "" });
                return descObj?.value;
            }
            catch
            {
                return null;
            }
        }

        private static string GetCoverUrl(int coverId) 
        {
            return $"https://covers.openlibrary.org/b/id/{coverId}-L.jpg";
        }
    }
}

namespace Models.Book
{
    using System.Text.Json;

    using Mapster;

    public class BookDetailsDto : BaseDto<BookDetailsDto, BookDetailsResponse>, IMapFrom<BookDetailsResponse>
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

        public int? NumberOfPages { get; set; }
        public int? RatingsCount { get; set; }
        public int? RatingsAverage { get; set; }
        public List<string> Languages { get; set; } = new();
        public bool IsEbookAvailable { get; set; }
        public UserBookInteractionDto? UserInteraction { get; set; }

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
                .Map(dest => dest.Excerpts, src => src.Excerpts == null
                    ? new List<BookExcerpt>()
                    : src.Excerpts.Select(e => new BookExcerpt
                    {
                        Text = e.Text ?? string.Empty,
                        Comment = e.Comment ?? string.Empty,
                        AuthorKey = e.Author == null ? string.Empty : e.Author.Key ?? string.Empty
                    }).ToList())
                .Compile();
        }

        private static string GetDescription(object description)
        {
            if (description == null) return null;

            if (description is string str)
            {
                return IsJson(str) ? ExtractValueFromJson(str) : str;
            }

            try
            {
                var json = JsonSerializer.Serialize(description);
                if (!IsJson(json) && json is string) return json;

                return IsJson(json) ? ExtractValueFromJson(json) : json;

            }
            catch
            {
                return null;
            }
        }

        private static bool IsJson(string input)
        {
            input = input.Trim();
            return (input.StartsWith("{") && input.EndsWith("}")) ||
                   (input.StartsWith("[") && input.EndsWith("]"));
        }

        private static string ExtractValueFromJson(string json)
        {
            try
            {
                var descObj = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                return descObj?.GetValueOrDefault("value");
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
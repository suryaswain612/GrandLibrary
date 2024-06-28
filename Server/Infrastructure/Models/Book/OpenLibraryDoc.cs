namespace Models.Book
{
    using System.Text.Json.Serialization;

    public class OpenLibraryDoc
    {
        [JsonPropertyName("key")]
        public string Key { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("author_name")]
        public List<string> AuthorNames { get; set; } = new();

        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }

        [JsonPropertyName("cover_i")]
        public int? CoverId { get; set; }

        [JsonPropertyName("language")]
        public List<string> Language { get; set; } = new();

        [JsonPropertyName("number_of_pages_median")]
        public int? NumberOfPages { get; set; }

        [JsonPropertyName("ratings_average")]
        public decimal? RatingAverage { get; set; }

        [JsonPropertyName("ratings_count")]
        public int? RatingsCount { get; set; }

        [JsonPropertyName("first_sentence")]
        public List<string> FirstSentence { get; set; } = new();

        [JsonPropertyName("ebook_access")]
        public string EbookAccess { get; set; }

        [JsonPropertyName("subject")]
        public List<string> Subjects { get; set; } = new();

        [JsonPropertyName("time")]
        public List<string> TimePeriod { get; set; } = new();

        [JsonPropertyName("id_amazon")]
        public List<string> AmazonIds { get; set; } = new();
    }
}
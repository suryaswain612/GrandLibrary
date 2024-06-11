namespace Models.Book
{
    using Newtonsoft.Json;

    public class OpenLibraryDoc
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("author_name")]
        public List<string> AuthorNames { get; set; } = new();

        [JsonProperty("author_key")]
        public List<string> AuthorKeys { get; set; } = new();

        [JsonProperty("first_publish_year")]
        public int? FirstPublishYear { get; set; }

        [JsonProperty("cover_i")]
        public int? CoverId { get; set; }

        [JsonProperty("cover_edition_key")]
        public string CoverEditionKey { get; set; }

        //[JsonProperty("isbn")]
        //public List<string> ISBN { get; set; } = new();

        [JsonProperty("language")]
        public List<string> Language { get; set; } = new();

        [JsonProperty("number_of_pages_median")]
        public int? NumberOfPages { get; set; }

        [JsonProperty("ratings_average")]
        public decimal? RatingAverage { get; set; }

        [JsonProperty("ratings_count")]
        public int? RatingsCount { get; set; }

        [JsonProperty("first_sentence")]
        public List<string> FirstSentence { get; set; } = new();

        [JsonProperty("ebook_access")]
        public string EbookAccess { get; set; }

        [JsonProperty("subject")]
        public List<string> Subjects { get; set; } = new();

        [JsonProperty("time")]
        public List<string> TimePeriod { get; set; } = new();

        [JsonProperty("ddc")]
        public List<string> DeweyDecimal { get; set; } = new();

        [JsonProperty("id_amazon")]
        public List<string> AmazonIds { get; set; } = new();
    }
}
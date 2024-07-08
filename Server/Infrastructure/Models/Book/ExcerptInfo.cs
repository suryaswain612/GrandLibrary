namespace Models.Book
{
    using System.Text.Json.Serialization;

    public class ExcerptInfo
    {
        [JsonPropertyName("excerpt")]
        public string? Text { get; set; }

        [JsonPropertyName("comment")]
        public string? Comment { get; set; }

        [JsonPropertyName("author")]
        public AuthorInfo? Author { get; set; }
    }
}

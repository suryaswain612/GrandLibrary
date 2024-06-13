namespace Models.Book
{
    using Newtonsoft.Json;

    public class ExcerptInfo
    {
        [JsonProperty("excerpt")]
        public string Text { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("author")]
        public AuthorInfo Author { get; set; }
    }
}

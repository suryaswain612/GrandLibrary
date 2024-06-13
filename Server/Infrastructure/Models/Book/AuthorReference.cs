namespace Models.Book
{
    using Newtonsoft.Json;

    public class AuthorReference
    {
        [JsonProperty("author")]
        public AuthorInfo Author { get; set; }

        [JsonProperty("type")]
        public AuthorType Type { get; set; }
    }
}
namespace Models.Book
{
    using System.Text.Json.Serialization;

    public class AuthorReference
    {
        [JsonPropertyName("author")]
        public AuthorInfo Author { get; set; }
    }
}
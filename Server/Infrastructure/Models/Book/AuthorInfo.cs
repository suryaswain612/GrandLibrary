namespace Models.Book
{
    using System.Text.Json.Serialization;

    public class AuthorInfo
    {
        [JsonPropertyName("key")]
        public string? Key { get; set; }
    }
}
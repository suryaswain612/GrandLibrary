namespace Models.Book
{
    using System.Text.Json.Serialization;

    public class SubjectInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}
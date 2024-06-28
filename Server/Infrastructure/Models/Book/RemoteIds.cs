namespace Models.Book
{
    using System.Text.Json.Serialization;

    public class RemoteIds
    {
        [JsonPropertyName("wikidata")]
        public string Wikidata { get; set; }

        [JsonPropertyName("viaf")]
        public string Viaf { get; set; }

        [JsonPropertyName("isni")]
        public string Isni { get; set; }
    }
}
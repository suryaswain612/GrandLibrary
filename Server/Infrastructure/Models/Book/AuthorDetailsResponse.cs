namespace Models.Book
{
    using System.Text.Json.Serialization;

    public class AuthorDetailsResponse
    {
        [JsonPropertyName("key")]
        public string Key { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("birth_date")]
        public string BirthDate { get; set; }

        [JsonPropertyName("death_date")]
        public string DeathDate { get; set; }

        [JsonPropertyName("bio")]
        public object Biography { get; set; }

        [JsonPropertyName("photos")]
        public List<int> Photos { get; set; } = new();

        [JsonPropertyName("remote_ids")]
        public RemoteIds RemoteIds { get; set; }

        [JsonPropertyName("wikipedia")]
        public string Wikipedia { get; set; }
    }
}

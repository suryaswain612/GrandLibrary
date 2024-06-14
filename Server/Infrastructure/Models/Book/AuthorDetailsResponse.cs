namespace Models.Book
{
    using Newtonsoft.Json;

    public class AuthorDetailsResponse
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("birth_date")]
        public string BirthDate { get; set; }

        [JsonProperty("death_date")]
        public string DeathDate { get; set; }

        [JsonProperty("bio")]
        public object Biography { get; set; }

        [JsonProperty("photos")]
        public List<int> Photos { get; set; } = new();

        [JsonProperty("remote_ids")]
        public RemoteIds RemoteIds { get; set; }

        [JsonProperty("wikipedia")]
        public string Wikipedia { get; set; }
    }
}

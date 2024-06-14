namespace Models.Book
{
    using Newtonsoft.Json;
    public class RemoteIds
    {
        [JsonProperty("wikidata")]
        public string Wikidata { get; set; }

        [JsonProperty("viaf")]
        public string Viaf { get; set; }

        [JsonProperty("isni")]
        public string Isni { get; set; }
    }
}
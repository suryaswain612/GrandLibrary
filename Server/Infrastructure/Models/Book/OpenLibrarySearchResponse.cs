namespace Models.Book
{
    using Newtonsoft.Json;

    public class OpenLibrarySearchResponse
    {
        [JsonProperty("numFound")]
        public int NumFound { get; set; }

        [JsonProperty("start")]
        public int Start { get; set; }

        [JsonProperty("docs")]
        public List<OpenLibraryDoc> Docs { get; set; } = new();
    }
}

namespace Models.Book
{
    using Newtonsoft.Json;

    public class SubjectInfo
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("top_subjects")]
        public List<string> TopSubjects { get; set; } = new();
    }
}
namespace Models.Book
{
    using Newtonsoft.Json;

    public class SubjectResponse
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("work_count")]
        public int WorkCount { get; set; }

        [JsonProperty("works")]
        public List<OpenLibraryDoc> Works { get; set; } = new();

        [JsonProperty("subjects")]
        public List<SubjectInfo> Subjects { get; set; } = new();
    }
}
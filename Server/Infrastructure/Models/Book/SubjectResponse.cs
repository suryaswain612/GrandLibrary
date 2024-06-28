namespace Models.Book
{
    using System.Text.Json.Serialization;

    public class SubjectResponse
    {
        [JsonPropertyName("key")]
        public string Key { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("work_count")]
        public int WorkCount { get; set; }

        [JsonPropertyName("works")]
        public List<OpenLibraryDoc> Works { get; set; } = new();

        [JsonPropertyName("subjects")]
        public List<SubjectInfo> Subjects { get; set; } = new();
    }
}
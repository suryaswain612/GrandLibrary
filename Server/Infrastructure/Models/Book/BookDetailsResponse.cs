namespace Models.Book
{
    using System.Text.Json.Serialization;

    public class BookDetailsResponse
    {
        [JsonPropertyName("key")]
        public string Key { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("description")]
        public object Description { get; set; }

        [JsonPropertyName("covers")]
        public List<int> Covers { get; set; } = new();

        [JsonPropertyName("subjects")]
        public List<string> Subjects { get; set; } = new();

        [JsonPropertyName("subject_places")]
        public List<string> SubjectPlaces { get; set; } = new();

        [JsonPropertyName("subject_times")]
        public List<string> SubjectTimes { get; set; } = new();

        [JsonPropertyName("authors")]
        public List<AuthorReference> Authors { get; set; } = new();

        [JsonPropertyName("first_publish_date")]
        public string FirstPublishDate { get; set; }

        [JsonPropertyName("excerpts")]
        public List<ExcerptInfo>? Excerpts { get; set; } = new();

        [JsonPropertyName("first_sentence")]
        public object FirstSentence { get; set; }
    }
}

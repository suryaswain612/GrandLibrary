namespace Models.Book
{
    using Newtonsoft.Json;

    public class BookDetailsResponse
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public object Description { get; set; }

        [JsonProperty("covers")]
        public List<int> Covers { get; set; } = new();

        [JsonProperty("subjects")]
        public List<string> Subjects { get; set; } = new();

        [JsonProperty("subject_places")]
        public List<string> SubjectPlaces { get; set; } = new();

        [JsonProperty("subject_times")]
        public List<string> SubjectTimes { get; set; } = new();

        [JsonProperty("authors")]
        public List<AuthorReference> Authors { get; set; } = new();

        [JsonProperty("first_publish_date")]
        public string FirstPublishDate { get; set; }

        [JsonProperty("excerpts")]
        public List<ExcerptInfo> Excerpts { get; set; } = new();

        [JsonProperty("first_sentence")]
        public object FirstSentence { get; set; }
    }
}

namespace Models.Book
{
    using Newtonsoft.Json;

    public class AuthorInfo
    {
        [JsonProperty("key")]
        public string Key { get; set; }
    }
}
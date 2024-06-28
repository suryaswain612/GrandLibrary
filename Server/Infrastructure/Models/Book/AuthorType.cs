namespace Models.Book
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(SafeEnumConverter<AuthorType>))]
    public enum AuthorType
    {
        Author,
        Contributor,
        Editor,
        Translator
    }
}
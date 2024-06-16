namespace Application.Interfaces
{
    public interface IKeyGeneratorService
    {
        string GenerateKey(string category, string identifier);
        string GenerateHashKey(string category, string field);
        string GetRelativeKey(string fullKey);
    }
}
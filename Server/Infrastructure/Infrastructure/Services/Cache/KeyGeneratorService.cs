namespace Infrastructure.Services.Cache
{
    using Application.Interfaces;

    public class KeyGeneratorService : IKeyGeneratorService
    {
        private readonly string _instancePrefix;

        public KeyGeneratorService(string instancePrefix)
        {
            _instancePrefix = instancePrefix;
        }

        public string GenerateKey(string category, string identifier)
        {
            if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(identifier))
                throw new ArgumentException("Category and Identifier cannot be null or empty.");

            return $"{_instancePrefix}:{category}:{identifier}";
        }

        public string GenerateHashKey(string category, string field)
        {
            if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(field))
                throw new ArgumentException("Category and Field cannot be null or empty.");

            return $"{_instancePrefix}:{category}:{field}";
        }

        public string GetRelativeKey(string fullKey)
        {
            return fullKey.Replace(_instancePrefix + ":", "");
        }
    }
}
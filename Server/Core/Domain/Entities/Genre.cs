namespace Domain.Entities
{
    public class Genre : BaseAuditableEntity
    {
        public string Name { get; private set; }
    }
}
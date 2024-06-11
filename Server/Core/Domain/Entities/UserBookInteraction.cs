namespace Domain.Entities
{
    public class UserBookInteraction : BaseAuditableEntity
    {
        public string UserId { get; private set; }
        public string BookId { get; private set; }
        public bool IsLiked { get; private set; }
        public bool IsWatchlisted { get; private set; }
        public int? Rating { get; private set; }

        public User User { get; private set; }
        public Book Book { get; private set; }

        private UserBookInteraction() { } // For EF Core

        public UserBookInteraction(string userId, string bookId)
        {
            UserId = userId;
            BookId = bookId;
        }

        public void UpdateInteraction(bool? isLiked = null, bool? isWatchlisted = null, int? rating = null)
        {
            if (isLiked.HasValue) IsLiked = isLiked.Value;
            if (isWatchlisted.HasValue) IsWatchlisted = isWatchlisted.Value;
            if (rating.HasValue) Rating = rating.Value;
        }
    }
}
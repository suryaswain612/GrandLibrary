namespace Domain
{
    using Domain.Entities;

    public class UserInteractionUpdatedEvent : BaseEvent
    {
        public string UserId { get; }
        public string BookId { get; }

        public UserInteractionUpdatedEvent(string userId, string bookId)
        {
            UserId = userId;
            BookId = bookId;
        }
    }
}
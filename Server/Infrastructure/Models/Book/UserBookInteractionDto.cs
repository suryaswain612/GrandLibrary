namespace Models.Book
{
    using Domain.Entities;

    using Mapster;

    public class UserBookInteractionDto : BaseDto<UserBookInteractionDto, UserBookInteraction>, IMapFrom<UserBookInteraction>
    {
        public string UserId { get; set; }
        public string BookId { get; set; }
        public bool IsLiked { get; set; }
        public bool IsWatchlisted { get; set; }
        public int? Rating { get; set; }
    }
}
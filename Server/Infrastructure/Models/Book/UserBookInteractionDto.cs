namespace Models.Book
{
    using Mapster;

    using Domain.Entities;

    public class UserBookInteractionDto : BaseDto<UserBookInteractionDto, UserBookInteraction>, IMapFrom<UserBookInteraction>
    {
        public string UserId { get; set; }
        public string BookId { get; set; }
        public bool IsLiked { get; set; }
        public bool IsWatchlisted { get; set; }
        public int? Rating { get; set; }

        public override void CustomizeMapping(TypeAdapterConfig config)
        {
            config.ForType<UserBookInteraction, UserBookInteractionDto>()
                .Map(dest => dest.UserId, src => src.UserId)
                .Map(dest => dest.BookId, src => src.BookId)
                .Map(dest => dest.IsLiked, src => src.IsLiked)
                .Map(dest => dest.IsWatchlisted, src => src.IsWatchlisted)
                .Map(dest => dest.Rating, src => src.Rating);

            config.ForType<UserBookInteractionDto, UserBookInteraction>()
                .ConstructUsing(src => new UserBookInteraction(src.UserId, src.BookId))
                .AfterMapping((src, dest) => dest.UpdateInteraction(src.IsLiked, src.IsWatchlisted, src.Rating));
        }
    }
}
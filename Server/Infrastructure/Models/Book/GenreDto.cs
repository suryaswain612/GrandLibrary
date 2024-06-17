namespace Models.Book
{
    using Domain.Entities;

    using Mapster;
    public class GenreDto : BaseDto<GenreDto, Genre>, IMapFrom<Genre>
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
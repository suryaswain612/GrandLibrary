namespace Models.Book
{
    using Domain.Entities;

    using Mapster;

    public class GenreDto : BaseDto<GenreDto, Genre>, IMapFrom<SubjectInfo>
    {
        public string Id { get; set; }
        public string Name { get; set; }

        public void Mapping(TypeAdapterConfig config)
        {
            config.NewConfig<SubjectInfo, GenreDto>()
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.Id, _ => Guid.NewGuid().ToString());
        }
    }
}
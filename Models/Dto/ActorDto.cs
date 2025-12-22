namespace SakilaMvc.Models.Dto
{
    public class ActorDto
    {
        public string ActorName { get; set; }
        public ICollection<ActorDto> ThemSelf { set; get; }
    }
}

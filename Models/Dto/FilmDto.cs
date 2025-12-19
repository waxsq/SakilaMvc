namespace SakilaMvc.Models.Dto
{
    public class FilmDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public short? ReleaseYear { get; set; }
        public byte RentalDuration { get; set; }
        public decimal RentalRate { get; set; }

        public string? CategoryName { get; set; }

        public string SameTitle { get; set; }
    }
}

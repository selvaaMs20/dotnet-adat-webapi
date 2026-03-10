namespace ADAT.Application.APIModels
{
    public class UpdateEngApOeRequestDto
    {
        public int Id { get; set; }
        public int? Nature { get; set; }
        public string? Timing { get; set; }
        public string? Extent { get; set; }
        public string? UserId { get; set; }
    }
}

namespace ADAT.Application.APIModels
{
    public class EngApOeResponseDto
    {
        public int Id { get; set; }
        public string? OeId { get; set; }
        public string? OeDescription { get; set; }
        public string? ControlId { get; set; }
        public string? ControlDescription { get; set; }
        public int? Status { get; set; }
    }
    public class EngOeResponseDto
    {
        public int Id { get; set; }
        public string? OeId { get; set; }
        public string? OeDescription { get; set; }
        public string? ControlId { get; set; }
        public string? ControlDescription { get; set; }
        public int? Status { get; set; }
    }
}

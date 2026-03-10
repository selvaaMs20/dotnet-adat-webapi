namespace ADAT.Application.APIModels
{
    public class UpdateEngSTRequestDto
    {
        public int Id { get; set; }
        public bool? Conclusion { get; set; }
        public string? Attachment { get; set; }
        public string UserId { get; set; }
        public int? AdditionalFactor { get; set; }
    }
}

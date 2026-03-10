namespace ADAT.Application.APIModels
{
    public class UpdateEngOEResponseDto
    {
        public int Id { get; set; }

        public int? Status { get; set; }

        public bool? Conclusion { get; set; }

        public string? Oedescription { get; set; }

        public string? Attachment { get; set; }
    }
}

namespace ADAT.Application.APIModels
{
    public class UpdateEngOERequestDto
    {
        public int Id { get; set; }
        public string userId { get; set; }
        public bool? Conclusion { get; set; }
        public string? attachment { get;set; }
    }

}

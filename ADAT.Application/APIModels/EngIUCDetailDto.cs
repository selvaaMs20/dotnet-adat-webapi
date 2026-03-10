namespace ADAT.Application.APIModels
{
    public class EngIUCDetailDto
    {
        public string iucId { get; set; }
        public string iucDescription { get; set; }
        public string? iucSource { get; set; }
        public int? status { get; set; }
        public bool isEditable { get; set; }
    }
}

namespace ADAT.Application.APIModels
{
    public class MasterServiceDto
    {
        public int Id { get; set; }

        public string? ServiceName { get; set; }

        public string? Description { get; set; }

        public int? DisplayOrder { get; set; }
    }
}

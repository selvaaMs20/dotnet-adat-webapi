namespace ADAT.Application.APIModels
{
    public class MasterQueryDto
    {
        public int Id { get; set; }

        public string? QueryId { get; set; }

        public int? QueryCategoryId { get; set; }

        public string? QueryDescription { get; set; }

        public bool IsDefaulted { get; set; }
        public bool Answer { get; set; }
    }
}

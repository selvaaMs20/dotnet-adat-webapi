namespace ADAT.Application.APIModels
{
    public class MasterRiskStepStatusDto
    {
        public int Id { get; set; }

        public string? Status { get; set; }

        public string? StatusDescription { get; set; }

        public int? Order { get; set; }
    }
}

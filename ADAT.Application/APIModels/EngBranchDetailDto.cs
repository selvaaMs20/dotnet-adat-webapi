namespace ADAT.Application.APIModels
{
    public class EngBranchDetailDto
    {
        public int Id { get; set; }

        public int? AuditFirmClientDetailsId { get; set; }

        public int? EngagementDetailsId { get; set; }

        public string? BranchLocation { get; set; }

        public string? EngagementCode { get; set; }
        public int? BranchId { get; set; }

        public string? BranchCode { get; set; }

        public int? BranchType { get; set; }
        public bool? IsDelete { get; set; }
    }

}

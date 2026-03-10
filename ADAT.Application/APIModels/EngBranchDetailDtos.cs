namespace ADAT.Application.APIModels
{
    public class EngBranchDetailDtos
    {
        public int? AuditFirmClientDetailsId { get; set; }
        public int? EngagementDetailsId { get; set; }
        public List<EngBranchDetailDto>? engagementBranchDetailDtos { get; set; }
        public List<int>? IdToRemove { get; set; }
        public bool? IsSubmit { get; set; }
    }
}

namespace ADAT.Application.APIModels
{
    public class EngagementAfDocAllocationList
    {
        public int Id { get; set; }

        public int? PackId { get; set; }

        public int? EngagementDetailsId { get; set; }

        public string? SectionCode { get; set; }

        public int? EngAfSectionConfigId { get; set; }

        public string? DocumentCode { get; set; }

        public string? UserId { get; set; }

        public int? UserRights { get; set; }

        public int? EngagementRoleId { get; set; }

        public int? EngAfSectionDetailConfigId { get; set; }
        public int? Status { get; set; }
    }
}

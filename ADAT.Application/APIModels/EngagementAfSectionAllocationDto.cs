namespace ADAT.Application.APIModels
{
    public class EngagementAfSectionAllocationDto
    {
        public int id { get; set; }

        public int? engagementDetailsId { get; set; }

        public string? engagementCode { get; set; }

        public int? engAfsectionConfigId { get; set; }

        public int? engagementRoleId { get; set; }

        public string? userId { get; set; }
        public string? userName { get; set; }
        public int? status { get; set; }
    }
}

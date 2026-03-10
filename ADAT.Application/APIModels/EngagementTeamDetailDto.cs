namespace ADAT.Application.APIModels
{
    public class EngagementTeamDetailDto
    {
        public int Id { get; set; }

        public int? EngagementDesignationId { get; set; }

        public int? EngagementDetailsId { get; set; }

        public string? UserMailId { get; set; }

        public string? EngagementCode { get; set; }

        public string? UserName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EngagementRole { get; set; }
        public string? Privilege { get; set; }
        public int? Status { get; set; }
    }
}

namespace ADAT.Application.APIModels
{
    public partial class NetworkFirmTrialInfoDto
    {
        public int Id { get; set; }

        public int? NetworkFirmOnboardingId { get; set; }

        public string? BeforeSnapshot { get; set; }

        public string? AfterSnapshot { get; set; }

        public int UserId { get; set; }

        public DateTime? TimeStamp { get; set; }

        public string? UserName { get; set;}
    }
}

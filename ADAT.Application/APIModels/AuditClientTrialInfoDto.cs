namespace ADAT.Application.APIModels
{
    public class AuditClientTrialInfoDto
    {
        public int Id { get; set; }

        public int AuditClientOnboardingId { get; set; }

        public string BeforeSnapshot { get; set; } = null!;

        public string AfterSnapshot { get; set; } = null!;

        public int UserId { get; set; }

        public DateTime TimeStamp { get; set; }

        public string UserName { get; set; }
    }
}

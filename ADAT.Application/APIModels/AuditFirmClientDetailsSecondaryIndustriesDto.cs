namespace ADAT.Application.APIModels
{
    public class AuditFirmClientDetailsSecondaryIndustriesDto
    {
        public int Id { get; set; }

        public int AuditFirmClientDetailsId { get; set; }

        public int ClientCode { get; set; } 

        public int ClientVersionNo { get; set; } 

        public int SecIndustryId { get; set; }

        public string? SecName { get; set; }
    }
}

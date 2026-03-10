namespace ADAT.Application.APIModels
{
    public class GetEngResponseDto
    {
        public string engCode { get; set; }
        public string clientCode { get; set; }
        public string clientName { get; set; }
        public int clientId { get; set; }
        public DateTime? onBoardedOn { get; set; }
        public string engType { get; set; }
        public int? engStatus { get; set; }
        public DateTime? auditReportDate { get; set; }
        public DateTime? periodEnd { get; set; }
        public int engagementDetailId { get; set; }
        public List<EngagementPartnerResponseDto> engagementPartnerResponse { get; set;}

        
    }


}

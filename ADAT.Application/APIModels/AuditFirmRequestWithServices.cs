namespace ADAT.Application.APIModels
{
    public class AuditFirmRequestWithServices
    {
        public List<AuditFirmRequestDto> AuditFirmRequestDto { get; set; }
        public List<AuditFirmServiceDto> AuditFirmServiceDto { get; set; }
        public List<AuditFirmRequestApprovalDto> AuditFirmRequestApprovalDtos { get; set; }
    }
}

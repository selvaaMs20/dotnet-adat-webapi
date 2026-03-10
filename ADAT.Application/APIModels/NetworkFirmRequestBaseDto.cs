using ADATAuditProcessApp.DBModels;

namespace ADAT.Application.APIModels
{
    public class NetworkFirmRequestBaseDto
    {
        public NetworkFirmRequestDto networkFirmRequestDto { get; set; }       
        public List<MemberAuditFirmDetailDto>? MemberAuditFirmDetailDtos { get; set; }
        public List<NetworkFirmRequestApprovalDto>? networkFirmRequestApprovalDto { get; set; }
        public List<FirmUserRequestDto>? firmUserRequestDtos { get; set; }
        public EmailNotificationDto? emailNotificationDtos { get; set; }
    }

    public class NetworkFirmRequestBaseTempDto
    {
        public List<NetworkFirmRequestDto> networkFirmRequestDtos { get; set; }
        public List<MemberAuditFirmDetailDto> MemberAuditFirmDetailDtos { get; set; }
        public List<NetworkFirmRequestApprovalDto> networkFirmRequestApprovalDto { get; set; }
        public List<EmailNotificationDto> emailNotificationDtos { get; set; }
    }


}

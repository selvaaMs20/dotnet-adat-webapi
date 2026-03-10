namespace ADAT.Application.APIModels
{
    public class NetworkFirmRequestWithOtherDetails
    {
        public List<NetworkFirmRequestDto> networkFirmRequestDtos { get; set; }
        public List<NetworkFirmRequestApprovalDto> networkFirmRequestApprovalDtos { get; set; }
        public List<MemberAuditFirmDetailDto> memberAuditFirmDetailDtos { get; set; }
        public List<FirmUserRequestDto> firmUserRequestDtos { get; set; }
    }
}

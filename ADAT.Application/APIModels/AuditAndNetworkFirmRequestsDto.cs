namespace ADAT.Application.APIModels
{
    public class AuditAndNetworkFirmRequestsDto
    {
        public List<AuditFirmRequestDto> AuditFirmRequestDtos { get; set; }
        public List<NetworkFirmRequestDtoWithUserDetails> NetworkFirmRequestDtos { get; set; }

        public List<AuditFirmDetailDto> AuditFirmDetailResponseDtos { get; set; }
    }
}

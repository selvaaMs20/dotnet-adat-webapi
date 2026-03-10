namespace ADAT.Application.APIModels
{
    public class AuditAndNetworkFirmDetailsAfterApproval
    {
        public List<AuditFirmDetailsWithService> AuditFirmDetails { get; set; }

        public List<NetworkFirmRequestDto> NetworkFirmRequests { get; set; }

    }
}

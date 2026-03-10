using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;

namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface INetworkRepository
    {
        public List<NetworkFirmRequestBaseDto> GetAllNetworkFirmRequest();
        public APIResponseDTO<NetworkFirmRequestBaseDto> GetNetworkFirmRequestByUrlId(string urlId);
        public APIResponseDTO<FirmResponse> CreateNetworkFirmRequest(NetworkFirmRequestBaseDto networkFirmRequestBaseDto);
        public APIResponseDTO<FirmResponse> UpdateNetworkFirmRequest(NetworkFirmRequestBaseDto networkFirmRequestBaseDto);
        public APIResponseDTO<string> CreateNetworkFirmRequestApproval(NetworkFirmRequestApprovalDtoWithEmailNotificationDto networkFirmRequestApprovalDtoWithEmailNotificationDto);
        public string UpdateNetworkFirmRequestApproval(NetworkFirmRequestApprovalDtoWithEmailNotificationDto networkFirmRequestApprovalDtoWithEmailNotificationDto);

        public APIResponseDTO<NetworkFirmRequestWithOtherDetails> GetNetworkFirmRequestByNetworkFirmRegistrationNumber(string networkFirmRegistrationNumber);
        public APIResponseDTO<NetworkFirmRequestWithOtherDetails> GetNetworkFirmRequestById(int id);
        public APIResponseDTO<NetworkFirmRequestWithOtherDetails> GetNetworkFirmRequestByStatusId(int statusId);
        public NetworkFirmRequestWithOtherDetails GetNetworkFirmRequestByCreatedUserId(string createdUserId);
        public NetworkFirmRequestWithOtherDetails GetNetworkFirmRequestByCreatedUserIdAndStatusId(string createdUserId,int statusId);

        //public NetworkFirmRequestWithOtherDetails GetNetworkFirmApprovalByNetworkFirmRegistrationNumber(string networkFirmRegistrationNumber);
        public List<NetworkFirmRequestApprovalDto> GetNetworkFirmApprovalByNetworkId(int NetworkId);


        public string CreateMemberAuditFirmDetails(MemberAuditFirmDetailDto memberAuditFirmDetailDto);
        public string UpdateMemberAuditFirmDetails(MemberAuditFirmDetailDto memberAuditFirmDetailDto);
        public List<MemberAuditFirmDetailDto> GetMemberAuditFirmDetailsByNetworkRegisterNo(string networkFirmRegistrationNumber);
        public List<NetworkFirmRequest> GetAllNetworkRequests();
    }
}

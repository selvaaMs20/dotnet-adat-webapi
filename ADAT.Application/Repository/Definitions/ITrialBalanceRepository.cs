using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;

namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface ITrialBalanceRepository
    {
        public APIResponseDTO<List<EngagementBranchDetail>> GetAllEngBranchDetails(int clientDetailId, string engCode);
        public APIResponseDTO<List<EngagementBranchDetailResponseDto>> UpsertEngBranchDetails(EngBranchDetailDtos engagementBranchDetail);
        public APIResponseDTO<List<TBProcessResponseDto>> GetTBProcessDetails(string engCode);
        public APIResponseDTO<List<TBProcessResponseDto>> GetBranchDetailsByConsolidateType(string engCode, string consolidateType);
        public APIResponseDTO<string> TBStatusUpdate(TBStatusUpdateDto statusUpdateRequest);
        public APIResponseDTO<TBConsolidtaionResponseDto> TBConsolidation(TBConsolidtaionDto consolidationRequest);
        public APIResponseDTO<string> TBFileMovement(TBFileMovementRequestDto tbFileMovement);
    }
}

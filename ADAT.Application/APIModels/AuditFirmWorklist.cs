using ADAT.Application.APIModels.UserOnboarding;

namespace ADAT.Application.APIModels
{
    public class AuditFirmWorklist
    {
        public List<UserRequestWorkListDto>? userOnboarding { get; set; }

        public List<AuditFirmClientDetailDto>? clientOnboarding { get; set; }

        public List<EngagementDetailsDto>? engagementOnboarding { get; set; }

        public List<PlanChangeRequestsDto>? userChangRequest { get; set; }
        public List<UserOffBoardedDto>? userOffBoardedDtos { get; set; }
        public List<AuditFirmDetailDto>? auditFirmDetailDtos { get; set; }
    }
}

using ADAT.Domain.DBModels;
using Microsoft.OpenApi.Any;

namespace ADAT.Application.APIModels
{
    public class EngagementAFSectionConfigDto
    {
        public int Id { get; set; }

        public bool? MaterialSignificanceFlg { get; set; }

        public bool? QualitativeSignificanceFlg { get; set; }

        public bool? ControlRelianceFlg { get; set; }

        public string? PreliminaryAmount { get; set; }

        public bool? SubTestFlg { get; set; }

        public string? AggregatesMaterialityRemarks { get; set; }

        public int EngagementDetailsId { get; set; }

        public string? EngagementFileId { get; set; }

        public int? AfBasePackSectionConfigId { get; set; }

        public bool? TbinclusionFlg { get; set; }

        public bool? InscopeFlg { get; set; }

        public string? SectionCode { get; set; }

        public string? SectionName { get; set; }

        public string? PrimaryChapterNo { get; set; }

        public string? SecondaryChapterNo { get; set; }

        public string? SectionCategory { get; set; }

        public string? SectionType { get; set; }

        public bool? ItctrlsApplicableFlg { get; set; }

        public bool? TbUi { get; set; }

        public bool? MaterialUi { get; set; }

        public bool? QualUi { get; set; }

        public bool? CtrlRelUi { get; set; }

        public bool? InScopeUi { get; set; }

        public int? PackId { get; set; }

        public string? RuleId { get; set; }

        public string? AuditInScope { get; set; }

        public int? UserRights { get; set; }
        public bool? RemFlg { get; set; }
        public bool? ResFlg { get; set; }
        public bool? IsUcCompleted { get; set; }
        public List<EngagementAFSectionDetailConfigDto>? subsectionDetails { get; set; }

        public EngagemenSectionAllocationDtos? SectionAllocationDtos { get; set; }

        public List<MasterAfConSectionExclusionConfig>? ExcludedSubsectionDetails { get; set; }

    }
}

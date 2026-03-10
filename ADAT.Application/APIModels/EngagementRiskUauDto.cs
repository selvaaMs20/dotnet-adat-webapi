using ADAT.Domain.DBModels;

namespace ADAT.Application.APIModels
{
    public class EngagementRiskUauDto
    {
        public int Id { get; set; }
        public string AppId { get; set; } = null!;

        public string? AppDb { get; set; } = null!;

        public string? AppDbdescription { get; set; } = null!;

        public string? Dbdetail { get; set; } = null!;

        public string? Osdetail { get; set; } = null!;

        public string? AuthMechanism { get; set; } = null!;

        public string? Nature { get; set; } = null!;

        public string? SourceCode { get; set; } = null!;

        public string? Dclocation { get; set; } = null!;

        public string? Cloudvendor { get; set; } = null!;

        public bool? IsReportAvailable { get; set; }

        public bool? IsSystemApp { get; set; }

        public string? AppInterfaceDetails { get; set; } = null!;

        public bool? IsNewDeployment { get; set; }

        public string EngCode { get; set; } = null!;

        public string Status { get; set; } = null!;

        public string CreatedUserId { get; set; } = null!;

        public DateTime? CreatedTimestamp { get; set; }

        public string? LastModifiedUserId { get; set; } = null!;
        public DateTime? LastModifiedTimestamp { get; set; }
        public string? HostingDetail { get; set; } = null!;
        public EngagementItprElementDtoList? EngagementItprelements { get; set; }
        // public int? TotalStatus { get; set; } = null!;
    }

    public class EngagementItprElementDtoList
    {
        public List<EngagementItprElementDto>? engagementITPRDetailDtos { get; set; }
        public List<int>? IdToRemove { get; set; }
    }

    public class EngagementRiskUauResponseDto
    {

        public int? Id { get; set; }
        public string AppId { get; set; } = null!;

        public string? AppDb { get; set; } = null!;

        public string? AppDbdescription { get; set; } = null!;

        public string? Dbdetail { get; set; } = null!;

        public string? Osdetail { get; set; } = null!;

        public string? AuthMechanism { get; set; } = null!;

        public string? Nature { get; set; } = null!;

        public string? SourceCode { get; set; } = null!;

        public string? Dclocation { get; set; } = null!;

        public string? Cloudvendor { get; set; } = null!;

        public bool? IsReportAvailable { get; set; }

        public bool? IsSystemApp { get; set; }

        public string? AppInterfaceDetails { get; set; } = null!;

        public bool? IsNewDeployment { get; set; }

        public string EngCode { get; set; } = null!;

        public string Status { get; set; } = null!;

        public string CreatedUserId { get; set; } = null!;

        public DateTime? CreatedTimestamp { get; set; }

        public string LastModifiedUserId { get; set; } = null!;
        public DateTime? LastModifiedTimestamp { get; set; }
        public string? HostingDetail { get; set; } = null!;

        public List<EngagementItprElementDto>? engagementITPRDetailDtos { get; set; }


    }

    public class EngagementRiskUauResponseDtos : ErrorResponse
    {
        public List<EngagementRiskUauResponseDto>? EngagementRiskUauDto { get; set; }
        public EngagementRiskUauResponseDto? engagementRiskUauResponse { get; set; }
        public int? TotalStatus { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public bool canEditReview { get; set; }
        public int roleId { get; set; }
        public bool IsLastReviewer { get; set; }
    }

    public class EngagementRiskIKFAResponseDtos : ErrorResponse
    {
        public IKFAResponseDto? IKFAResponseDto { get; set; }
        public List<IKFAResponseDto>? IKFAResponseList { get; set; }
        public int? TotalStatus { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public bool canEditReview { get; set; }
        public int roleId { get; set; }
        public bool IsLastReviewer { get; set; }
    }

    public class EngagementRiskRAITResponseDtos : ErrorResponse
    {
        public EngagementRaitDto? EngagementRaitDto { get; set; }
        public List<EngagementRaitDto>? EngagementRaitDtolist { get; set; }
        public int? TotalStatus { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public bool canEditReview { get; set; }
        public int roleId { get; set; }
        public bool IsLastReviewer { get; set; }
    }

    public class ImpactedAccountBalanceDto
    {
        public int? Id { get; set; }
        public int? EngagementDetailsId { get; set; }
        public string? SectionCode { get; set; }
        public string? SectionName { get; set;}
    }

    public class EngagementITRiskProcessResponseDtos: ErrorResponse
    {
        public List<EngagementRiskUauResponseDto>? EngagementRiskUauDto { get; set; }
        public List<IKFAResponseDto>? IKFAResponseList { get; set; }
        public List<EngagementRaitDto>? EngagementRaitDtolist { get; set; }
        public int? TotalStatus { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public bool canEditReview { get; set; }
        public int roleId { get; set; }
        public bool IsLastReviewer { get; set; }
    }
}

namespace ADAT.Application.APIModels
{
    public class EngUabUpResponseDto
    {
        public int Id { get; set; }

        public string? EngCode { get; set; }

        public string ItemId { get; set; } = null!;

        public string ItemName { get; set; } = null!;

        public string ItemCategory { get; set; } = null!;

        public string UIId { get; set; }

        public string? QuestionId { get; set; }

        public string? QuestionName { get; set; }

        public string? ProcessId { get; set; }
        public string? ProcessName { get; set; }

        public List<ProcessDto> EngProcessDetailResponseDtos { get; set; }
        public List<QuestionDto> EngQuestionDetailResponseDtos { get; set; }

        public int? Status { get; set; }

        public string? Response { get; set; }

        public string? Orgin { get; set; }

        public string? QuestionCategory { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimestamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimestamp { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime? LastApprovalTimestamp { get; set; }
        public List<EngagementRiskDetailResponseDto> engagementFsRiskDtos { get; set; }
        public string? Attachments { get; set; }
    }
}

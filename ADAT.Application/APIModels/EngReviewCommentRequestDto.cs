namespace ADAT.Application.APIModels
{
    public class EngReviewCommentRequestDto 
    {
        public int Id { get; set; }

        public int? RiskStepId { get; set; }

        public string? ParentId { get; set; } // QuestionID,ProcessID,RiskID

        public string? RiskStepCategory { get; set; }

        public string  CreatedUserId { get; set; }

        public DateTime CreatedTimeStamp { get; set; }

        public string ModifiedUserId { get; set; }
        public string? UserName { get; set; }

        public int? Status { get; set; }

        public string? ReviewDescription { get; set; }

        public bool IsDeleted { get; set; }

        public string? EngCode { get; set; }
        public DateTime LastModifiedTimestamp { get; set; }

        public string? ReviewCommentId { get; set; }
        public List<EngReviewCommentResponseDto> engReviewCommentResponses { get; set; }

        public int LastRoleId { get; set; }
        public string? ItemId { get; set; }
        public string? ItemCategory { get; set; }
    }
}

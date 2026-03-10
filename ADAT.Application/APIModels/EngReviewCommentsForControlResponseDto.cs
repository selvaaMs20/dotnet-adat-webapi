namespace ADAT.Application.APIModels
{
    public class EngReviewCommentsForControlResponseDto : UserPermissionDto
    {

        public string MainModuleKey { get; set; }
        public string? MainModuleName { get; set; }
        public string SubModuleKey { get; set; }
        public string? SubModuleName { get; set; }
        public List<EngReviewCommentMainModule> EngReviewCommentMainModuleDtos { get; set; }
        public List<EngReviewCommentSubModuleDto>? EngReviewCommentSubModuleDtos { get; set; }

    }
    public class EngReviewCommentMainModule
    {
        public int MainModuleRiskStepId { get; set; }
        public string MainModuleId { get; set; }
        public List<EngReviewCommentRequestDto> MainModuleReviewComments { get; set; }
        public List<EngReviewCommentSubModuleDto>? EngReviewCommentSubModuleDtos { get; set; }

    }

    public class GroupedReviewComments
    {
        public string RiskStepCategory { get; set; }
        public List<EngReviewCommentMainModule> Comments { get; set; }
    }



}

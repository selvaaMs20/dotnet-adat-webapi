namespace ADAT.Application.APIModels
{
    public class EngReviewCommentSubModuleDto
    {
        public int SubModuleRiskStepId { get; set; }
        public string SubModuleModuleId { get; set; }
        public List<EngReviewCommentRequestDto> SubModuleReviewComments { get; set; }
    }
}

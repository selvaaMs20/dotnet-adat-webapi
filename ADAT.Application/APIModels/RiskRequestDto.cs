namespace ADAT.Application.APIModels
{
    public class RiskRequestDto
    {
        public string? ItemId { get; set; }
        public string? ItemCategory { get; set; }
        public string? ControlId { get; set; }
        public string EngCode { get; set; }
        public string QuestionCategory { get; set; }
        public string userId { get; set; }
        public string RiskProcess { get; set; }
        public bool UabApplicability { get; set; }//Recheck - need to change the UabApplicability as UabupApplicability for commen purpose
    }
}

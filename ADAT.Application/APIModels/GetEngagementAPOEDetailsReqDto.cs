namespace ADAT.Application.APIModels
{
    public class GetEngagementAPOEDetailsReqDto
    {
        public string EngCode {  get; set; } 
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public string ControlId { get; set; }
        public string OeId { get; set; }
    }
}

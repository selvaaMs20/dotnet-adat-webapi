namespace ADAT.Application.APIModels
{
    public class CreateCustomFieldDto
    {
        public string EngCode { get; set; }

        public string ItemId { get; set; }

        public string? ItemName { get; set; }

        public string FieldName { get; set; }

        public string ActionType { get; set; }

        public string? RiskCategory { get; set; }

        public string? QuestionId { get; set;}
        public string? ProcessId { get; set; }
        public string? RiskId { get; set; }
        public string? ControlId { get; set; }
        public string? STId { get; set; }
    }
}

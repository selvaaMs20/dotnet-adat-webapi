namespace ADAT.Application.APIModels
{
    public class MasterAssertionDto
    {
        public string AssertionId { get; set; } = null!;
        public string? AssertionName { get; set; }
        public bool? IsRiskRelated { get; set; }
    }
}

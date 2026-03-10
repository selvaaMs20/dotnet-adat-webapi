namespace ADAT.Application.APIModels
{
    public class UPAndUCExcelResponseDto
    {
        public List<UPAndUCProcessDetailsDto>? uPAndUCProcessDetailsDto { get; set; }

    }

    public class UPAndUCProcessDetailsDto
    {
        public string? ProcessId { get; set; }

        public string? ProcessName { get; set; }
        public string? Response { get; set; }

        public List<UCQuestionDto>? EngQuestionDto { get; set; }
        public List<UCRiskDetailsDto> UCRiskDetailsDto { get; set; }
    }
    public class UCQuestionDto : QuestionDto
    {
        public string QuestionCategory { get; set; }

    }
    public class UCRiskDetailsDto
    {
        public string RiskId { get; set; }
        public string RiskDescription { get; set; }
        public bool? RommFlag { get; set; }
        public List<FsLevelAssignedSectionDto> FsLevelAssignedSectionDtos { get; set; }
        public List<EngRiskAssertionsDto> EngRiskAssertionsDtos { get; set; }
        public List<EngBranchDto> EngagementBranches { get; set; }

        public string? Justification { get; set; }
        public bool? IsRiskFraud { get; set; }
        public List<ControlDetailsDto> ControlDetailsDtos { get; set; }

    }
    public class ControlDetailsDto : EngUCControlDetails
    {
        public int? ITSystem { get; set; }
        public string? ITSystemName { get; set; }
        public List<IUCDetails> IUCDetails { get; set; }
    }

    public class IUCDetails
    {
        public string IUCId { get; set; }

        public string IUCDescription { get; set; }
        public string? IUCSource { get; set; }

    }
}

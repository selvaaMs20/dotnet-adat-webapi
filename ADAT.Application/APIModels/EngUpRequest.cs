namespace ADAT.Application.APIModels
{
    public class EngUpRequest : EngUabUpRequest
    {
        public List<EngUpDto> EngUpDtos { get; set; }
    }

    public class EngUpDto
    {
        public int Id { get; set; }

        public string? ProcessId { get; set; }

        public string? ProcessName { get; set; }
        public List<QuestionDto>? EngQuestionDto { get; set; }
        public int? Status { get; set; }

        public string? Response { get; set; }

        public string? Attachments { get; set; }
    }
}

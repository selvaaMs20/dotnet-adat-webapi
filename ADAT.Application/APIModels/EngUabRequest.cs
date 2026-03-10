namespace ADAT.Application.APIModels
{
    public class EngUabRequest : EngUabUpRequest
    {
        public List<EngUabDto> EngUabDtos { get; set; }
    }
    public class EngUabDto
    {
        public int Id { get; set; }
        public string? QuestionId { get; set; }

        public string? QuestionName { get; set; }
        public List<ProcessDto> EngProcessDto { get; set; }
        public int? Status { get; set; }

        public string? Response { get; set; }

        public string? Attachments { get; set; }
    }

}

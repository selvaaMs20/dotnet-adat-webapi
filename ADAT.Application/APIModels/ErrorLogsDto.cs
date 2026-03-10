namespace ADAT.Application.APIModels
{
    public class ErrorLogsDto
    {
        public int Id { get; set; }

        public DateTime? LogTime { get; set; }

        public string? ErrorMessage { get; set; }

        public string? StackTrace { get; set; }

        public string? LogTraceId { get; set; }
    }
}

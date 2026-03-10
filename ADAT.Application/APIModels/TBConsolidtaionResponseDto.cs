namespace ADAT.Application.APIModels
{
    public class TBConsolidtaionResponseDto
    {
        public string? siteId { get; set; }
        public string? driveId { get; set; }
        public string? engCode { get; set; }
        public string? consolidationType { get; set; }
        public string? tbHOFile { get; set; }
        public List<string?> tbBranchSubFile { get; set; }

    }
}

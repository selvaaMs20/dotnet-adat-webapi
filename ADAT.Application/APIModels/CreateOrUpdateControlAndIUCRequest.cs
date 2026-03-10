namespace ADAT.Application.APIModels
{
    public class CreateOrUpdateControlAndIUCRequest
    {
        public CreateOrUpdateControlAndIUCDto createOrUpdateControlAndIUCDto { get; set; }
    }

    public class CreateOrUpdateControlAndIUCDto : EngUCCommonDetails
    {
        public string? controlId { get; set; }
        public string? controlDescription { get; set; }
        public string? controlOwner { get; set; }
        public string? natureControl { get; set; }
        public int? itSystem { get; set; }
        public int? controlFrequency { get; set; }
        public int? status { get; set; }
        public string? createdUserId { get; set; }
        public string ? attachment { get; set; }    
        public List<EngIUCDetailDto>? iucDetails { get; set; }
        public List<EngBranchDto>? engagementMappingCtrlBranchDtos { get; set; }
    }
}

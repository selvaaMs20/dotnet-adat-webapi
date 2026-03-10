namespace ADAT.Application.APIModels
{
    public class UpdateUcControlsStatusRequest : EngUCCommonDetails
    {
        public string userId { get; set; }

        public List<UcControlStatus> ucControlStatusDto { get; set; }
    }

    public class UcControlStatus
    {
        public string controlId { get; set; }
        public int? status { get; set; }
    }

}

namespace ADAT.Application.APIModels
{
    public class GetLegalStatusByAccStdResponseDto:ErrorResponse
    {
        public List<MappingLegalStatusAccStdDto> legalStatusAccStd { get; set; }
    }
}

namespace ADAT.Application.APIModels
{
    public class GetAuditingStdsAccStdResponseDto :ErrorResponse
    {
        public List<MappingAuditingStandardAccountingStdDto> audstd { get; set; }

    }
}

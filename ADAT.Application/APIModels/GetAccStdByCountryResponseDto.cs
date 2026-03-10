using ADATAuditProcessApp.DBModels;

namespace ADAT.Application.APIModels
{
    public class GetAccStdByCountryResponseDto :ErrorResponse
    {
        public List<MappingAccountingStandardsCountryDto> AccStd { get; set; }

    }
}

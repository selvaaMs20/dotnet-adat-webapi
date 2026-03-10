using ADATAuditProcessApp.DBModels;

namespace ADAT.Application.APIModels
{
    public class GetEngTypeByAccStdResponseDto :ErrorResponse
    {
        public List<MappingEngTypeAccStdResponseDto> EngType { get; set; }
    }
}

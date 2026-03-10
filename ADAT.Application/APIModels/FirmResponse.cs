using ADAT.Domain.DBModels;
using ADATAuditProcessApp.DBModels;

namespace ADAT.Application.APIModels
{
    public class FirmResponse : ErrorResponse
    {
        public string Result { get; set; }

        public string AFUrlId { get; set; }

        public NetworkFirmRequest networkFirm { get; set; }
    }

}

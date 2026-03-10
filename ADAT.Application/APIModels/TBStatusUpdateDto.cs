using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class TBStatusUpdateDto
    {
        public string AuditFirmCode { get; set; }
        public string ClientRequestId { get; set; }
        public string EngagementCode { get; set; }
        public List<string> BranchCode { get; set; }
        public int BranchType { get; set; }
        public string Step { get; set; }
        public int Status { get; set; }
    }
}

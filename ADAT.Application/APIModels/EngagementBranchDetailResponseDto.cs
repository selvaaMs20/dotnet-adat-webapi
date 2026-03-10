using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class EngagementBranchDetailResponseDto
    {
        public int Id { get; set; }

        public int? AuditFirmClientDetailsId { get; set; }

        public int? EngagementDetailsId { get; set; }

        public string? BranchLocation { get; set; }

        public string? EngagementCode { get; set; }

        public string? BranchCode { get; set; }

        public int? BranchType { get; set; }
        public int? Status {  get; set; }
    }
}

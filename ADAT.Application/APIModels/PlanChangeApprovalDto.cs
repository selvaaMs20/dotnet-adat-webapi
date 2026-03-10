using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class PlanChangeApprovalDto
    {

        public int? Id { get; set; }
        public int FirmId { get; set; }
        public int? Status { get; set; }
        public string? ApprovedBy { get; set; }
        public string Type { get; set; }
        public string Code { get; set; }
        public string Reason { get; set; }
        public PlanchangerequestApprovalDto planchangerequestapproval { get; set; }
        public EmailNotificationDto EmailNotification { get; set; }

    }
}

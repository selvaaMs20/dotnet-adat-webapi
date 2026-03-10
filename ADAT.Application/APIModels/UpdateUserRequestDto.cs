using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class UpdateUserRequestDto
    {
        public int Id { get; set; }
        public string? createdUserId { get; set; }
        public string? userName { get; set; }
        public string? userMailId { get; set; }
        public string? PhoneNo { get; set; }
        public int? userTypeId { get; set; }
        public int? privilegeId { get; set; }
        public int? designationId { get; set; }
        public string? UserInitials { get; set; }
        public int serviceId { get; set; }
        public string? approverId { get; set; }
        public string? approverName { get; set; }
        public string? createdUserName { get; set; }
        public int? firmDetailId { get; set; }
        public DateTime? LastModifiedTimeStamp { get; set; }
        public string? LastModifiedUserid { get; set; }
        public EmailNotificationDto EmailNotification { get; set; }
    }
}

using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterApprovalStatus
{
    public int Id { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<AuditFirmClientDetail> AuditFirmClientDetails { get; } = new List<AuditFirmClientDetail>();

    public virtual ICollection<AuditFirmClientDetailsApproval> AuditFirmClientDetailsApprovals { get; } = new List<AuditFirmClientDetailsApproval>();

    public virtual ICollection<AuditFirmClientDetailsWorklist> AuditFirmClientDetailsWorklists { get; } = new List<AuditFirmClientDetailsWorklist>();

    public virtual ICollection<AuditFirmDetail> AuditFirmDetails { get; } = new List<AuditFirmDetail>();

    public virtual ICollection<AuditFirmDetailsReapproval> AuditFirmDetailsReapprovals { get; } = new List<AuditFirmDetailsReapproval>();

    public virtual ICollection<AuditFirmRequest> AuditFirmRequests { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<EngagementDetail> EngagementDetails { get; } = new List<EngagementDetail>();

    public virtual ICollection<EngagementDetailsWorklist> EngagementDetailsWorklists { get; } = new List<EngagementDetailsWorklist>();

    public virtual ICollection<NetworkFirmApproval> NetworkFirmApprovals { get; } = new List<NetworkFirmApproval>();

    public virtual ICollection<NetworkFirmRequest> NetworkFirmRequests { get; } = new List<NetworkFirmRequest>();

    public virtual ICollection<UserPlanChangeList> UserPlanChangeLists { get; } = new List<UserPlanChangeList>();

    public virtual ICollection<UserRequestApproval> UserRequestApprovals { get; } = new List<UserRequestApproval>();

    public virtual ICollection<UserRequestWorkList> UserRequestWorkLists { get; } = new List<UserRequestWorkList>();
}

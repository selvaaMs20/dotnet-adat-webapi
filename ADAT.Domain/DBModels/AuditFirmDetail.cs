using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditFirmDetail
{
    public int Id { get; set; }

    public string? FirmRegistrationNumber { get; set; }

    public string? FirmName { get; set; }

    public string? FirmResgistrationCertificate { get; set; }

    public int? Aqmmscore { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? ZipCode { get; set; }

    public int? CityId { get; set; }

    public int? StateId { get; set; }

    public int? CountryId { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }

    public int? Versions { get; set; }

    public string? IsNetworkFirm { get; set; }

    public string? FirmCode { get; set; }

    public int? StatusId { get; set; }

    public string? NetworkFirmRegistrationNumber { get; set; }

    public string? CreatedUserName { get; set; }

    public string? LastModifiedUserName { get; set; }

    public string? LastApprovalUserId { get; set; }

    public DateTime? LastApprovalTimeStamp { get; set; }

    public int? AuditfirmStatusId { get; set; }

    public virtual ICollection<AuditFirmBranch> AuditFirmBranches { get; } = new List<AuditFirmBranch>();

    public virtual ICollection<AuditFirmClientDetail> AuditFirmClientDetails { get; } = new List<AuditFirmClientDetail>();

    public virtual ICollection<AuditFirmClientDetailsWorklist> AuditFirmClientDetailsWorklists { get; } = new List<AuditFirmClientDetailsWorklist>();

    public virtual ICollection<AuditFirmDetailsReapproval> AuditFirmDetailsReapprovals { get; } = new List<AuditFirmDetailsReapproval>();

    public virtual ICollection<AuditFirmService> AuditFirmServices { get; } = new List<AuditFirmService>();

    public virtual MasterAuditfirmStatus? AuditfirmStatus { get; set; }

    public virtual MasterCity? City { get; set; }

    public virtual MasterCountry? Country { get; set; }

    public virtual MasterState? State { get; set; }

    public virtual MasterApprovalStatus? Status { get; set; }

    public virtual ICollection<UserRequest> UserRequests { get; } = new List<UserRequest>();
}

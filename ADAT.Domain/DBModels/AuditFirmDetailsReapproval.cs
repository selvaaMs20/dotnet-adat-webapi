using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditFirmDetailsReapproval
{
    public int Id { get; set; }

    public string? FirmRegistrationNumber { get; set; }

    public string? FirmName { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public int? CityId { get; set; }

    public string? Zipcode { get; set; }

    public int? StateId { get; set; }

    public int? CountryId { get; set; }

    public int? StatusId { get; set; }

    public string? ApprovalUserId { get; set; }

    public DateTime? ApprovalTimeStamp { get; set; }

    public int? AuditFirmDetailsId { get; set; }

    public string? ApprovalUserName { get; set; }

    public int? AqmmScore { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public virtual AuditFirmDetail? AuditFirmDetails { get; set; }

    public virtual ICollection<AuditFirmDetailsReApprovalWorklist> AuditFirmDetailsReApprovalWorklists { get; } = new List<AuditFirmDetailsReApprovalWorklist>();

    public virtual MasterCity? City { get; set; }

    public virtual MasterCountry? Country { get; set; }

    public virtual MasterState? State { get; set; }

    public virtual MasterApprovalStatus? Status { get; set; }
}

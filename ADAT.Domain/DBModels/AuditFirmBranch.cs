using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditFirmBranch
{
    public int Id { get; set; }

    public int? AuditFirmDetailsId { get; set; }

    public string? FirmName { get; set; }

    public string? BranchName { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? ZipCode { get; set; }

    public int? CityId { get; set; }

    public int? StateId { get; set; }

    public int? CountryId { get; set; }

    public int? BranchStatusId { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }

    public string? FirmRegistrationNumber { get; set; }

    public string? CreatedUserName { get; set; }

    public string? LastModifiedUserName { get; set; }

    public virtual AuditFirmDetail? AuditFirmDetails { get; set; }

    public virtual MasterBranchStatus? BranchStatus { get; set; }

    public virtual MasterCity? City { get; set; }

    public virtual MasterCountry? Country { get; set; }

    public virtual MasterState? State { get; set; }
}

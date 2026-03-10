using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditFirmRequest
{
    public int Id { get; set; }

    public string? FirmName { get; set; }

    public string? FirmResgistrationCertificate { get; set; }

    public int? Aqmmscore { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? ZipCode { get; set; }

    public int? CityId { get; set; }

    public int? StateId { get; set; }

    public int? CountryId { get; set; }

    public string? Admin1UserName { get; set; }

    public string? Admin1UserId { get; set; }

    public string? Admin1MobileNo { get; set; }

    public string? Admin2UserName { get; set; }

    public string? Admin2UserId { get; set; }

    public string? Admin2MobileNo { get; set; }

    public string? Admin3UserName { get; set; }

    public string? Admin3UserId { get; set; }

    public string? Admin3MobileNo { get; set; }

    public int? Service1 { get; set; }

    public DateTime? Service1StartDate { get; set; }

    public DateTime? Service1RenewalDueDate { get; set; }

    public int? Service2 { get; set; }

    public DateTime? Service2StartDate { get; set; }

    public DateTime? Service2RenewalDueDate { get; set; }

    public int? Service3 { get; set; }

    public DateTime? Service3StartDate { get; set; }

    public DateTime? Service3RenewalDueDate { get; set; }

    public string? CreatedUserId { get; set; }

    public int? StatusId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }

    public int? Service1StatusId { get; set; }

    public int? Service2StatusId { get; set; }

    public int? Service3StatusId { get; set; }

    public int? Admin1DesignationId { get; set; }

    public int? Admin2DesignationId { get; set; }

    public int? Admin3DesignationId { get; set; }

    public string? IsNetworkFirm { get; set; }

    public string? FirmRegistrationNumber { get; set; }

    public string? LastApprovalUserId { get; set; }

    public DateTime? LastApprovalTimeStamp { get; set; }

    public string? NetworkFirmRegistrationNumber { get; set; }

    public string? AuditFirmRequestId { get; set; }

    public string? AuditFirmPdfurl { get; set; }

    public string? Pdfurl { get; set; }

    public string? CreatedUserName { get; set; }

    public string? LastApprovalUserName { get; set; }

    public string? LastModifiedUserName { get; set; }

    public string? RequestorUserId { get; set; }

    public string? RequestorUserName { get; set; }

    public bool? IsTermsAndConditionAccepted { get; set; }

    public Guid? AfurlId { get; set; }

    public string? TfuserId { get; set; }

    public DateTime? TftimeStamp { get; set; }

    public string? TfuserName { get; set; }

    public int? Service1SubLimit { get; set; }

    public int? Service2SubLimit { get; set; }

    public int? Service3SubLimit { get; set; }

    public string? Admin1UserInitial { get; set; }

    public string? Admin2UserInitial { get; set; }

    public string? Admin3UserInitial { get; set; }

    public virtual MasterDesignation? Admin1Designation { get; set; }

    public virtual MasterDesignation? Admin2Designation { get; set; }

    public virtual MasterDesignation? Admin3Designation { get; set; }

    public virtual ICollection<AuditFirmRequestApproval> AuditFirmRequestApprovals { get; } = new List<AuditFirmRequestApproval>();

    public virtual MasterCity? City { get; set; }

    public virtual MasterCountry? Country { get; set; }

    public virtual MasterService? Service1Navigation { get; set; }

    public virtual MasterServiceStatus? Service1Status { get; set; }

    public virtual MasterService? Service2Navigation { get; set; }

    public virtual MasterServiceStatus? Service2Status { get; set; }

    public virtual MasterService? Service3Navigation { get; set; }

    public virtual MasterServiceStatus? Service3Status { get; set; }

    public virtual MasterState? State { get; set; }

    public virtual MasterApprovalStatus? Status { get; set; }
}

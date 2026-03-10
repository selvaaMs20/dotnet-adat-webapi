using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditFirmClientDetail
{
    public int Id { get; set; }

    public string ClientOrganizationName { get; set; } = null!;

    public string ClientRegistrationNumber { get; set; } = null!;

    public string Pan { get; set; } = null!;

    public string Gstn { get; set; } = null!;

    public int? PrimaryIndustryOfClientId { get; set; }

    public int? ListedTypeId { get; set; }

    public int? CompanyTypeId { get; set; }

    public int CityId { get; set; }

    public string ZipCode { get; set; } = null!;

    public int StateId { get; set; }

    public int CountryId { get; set; }

    public int? ClientRiskClassification { get; set; }

    public bool? IsNewlyIncorporatedCompany { get; set; }

    public string? ApprovalPartnerId { get; set; }

    public string? ConcurringPartnerId { get; set; }

    public string? QualityOrRiskLeaderId { get; set; }

    public string? Remarks { get; set; }

    public int ClientStatusId { get; set; }

    public int ApprovalStatusId { get; set; }

    public string? ResignationRemarks { get; set; }

    public DateTime CreatedTimeStamp { get; set; }

    public DateTime LastModifiedTimeStamp { get; set; }

    public DateTime LastApprovalTimeStamp { get; set; }

    public string? CreatedUserName { get; set; }

    public string? LastApprovalUserName { get; set; }

    public string? LastModifiedUserName { get; set; }

    public int? ClientCode { get; set; }

    public int? ClientVersionNo { get; set; }

    public string AddressLine1 { get; set; } = null!;

    public string? AddressLine2 { get; set; }

    public DateTime? IncorporatedFinancialYearEnd { get; set; }

    public DateTime? FirstFullFinancialYearEndOfAppointment { get; set; }

    public DateTime? AppointmentCessationFyendForCurrentAppointment { get; set; }

    public int? ClientAppoinmentStatus { get; set; }

    public string? FirmRegistrationNumber { get; set; }

    public int? FirmDetailsId { get; set; }

    public string? CreatedUserId { get; set; }

    public string? LastModifiedUserId { get; set; }

    public string? LastApprovalUserId { get; set; }

    public string? AfclientUpdateUrlId { get; set; }

    public string? AuditClientRequestId { get; set; }

    public string? ApproverList { get; set; }

    public string? CurrentLevel { get; set; }

    public string ClientAcronym { get; set; } = null!;

    public bool IsSetUpComplete { get; set; }

    public bool? CoveredByNfra { get; set; }

    public DateTime? ResignationDate { get; set; }

    public virtual MasterApprovalStatus ApprovalStatus { get; set; } = null!;

    public virtual ICollection<AuditFirmClientDetailsApproval> AuditFirmClientDetailsApprovals { get; } = new List<AuditFirmClientDetailsApproval>();

    public virtual ICollection<AuditFirmClientDetailsSecondaryIndustry> AuditFirmClientDetailsSecondaryIndustries { get; } = new List<AuditFirmClientDetailsSecondaryIndustry>();

    public virtual ICollection<AuditFirmClientDetailsWorklist> AuditFirmClientDetailsWorklists { get; } = new List<AuditFirmClientDetailsWorklist>();

    public virtual MasterCity City { get; set; } = null!;

    public virtual MasterClientAppointmentStatus? ClientAppoinmentStatusNavigation { get; set; }

    public virtual MasterRiskType? ClientRiskClassificationNavigation { get; set; }

    public virtual MasterAuditFirmClientStatus ClientStatus { get; set; } = null!;

    public virtual MasterCompanyType? CompanyType { get; set; }

    public virtual MasterCountry Country { get; set; } = null!;

    public virtual ICollection<EngagementBranchDetail> EngagementBranchDetails { get; } = new List<EngagementBranchDetail>();

    public virtual ICollection<EngagementDetail> EngagementDetails { get; } = new List<EngagementDetail>();

    public virtual AuditFirmDetail? FirmDetails { get; set; }

    public virtual MasterListedType? ListedType { get; set; }

    public virtual ICollection<MasterClientBusinessProcessMapping> MasterClientBusinessProcessMappings { get; } = new List<MasterClientBusinessProcessMapping>();

    public virtual ICollection<MasterRiskItappModulesName> MasterRiskItappModulesNames { get; } = new List<MasterRiskItappModulesName>();

    public virtual MasterIndustry? PrimaryIndustryOfClient { get; set; }

    public virtual MasterState State { get; set; } = null!;
}

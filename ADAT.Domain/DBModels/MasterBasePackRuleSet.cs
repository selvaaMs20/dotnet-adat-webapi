using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterBasePackRuleSet
{
    public int Id { get; set; }

    public int? EngTypeId { get; set; }

    public int? AccStdId { get; set; }

    public int? AudStdId { get; set; }

    public int? LegalStatusId { get; set; }

    public int? EntityClassId { get; set; }

    public int? BasePackId { get; set; }

    public int? CountryId { get; set; }

    public int? MajorIndustryId { get; set; }

    public virtual MasterApplicableAccountingStandard? AccStd { get; set; }

    public virtual MasterApplicableAuditingStandard? AudStd { get; set; }

    public virtual MasterAfBasePack? BasePack { get; set; }

    public virtual MasterCountry? Country { get; set; }

    public virtual MasterEngagementType? EngType { get; set; }

    public virtual MasterEntityClassification? EntityClass { get; set; }

    public virtual MasterLegalCompanyCategory? LegalStatus { get; set; }
}

using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterApplicableAccountingStandard
{
    public int Id { get; set; }

    public string? Value { get; set; }

    public virtual ICollection<EngagementDetail> EngagementDetails { get; } = new List<EngagementDetail>();

    public virtual ICollection<MappingAccountingStandardsCountry> MappingAccountingStandardsCountries { get; } = new List<MappingAccountingStandardsCountry>();

    public virtual ICollection<MappingAuditingStandardsAccountingStandard> MappingAuditingStandardsAccountingStandards { get; } = new List<MappingAuditingStandardsAccountingStandard>();

    public virtual ICollection<MappingEngagementTypeAccountingStandard> MappingEngagementTypeAccountingStandards { get; } = new List<MappingEngagementTypeAccountingStandard>();

    public virtual ICollection<MappingLegalStatusAccountingStandard> MappingLegalStatusAccountingStandards { get; } = new List<MappingLegalStatusAccountingStandard>();

    public virtual ICollection<MasterBasePackRuleSet> MasterBasePackRuleSets { get; } = new List<MasterBasePackRuleSet>();
}

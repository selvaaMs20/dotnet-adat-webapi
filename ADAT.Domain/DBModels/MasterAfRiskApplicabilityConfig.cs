using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfRiskApplicabilityConfig
{
    public int Id { get; set; }

    public int? RuleTypeId { get; set; }

    public int? EntityRiskGroupId { get; set; }

    public bool? CtrlRelFlg { get; set; }

    public bool? Uab { get; set; }

    public bool? Up { get; set; }

    public bool? Uc { get; set; }

    public bool? Dia { get; set; }

    public bool? ApaOe { get; set; }

    public bool? ApaSt { get; set; }

    public bool? Oet { get; set; }

    public bool? St { get; set; }

    public bool? Uau { get; set; }

    public bool? Kfa { get; set; }

    public bool? Rait { get; set; }

    public virtual MasterAfSectionRuleType? RuleType { get; set; }
}

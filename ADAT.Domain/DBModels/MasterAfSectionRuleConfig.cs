using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfSectionRuleConfig
{
    public int Id { get; set; }

    public int? RuleTypeId { get; set; }

    public bool? IsIcfrflg { get; set; }

    public bool? IsMatSigFlg { get; set; }

    public bool? IsQualSigFlg { get; set; }

    public bool? IsCtrlRelFlg { get; set; }

    public bool? IsAbapplicable { get; set; }

    public bool? IsItprocApplicable { get; set; }

    public virtual MasterAfSectionRuleType? RuleType { get; set; }
}

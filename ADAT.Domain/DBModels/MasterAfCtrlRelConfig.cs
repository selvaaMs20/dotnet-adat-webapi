using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfCtrlRelConfig
{
    public int Id { get; set; }

    public int? SecRuleTypeId { get; set; }

    public bool? Icfrflg { get; set; }

    public bool? CtrlRelModFlg { get; set; }

    public virtual MasterAfSectionRuleType? SecRuleType { get; set; }
}

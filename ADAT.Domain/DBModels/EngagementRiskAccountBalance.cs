using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementRiskAccountBalance
{
    public int Id { get; set; }

    public string? EngagementCode { get; set; }

    public int? PackId { get; set; }

    public string? SectionNo { get; set; }

    public string? SectionName { get; set; }

    public int? Uab { get; set; }

    public int? Up { get; set; }

    public int? Uc { get; set; }

    public int? Apast { get; set; }

    public int? Di { get; set; }

    public int? Oet { get; set; }

    public int? St { get; set; }

    public int? Rap { get; set; }

    public int? Apaoe { get; set; }

    public int? UitlUae { get; set; }

    public int? UitlKfa { get; set; }

    public int? UitlRait { get; set; }

    public int? ApaoeSt { get; set; }

    public int? OverallStatus { get; set; }

    public int? OverallReviewCommentCount { get; set; }

    public int? OverallReviewCommentId { get; set; }

    public virtual ICollection<EngagementFsDi> EngagementFsDis { get; } = new List<EngagementFsDi>();

    public virtual ICollection<EngagementFsIpe> EngagementFsIpes { get; } = new List<EngagementFsIpe>();

    public virtual ICollection<EngagementFsIuc> EngagementFsIucs { get; } = new List<EngagementFsIuc>();

    public virtual ICollection<EngagementFsOe> EngagementFsOes { get; } = new List<EngagementFsOe>();

    public virtual ICollection<EngagementFsRisk> EngagementFsRisks { get; } = new List<EngagementFsRisk>();

    public virtual ICollection<EngagementFsSt> EngagementFsSts { get; } = new List<EngagementFsSt>();

    public virtual ICollection<EngagementFsUc> EngagementFsUcs { get; } = new List<EngagementFsUc>();

    public virtual MasterRiskStepStatus? UabNavigation { get; set; }
}

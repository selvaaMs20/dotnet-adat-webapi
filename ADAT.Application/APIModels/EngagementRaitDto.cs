namespace ADAT.Application.APIModels
{
    public class EngagementRaitDto
    {
        public int Id { get; set; }

        public string AppId { get; set; } = null!;
        public string AppDb { get; set; } = null!;  

        public string? Pervasivness { get; set; } = null!;

        public string? VolumeTrans { get; set; } = null!;

        public string? AutoControls { get; set; } = null!;

        public string? AutoReports { get; set; } = null!;

        public string? HistoryOfErrors { get; set; } = null!;

        public string? Itstatus { get; set; } = null!;

        public string? NoOfUsers { get; set; } = null!;

        public string? Complexity { get; set; } = null!;

        public string? Modification { get; set; } = null!;

        public string? DataMig { get; set; } = null!;

        public string? SisJobs { get; set; } = null!;

        public bool? IsWebFacing { get; set; }

        public bool? IsAuditTrial { get; set; }

        public string? Raitclassification { get; set; } = null!;

        public string? Factors { get; set; } = null!;

        public string? EngCode { get; set; } = null!;
        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimestamp { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedUsertimestamp { get; set; }


        public UAUproperties UAUproperties { get; set; } = null!;

    }

    public class EngagementRaitResponse
    {
        public int Id { get; set; }

        public string AppId { get; set; } = null!;

        public string Pervasivness { get; set; } = null!;

        public string VolumeTrans { get; set; } = null!;

        public string AutoControls { get; set; } = null!;

        public string AutoReports { get; set; } = null!;

        public string HistoryOfErrors { get; set; } = null!;

        public string Itstatus { get; set; } = null!;

        public string NoOfUsers { get; set; } = null!;

        public string Complexity { get; set; } = null!;

        public string Modification { get; set; } = null!;

        public string DataMig { get; set; } = null!;

        public string SisJobs { get; set; } = null!;

        public bool IsWebFacing { get; set; }

        public bool IsAuditTrial { get; set; }

        public string Raitclassification { get; set; } = null!;

        public string Factors { get; set; } = null!;

        public string EngCode { get; set; } = null!;

        public int UauappId { get; set; } 
    }
    public class UAUproperties
    {
        public int UAUId { get; set; }

        public string? UauappId { get; set; }

        public string? UauAppName { get; set; } = null!;
        public string? UauAppDescription { get; set; } = null!;
        public string? UauAppNature { get; set; } = null!;
        public string? UauAppSourceCode { get; set; } = null!;
    }
}

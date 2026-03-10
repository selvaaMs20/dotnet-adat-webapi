namespace ADAT.Application.APIModels
{
    public class EngagementRiskUauResponse
    {
        public string AppId { get; set; } = null!;

        public string AppDb { get; set; } = null!;

        public string AppDbdescription { get; set; } = null!;

        public string Dbdetail { get; set; } = null!;

        public string Osdetail { get; set; } = null!;

        public string AuthMechanism { get; set; } = null!;

        public string Nature { get; set; } = null!;

        public string SourceCode { get; set; } = null!;

        public string Dclocation { get; set; } = null!;

        public string Cloudvendor { get; set; } = null!;

        public bool IsReportAvailable { get; set; }

        public bool IsSystemApp { get; set; }

        public string AppInterfaceDetails { get; set; } = null!;

        public bool IsNewDeployment { get; set; }

        public string EngCode { get; set; } = null!;

        public string Status { get; set; } = null!;

        public string CreatedUserId { get; set; } = null!;

        public string CreatedTimestamp { get; set; } = null!;

        public string HostingDetail { get; set; } = null!;

        public List<string> EngagementItprelements { get; set;} = null;
    }

}


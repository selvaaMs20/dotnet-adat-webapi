using Microsoft.SharePoint.Client;

namespace ADAT.Application.APIModels
{
    public class AuditFirmSiteCreationReq
    {
        public string Title { get; set; }
        public string AuditFirmCode { get; set; }
        public string ParentType { get; set; }
        public string AdminUsers { get; set; }
        public string Requestor { get; set; }
    }


    public class AuditFirmClientSiteCreationReq
    {
        public string ClientName { get; set; }

        public string ClientCode { get; set; }
        public string SiteUrl { get; set; }
    }

    public class TrialBalanceSite
    {
        public string SiteUrl { get; set; }
        public string BranchCode { get; set; }
        public string AuditFirmCode { get; set; }
        public string EngCode { get; set; }
        public string ClientCode { get; set; }
        public string HeadOffice { get; set; }
        public string IdToRemoveBranches { get; set; }

    }
    public class UserplanChangeReq
    {
        public string SitUrl { get; set; }
        public string EngCode { get; set; }
        public string Users { get; set; }
    }
}

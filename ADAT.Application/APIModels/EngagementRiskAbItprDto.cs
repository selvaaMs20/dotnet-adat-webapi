namespace ADAT.Application.APIModels
{
    public class EngagementRiskAbItprDto
    {
        public string? EngCode { get; set; }

        public string? ItemId { get; set; }

        public string? ItemName { get; set; }

        public int? Uabstatus { get; set; }
        public bool? IsUabCompleteOnce { get; set; }

        public int? Upstatus { get; set; }
        public bool? IsUpCompleteOnce { get; set; }

        public int? Ucstatus { get; set; }
        public bool? IsUcCompleteOnce { get; set; }

        public bool? IsUcEnabled { get; set; }

        public int? Distatus { get; set; }
        public bool? IsDiCompleteOnce { get; set; }

        public int? ApaStatus { get; set; }
        public bool? IsApaCompleteOnce { get; set; }

        public int? Apaoestatus { get; set; }
        public bool? IsApaoeCompleteOnce { get; set; }

        public int? Apaststatus { get; set; }
        public bool? IsApastCompleteOnce { get; set; }

        public int? Oetstatus { get; set; }

        public int? Ststatus { get; set; }

       public int? OverallStatus { get; set; }

       public int? UitlUae { get; set; }
       public int? UitlKfa { get; set; }
       public int? UitlRait { get; set; }

    }
}

namespace ADAT.Application.APIModels
{
    public class FlagPropertiesResponse :ErrorResponse
    {
        public bool IsEntityEnable { get; set; }

        public bool IsCAROEnable { get; set; }

        public bool? CaroFlag { get; set; }

        public bool ICFRFlag { get; set; }

        public bool? IsCompActComAppFlag { get; set; }

        public bool isBranchApplicable { get; set; }

        public bool isICFRenable { get; set; }

        public List<MasterQueryDto>? EntityQueriesList { get; set; }

        public List<MasterQueryDto>? ICFRQueriesList { get; set; }
        public List<MasterQueryDto>? NonPIESmallQueryList { get; set; }

        public List<MasterQueryDto>? NonPIEMedQueryList { get; set; }

        public List<MasterQueryDto>? EQCRQueryDetails { get; set; }

        public List<MasterQueryDto>? CaroQueriesList { get; set; }

        public int? basePackId { get; set; }

        public string basePAckName { get; set; }
    }
}

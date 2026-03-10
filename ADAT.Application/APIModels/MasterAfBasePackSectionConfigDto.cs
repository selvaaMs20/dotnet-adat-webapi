namespace ADAT.Application.APIModels
{
    public class MasterAfBasePackSectionConfigDto
    {
        public int Id { get; set; }

        public int PackId { get; set; }

        public string? SectionCode { get; set; }

        public string? SectionName { get; set; }

        public string? SectionType { get; set; }

        public string? PrimaryChapterNo { get; set; }

        public string? SecondaryChapterNo { get; set; }

        public string? SectionCategory { get; set; }

        public bool? TbflgInclusion { get; set; }

        public bool? MaterialSignificanceFlgInclusion { get; set; }

        public bool? QualitativeSignificanceFlgInclusion { get; set; }

        public bool? ControlRelianceFlgInclusion { get; set; }

        public bool? InscopeFlgInclusion { get; set; }

        public List<MasterAfBasePackSectionDetailDto>? subsectionDetails { get; set; }
    }
}

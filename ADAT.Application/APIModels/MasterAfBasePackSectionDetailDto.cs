namespace ADAT.Application.APIModels
{
    public class MasterAfBasePackSectionDetailDto
    {
        public int Id { get; set; }

        public string? SubSectionCode { get; set; }

        public string? SubSectionName { get; set; }

        public string? DocumentCode { get; set; }

        public string? DocumentName { get; set; }

        public string? DocumentType { get; set; }

        public string? PrimaryChapterNo { get; set; }

        public string? SecondaryChapterNo { get; set; }

        public int? SectionConfigId { get; set; }
    }
}

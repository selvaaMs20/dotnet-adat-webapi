namespace ADAT.Application.APIModels
{
    public class EngagementChapterExcludedDto
    {
        public int? Id { get; set; }

        public int? EngagementDetailsId { get; set; }

        public int? EngagementCategoryId { get; set; }

        public string? ExcludedPrimaryChapterNo { get; set; }

        public string? ExcludedSecondaryChapterNo { get; set; }
    }
}

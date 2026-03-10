namespace ADAT.Application.APIModels
{
    public class FsLevelAssignedSectionDto
    {
        public string? ItemId { get; set; }

        public string? ItemName { get; set; }

        public bool isNewFS { get; set; }
        public bool isFSEditable { get; set; }

    }
}

namespace ADAT.Application.APIModels
{
    public class UserPermissionDto
    {
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public int role { get; set; }
        public bool canEditReview { get; set; }
    }
}

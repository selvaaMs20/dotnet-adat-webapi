namespace ADAT.Application.APIModels
{
    public partial class UserPersonaMenuMappingDto
    {
        public int Id { get; set; }

        public int? PrivilegeId { get; set; }

        public int? TopNavigationMenuId { get; set; }

        public int TopNavigationSubMenuId { get; set; }

    }
}

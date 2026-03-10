namespace ADAT.Application.APIModels
{
    public class UserPersonaMenuMappingBaseDto
    {    
        public int? PrivilegeId { get; set; }

        public List<TopNavigationMenuItemDto>? TopNavigationMenuDto { get; set; }
    }
}

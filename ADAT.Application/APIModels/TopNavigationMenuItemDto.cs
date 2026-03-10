namespace ADAT.Application.APIModels
{
    public class TopNavigationMenuItemDto
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string? Icon { get; set; }

        public string? UrlLink { get; set; }

        public List<TopNavigationSubMenuItemDto> TopNavigationSubMenuItemDtos { get; set; }
    }
}

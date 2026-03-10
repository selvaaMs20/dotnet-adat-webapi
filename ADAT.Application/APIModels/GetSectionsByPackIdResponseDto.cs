using ADAT.Domain.DBModels;


namespace ADAT.Application.APIModels
{
    public class GetSectionsByPackIdResponseDto
    {
        public List<MasterAfBasePackSectionConfigDto> sectionsList { get; set; }
        public List<MasterAfCtrlRelConfig> ctrlRelModifiableList { get; set; }
    }
}

using ADAT.Domain.DBModels;

namespace ADAT.Application.APIModels
{
    public class LayerDomainResponseDto
    {
        public  List<MasterLayerApplicability> Layers {get;set;}
        public List<MasterDomainApplicability> Domains { get;set;}

        public List<MasterMappingLayerDomain> LayerDomain {  get;set;}
    }

}

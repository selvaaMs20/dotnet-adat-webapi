using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class EngagementActivityUpdateDetails
    {
        public List<EngAFSecConfigDtosItem> engAFSecConfigDtos { get; set; }
        public EngagementTeamsDetailDtos engTeamsDtos { get; set; }
    }

    public class EngAFSecConfigDtosItem
    {
        public int Id { get; set; }
        public string SectionCode { get; set; }
        public string SectionName { get; set; }
        public int UserRights { get; set; }
        public bool? InscopeFlg { get; set; }
        public List<EngAfSubSectionsDto> subsectionDetails { get; set; }
        public EngagemenSectionAllocationDtos? SectionAllocationDtos { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class GetSectionsByEngPhaseCodeDto
    {
        public string? SectionCode { get; set; }
        public string? SectionName { get; set; }
        public int TotalComments { get; set; }
        public int OpenedComments { get; set; }
        public bool? IsAccessible { get; set; }
        public List<GetSubSectionDetailsBySectionCodeDto> SubSectionDetails { get; set; }
    }
}

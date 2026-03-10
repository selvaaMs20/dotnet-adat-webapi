using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class TBFileMovementRequestDto
    {
        public int EngagementDetailsId { get; set; }
        public string EngagementCode { get; set; }
        public bool? PresenceInSpflg { get; set; }
        public List<string> DocumentCodeList { get; set; }
    }
   
}

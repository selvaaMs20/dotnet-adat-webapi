using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class AssignAndUnAssignControlRequestDto : EngUCCommonDetails
    {
        public string userId { get; set; }
        public bool isUnAssign { get; set; }
    }
}

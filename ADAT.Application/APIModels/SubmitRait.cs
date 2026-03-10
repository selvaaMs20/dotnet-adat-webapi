using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class SubmitRait
    {
        public string Engcode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public string UserId { get; set; }
        public string RiskStatus { get; set; }
        public int currentstatus { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class RiskTBStatusResponseDto
    {
        public bool isTBSetp { get; set; }
        public bool isRiskStart { get; set; }
        public bool isUCComplete { get; set; }
    }
}

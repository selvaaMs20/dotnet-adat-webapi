using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class UpdateStStatusRequest : EngUCCommonDetails
    {
        public string userId { get; set; }
        public List<STStatus> stStatusDto { get; set; }
    }
    public class STStatus
    {
        public string stId { get; set; }
        public int? status { get; set; }
    }
}

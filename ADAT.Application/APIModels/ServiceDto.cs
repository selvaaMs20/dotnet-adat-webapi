using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class ServiceDto
    {
        public int? serviceId { get; set; }
        public string? serviceName { get; set; }
        public int? subscriptionLimit { get; set; }
        public int? consumptionLimit { get; set; }

        public int? blockedLimit { get; set; }

    }
}

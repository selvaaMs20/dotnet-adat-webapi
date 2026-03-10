using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class DocumentDetailsDto
    {
        public string SectionName { get; set; }
        public string DocmentName { get; set; }
        public string? SubsectionName { get; set; }
        public string? DocumentNumber { get; set; }
        public string? SectionNumber { get; set; }
        public string? SubsectionNumber { get;set; }
    }
}

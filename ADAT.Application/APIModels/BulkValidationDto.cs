using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class BulkValidationDto
    {
        public int RowNo { get; set; }
        public string FieldName { get; set; }
        public string FieldValue { get; set; }
        public string Discrepancy { get; set; }
    }
}

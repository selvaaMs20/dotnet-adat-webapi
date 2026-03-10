using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class ExcelDto
    {
        public List<ExcelFields> ExcelFields { get; set; }
        public List<ExcelFields> ExcelDuplicateColumn { get; set; }
    }
    public class ExcelFields
    {
        public int RowNo { get; set; }
        public string FieldValue { get; set; }
        public string CellAddress { get; set; }
    }
}

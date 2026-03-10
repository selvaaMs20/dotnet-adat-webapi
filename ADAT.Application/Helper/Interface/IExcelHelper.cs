
using ADAT.Application.APIModels;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.Helper.Interface
{
   
    public interface IExcelHelper
    {
        public DataTable ReadExcelToDataTable(IFormFile file);

        public bool IsExcelEmptyifNotGetSpreadSheet(IFormFile file ,out int row);
        public List<ErrorDetail> IsExcelHeaderCorrectFormat(IFormFile file, string[] expectedHeaders);
        public ExcelDto ExcelColumnDuplicateValidation(IFormFile file, string columnLetter);
        public void ExcelColumnValidation(IFormFile file, List<ErrorDetail> errorDetails, List<UserRequestExcel> userRequestExcels);

    }
}

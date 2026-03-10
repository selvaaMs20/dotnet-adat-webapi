using ADAT.Application.APIModels;
using ADAT.Application.Helper.Interface;
using ADATAuditProcessApp.Helper;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.Helper
{
    public class ExcelHelper : IExcelHelper
    {
        public DataTable ReadExcelToDataTable(IFormFile file)
        {

            DataTable table = new DataTable();
            try
            {
                using (var stream = new MemoryStream())
                {
                    file.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var spreadSheetDocument = SpreadsheetDocument.Open(stream, false))
                    {
                        WorkbookPart workbookPart = spreadSheetDocument.WorkbookPart;
                        IEnumerable<Sheet> sheets = spreadSheetDocument.WorkbookPart.Workbook.GetFirstChild<Sheets>().Elements<Sheet>();
                        string relationshipId = sheets.First().Id.Value;
                        WorksheetPart worksheetPart = (WorksheetPart)spreadSheetDocument.WorkbookPart.GetPartById(relationshipId);
                        Worksheet workSheet = worksheetPart.Worksheet;
                        SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                        IEnumerable<Row> rows = sheetData.Descendants<Row>();
                        foreach (Cell cell in rows.ElementAt(0))
                        {
                            table.Columns.Add(GetCellValue(spreadSheetDocument, cell));
                        }
                        //this will also include your header row...
                        foreach (Row row in rows)
                        {
                            DataRow tempRow = table.NewRow();
                            for (int i = 0; i < row.Descendants<Cell>().Count(); i++)
                            {
                                tempRow[i] = GetCellValue(spreadSheetDocument, row.Descendants<Cell>().ElementAt(i));
                            }
                            table.Rows.Add(tempRow);
                        }
                    }
                }
                table.Rows.RemoveAt(0);
            }
            catch (Exception)
            {
                throw;
            }
            return table;
        }
        public void ReadExcelDocument(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {

            }

            try
            {
                using (var stream = new MemoryStream())
                {
                    file.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var document = SpreadsheetDocument.Open(stream, false))
                    {
                        var workbookPart = document.WorkbookPart;
                        var worksheetPart = workbookPart.WorksheetParts.FirstOrDefault();
                        if (worksheetPart == null)
                        {
                            // return BadRequest("No worksheet found.");
                        }

                        var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
                        var rows = sheetData.Elements<Row>();

                        foreach (var row in rows)
                        {
                            foreach (var cell in row.Elements<Cell>())
                            {
                                var cellValue = GetCellValue(document, cell);
                                // Process cellValue as needed
                            }
                        }
                    }
                }


            }
            catch (Exception ex)
            {

            }
        }
        public ExcelDto ExcelColumnDuplicateValidation(IFormFile file, string columnLetter)
        {
            var _excelDto = new ExcelDto
            {
                ExcelDuplicateColumn = new List<ExcelFields>()
            };

            try
            {
                using (var stream = new MemoryStream())
                {
                    file.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var spreadsheet = SpreadsheetDocument.Open(stream, false))
                    {
                        var worksheetParts = spreadsheet.WorkbookPart.WorksheetParts;
                        var sheetData = worksheetParts.FirstOrDefault().Worksheet.GetFirstChild<SheetData>();

                        var columnIndex = GetColumnIndex(columnLetter);
                        var columnValues = new List<ExcelFields>();

                        // Iterate over rows to get column values
                        foreach (var row in sheetData.Elements<Row>())
                        {
                            var cell = row.Elements<Cell>().FirstOrDefault(c => GetColumnIndex(c.CellReference.Value) == columnIndex);
                            if (cell != null)
                            {
                                var cellValue = GetCellValue(spreadsheet, cell);
                                if (!string.IsNullOrWhiteSpace(cellValue))
                                {
                                    columnValues.Add(new ExcelFields
                                    {
                                        RowNo = int.Parse(row.RowIndex),
                                        CellAddress = cell.CellReference.Value,
                                        FieldValue = cellValue
                                    });
                                }
                            }
                        }
                        _excelDto.ExcelFields = columnValues;

                        // Check for duplicates
                        var columnDuplicates = columnValues
                            .Skip(1)
                            .GroupBy(x => x.FieldValue)
                            .Where(group => group.Count() > 1)
                            .ToList();

                        if (columnDuplicates.Any())
                        {
                            foreach (var duplicateGroup in columnDuplicates)
                            {
                                foreach (var field in duplicateGroup)
                                {
                                    _excelDto.ExcelDuplicateColumn.Add(field);
                                }
                            }
                        }
                    }
                }  
            }
            catch (Exception ex)
            {
                throw;
            }
            return _excelDto;
        }

        public bool IsExcelEmptyifNotGetSpreadSheet(IFormFile file , out int row)
        {
            row = 0;
            if (file == null || file.Length == 0)
                return true;
            try
            {
                using (var stream = new MemoryStream())
                {
                    file.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var document = SpreadsheetDocument.Open(stream, false))
                    {
                        var workbookPart = document.WorkbookPart;

                        if (workbookPart.WorksheetParts.FirstOrDefault() == null)
                            return true;

                        else
                        {
                            var sheetData = workbookPart.WorksheetParts.FirstOrDefault().Worksheet.GetFirstChild<SheetData>();
                            row = sheetData.Elements<Row>().ToList().Count();                  
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return false;
        }

        public List<ErrorDetail> IsExcelHeaderCorrectFormat(IFormFile file, string[] expectedHeaders)
        {

            List<ErrorDetail> _errorDetail = new List<ErrorDetail>();
            try
            {
                List<string> headers = new List<string>();
                using (var stream = new MemoryStream())
                {
                    file.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var spreadsheet = SpreadsheetDocument.Open(stream, false))
                    {
                        var worksheetParts = spreadsheet.WorkbookPart.WorksheetParts;
                        var sheetData = worksheetParts.FirstOrDefault().Worksheet.GetFirstChild<SheetData>();
                        if (sheetData != null)
                        {
                            var headerRow = sheetData.Elements<Row>().FirstOrDefault();
                            if (headerRow != null)
                            {
                                for (int col = 1; col <= expectedHeaders.Length; col++)
                                {
                                    var cell = headerRow.Elements<Cell>().ElementAtOrDefault(col - 1);
                                    var header = GetCellValue(spreadsheet, cell);

                                    if (header != expectedHeaders[col - 1])
                                    {
                                        _errorDetail.Add(new ErrorDetail
                                        {
                                            RowNo = 1,
                                            CellAddress = cell?.CellReference.Value,
                                            FieldName = ExcelConstants.HeaderFieldName,
                                            FieldValue = header,
                                            Discrepancy = ExcelDiscrepancy.HeaderFormatInvalId,
                                        });
                                    }
                                }
                            }
                        }

                    }
                }
               
            }
            catch (Exception ex)
            {
                throw;
            }
            return _errorDetail;
        }

        public void ExcelColumnValidation(IFormFile file, List<ErrorDetail> errorDetails, List<UserRequestExcel> userRequestExcels)
        {
            bool hasBlankRow = false;
            bool hasBlankCells = false;

            try
            {
                using (var stream = new MemoryStream())
                {
                    file.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var spreadsheet = SpreadsheetDocument.Open(stream, false))
                    {
                        int lastDataRow = GetLastDataRow(spreadsheet);
                        int lastColumnIndex = GetLastColumnIndex(spreadsheet);

                        for (int row = 1; row <= lastDataRow; row++)
                        {
                            bool isEmptyRow = IsRowEmpty(spreadsheet, row, lastColumnIndex);

                            if (isEmptyRow)
                            {
                                if (hasBlankRow)
                                {
                                    break;
                                }
                                else
                                {
                                    hasBlankRow = true;
                                    errorDetails.Add(new ErrorDetail
                                    {
                                        RowNo = row,
                                        FieldName = ExcelConstants.RowFieldName,
                                        FieldValue = "",
                                        Discrepancy = ExcelDiscrepancy.EmptyRows
                                    });
                                }
                            }
                            else
                            {
                                hasBlankRow = false;
                                CheckForBlankCells(spreadsheet, row, lastColumnIndex, errorDetails);
                            }
                        }

                        FrameUserRequestExcel(spreadsheet, userRequestExcels);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private string GetCellValue(SpreadsheetDocument document, Cell cell)
        {
            SharedStringTablePart stringTablePart = document.WorkbookPart.SharedStringTablePart;
            var value = cell.CellValue?.InnerXml;
            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                return stringTablePart.SharedStringTable.ChildElements[Int32.Parse(value)].InnerText;
            }
            else
            {
                return value;
            }
        }

        private int GetLastDataRow(SpreadsheetDocument spreadsheet)
        {
            var worksheetPart = spreadsheet.WorkbookPart.WorksheetParts.FirstOrDefault();
            var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

            // Track the last row with data
            int lastRow = 1; // Initialize to 1 or some appropriate starting value

            foreach (var row in sheetData.Elements<Row>())
            {
                int rowIndex = int.Parse(row.RowIndex);

                // Check if the row contains any data
                bool hasData = false;
                foreach (var cell in row.Elements<Cell>())
                {
                    var cellValue = GetCellValue(spreadsheet, cell);
                    if (!string.IsNullOrWhiteSpace(cellValue) && cellValue != "#N/A")
                    {
                        hasData = true;
                        break;
                    }
                }

                if (hasData)
                {
                    lastRow = rowIndex; // Update the lastRow index with the current row index
                }
            }

            return lastRow;
        }

        private int GetLastColumnIndex(SpreadsheetDocument spreadsheet)
        {
            var worksheetPart = spreadsheet.WorkbookPart.WorksheetParts.FirstOrDefault();
            var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

            var headerRow = sheetData.Elements<Row>().FirstOrDefault();
            if (headerRow == null)
            {
                return 8; // Default value if no header row is found
            }

            int lastColumnIndex = 8; // Default to 8 or some initial value
            foreach (var cell in headerRow.Elements<Cell>())
            {
                var cellValue = GetCellValue(spreadsheet, cell);
                if (!string.IsNullOrWhiteSpace(cellValue))
                {
                    int colIndex = GetColumnIndex(cell.CellReference.Value);
                    lastColumnIndex = Math.Max(lastColumnIndex, colIndex);
                }
            }

            return Math.Min(lastColumnIndex, 8);
        }

        private int GetColumnIndex(string cellReference)
        {
            // Extract column letters from cell reference (e.g., "A1" -> "A")
            var columnLetters = new string(cellReference.Where(char.IsLetter).ToArray());

            int columnIndex = 0;
            foreach (char letter in columnLetters)
            {
                columnIndex = columnIndex * 26 + (letter - 'A' + 1);
            }

            return columnIndex;
        }

        private bool IsRowEmpty(SpreadsheetDocument spreadsheet, int rowIndex, int lastColumnIndex)
        {
            var worksheetPart = spreadsheet.WorkbookPart.WorksheetParts.FirstOrDefault();
            var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

            // Get the row to check
            var row = sheetData.Elements<Row>().FirstOrDefault(r => int.Parse(r.RowIndex) == rowIndex);
            if (row == null)
            {
                return true; // Assume row is empty if it doesn't exist
            }

            for (int colIndex = 1; colIndex <= lastColumnIndex; colIndex++)
            {
                var cell = row.Elements<Cell>().FirstOrDefault(c => GetColumnIndex(c.CellReference.Value) == colIndex);
                var cellValue = GetCellValue(spreadsheet, cell);

                if (colIndex > 8 && cellValue == "#N/A")
                {
                    continue; // Skip cells with "#N/A"
                }

                if (!string.IsNullOrWhiteSpace(cellValue))
                {
                    return false; // Row is not empty
                }
            }

            return true; // Row is empty
        }

        private void CheckForBlankCells(SpreadsheetDocument spreadsheet, int rowIndex, int lastColumnIndex, List<ErrorDetail> errorDetails)
        {
            var workbookPart = spreadsheet.WorkbookPart;
            var worksheetPart = workbookPart.WorksheetParts.FirstOrDefault();


            var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

            // Get the row to check
            var row = sheetData.Elements<Row>().FirstOrDefault(r => int.Parse(r.RowIndex) == rowIndex);
            if (row == null)
            {
                return; // Row doesn't exist
            }

            for (int colIndex = 1; colIndex <= lastColumnIndex; colIndex++)
            {
                var cell = row.Elements<Cell>().FirstOrDefault(c => GetColumnIndex(c.CellReference.Value) == colIndex);
                var cellValue = GetCellValue(spreadsheet, cell);

                if (string.IsNullOrWhiteSpace(cellValue))
                {
                    var headerCell = sheetData.Elements<Row>().FirstOrDefault(r => int.Parse(r.RowIndex) == 1)?
                        .Elements<Cell>().FirstOrDefault(c => GetColumnIndex(c.CellReference.Value) == colIndex);

                    var headerValue = headerCell != null ? GetCellValue(spreadsheet, headerCell) : "";

                    errorDetails.Add(new ErrorDetail
                    {
                        RowNo = rowIndex,
                        CellAddress = cell != null ? cell.CellReference.Value : "", // No direct equivalent for cell address
                        FieldName = headerValue, // Assuming first row contains headers
                        FieldValue = "",
                        Discrepancy = ExcelDiscrepancy.EmptyCells
                    });
                }
            }
        }

        private void FrameUserRequestExcel(SpreadsheetDocument spreadsheet, List<UserRequestExcel> userRequestExcels)
        {
            var worksheetPart = spreadsheet.WorkbookPart.WorksheetParts.FirstOrDefault();

            var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

            var rows = sheetData.Elements<Row>();

            // Start from row 2 (assuming row 1 is header)
            foreach (var row in rows.Where(r => int.Parse(r.RowIndex) >= 2))
            {
                // Check if row contains any data in columns 1 to 7
                bool hasData = row.Elements<Cell>().Any(c => GetColumnIndex(c.CellReference.Value) <= 7 && !string.IsNullOrWhiteSpace(GetCellValue(spreadsheet, c)));

                if (hasData)
                {
                    var userRequestExcel = new UserRequestExcel
                    {
                        userName = GetCellValue(spreadsheet, row, 1),
                        userMailId = GetCellValue(spreadsheet, row, 2),
                        phoneNo = GetCellValue(spreadsheet, row, 3),
                        userTypeId = GetIntegerCellValue(spreadsheet, row, 9),
                        privilegeId = GetIntegerCellValue(spreadsheet, row, 10),
                        designationId = GetIntegerCellValue(spreadsheet, row, 11),
                        serviceId = GetIntegerCellValue(spreadsheet, row, 12),
                        userinitials = GetCellValue(spreadsheet, row, 7)
                    };

                    userRequestExcels.Add(userRequestExcel);
                }
            }
        }

        private string GetCellValue(SpreadsheetDocument document, Row row, int columnIndex)
        {
            var cell = row.Elements<Cell>().FirstOrDefault(c => GetColumnIndex(c.CellReference.Value) == columnIndex);
            return GetCellValue(document, cell);
        }

        private int GetIntegerCellValue(SpreadsheetDocument document, Row row, int columnIndex)
        {
            var cellValue = GetCellValue(document, row, columnIndex);
            return int.TryParse(cellValue, out var result) ? result : 0;
        }

    }
}

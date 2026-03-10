using OfficeOpenXml.Style;

namespace ADAT.Application.APIModels
{
    public class ExcelDataStyle
    {
        public bool FontBold { get; set; }
        public string FontName { get; set; }
        public float FontSize { get; set; }
        public ExcelFillStyle ExcelFillStylePattern { get; set; }
        public string CellsBgColor { get; set; }
        public string CellsFontColor { get; set; }
        public bool WrapText { get; set; }
        public ExcelHorizontalAlignment HorizontalAlignment { get; set; }
        public ExcelVerticalAlignment VerticalAlignment { get; set; }
        public double ColumnWidth { get; set; }

        public ExcelBorderStyle BorderStyle { get; set; }
        public string BorderColor { get; set; }

        public int Indent { get; set; }
        public bool Underline { get; set; } 
       
    }
}

namespace ADAT.Application.APIModels.DataSeedingRepo
{
    public class ExcelDto
    {
        public class ExcelRowDto
        {
            public List<string> Values { get; set; }
        }

        public class ExcelTableDto
        {
            public string TableName { get; set; }
            public List<ExcelRowDto> Rows { get; set; }
        }
    }
}

using Microsoft.Graph;

namespace ADAT.Application.APIModels
{
    public class APIResponseDTO<T>
    {
        public bool? HasError { get; set; }
        public string? ResponseMessage { get; set; }
        public string? ResponseHeaderMessage { get; set; }
        public string? ResponseSubMessage { get; set; }
        public int ResponseCode { get; set; }
        public T Result { get; set; }

        //public T Data { get; internal set; }
        public List<ErrorDetail>? ErrorMessages { get; set; } = new List<ErrorDetail>();

    }
    public class ErrorDetail
    {
        public int RowNo { get; set; }
        public string FieldName { get; set; }
        public string FieldValue { get; set; }
        public string Discrepancy { get; set; }
        public string CellAddress { get; set; }
    }
}

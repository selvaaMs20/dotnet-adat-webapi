namespace ADAT.Application.APIModels
{
    public class CreateCustomFieldReqDto :ErrorResponse
    {
        public int Id { get; set; }

        public string? FieldName { get; set; }

        public string? FieldId { get; set; }
    }
}

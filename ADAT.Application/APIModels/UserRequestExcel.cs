using System.Text.Json.Serialization;

namespace ADAT.Application.APIModels
{
    public class UserRequestExcel
    {
        [JsonPropertyName("userName")]
        public string userName { get; set; }

        [JsonPropertyName("userMailId")]
        public string userMailId { get; set; }

        [JsonPropertyName("PhoneNo")]
        public string phoneNo { get; set; }

        [JsonPropertyName("userTypeId")]
        public int userTypeId { get; set; }

        [JsonPropertyName("privilegeId")]
        public int privilegeId { get; set; }

        [JsonPropertyName("designationId")]
        public int designationId { get; set; }

        [JsonPropertyName("UserInitials")]
        public string userinitials { get; set; }

        [JsonPropertyName("approverId")]
        public string? approverId { get; set; }

        [JsonPropertyName("approverName")]
        public string? approverName { get; set; }
        public int serviceId { get; set; }


    }
}

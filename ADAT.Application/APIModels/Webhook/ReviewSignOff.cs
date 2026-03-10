using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
//using Newtonsoft.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using PnP.Framework.Extensions;

namespace ADAT.Application.APIModels.Webhook
{
    public class ReviewSignOff
    {
        public string? EngagementCode { get; set; }
        public string? DocumentUrl { get; set; }
        public string? UserMailId { get; set; }

        public List<ReviewSignOffDiscrepancies>? Discrepancies { get; set; }

        public List<ReviewSignOffComments>? AfReviewComments { get; set; }
    }

    public class StringArrayToObjectArrayConverter<T> : System.Text.Json.Serialization.JsonConverter<List<T>>
    {
        public override List<T> Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            List<T> result = new List<T>();

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray || reader.TokenType == JsonTokenType.EndArray)
                {
                    return result;
                }

                if (reader.TokenType != JsonTokenType.EndArray && reader.TokenType != JsonTokenType.EndObject)
                {
                    string value = reader.GetString();
                    if (!string.IsNullOrWhiteSpace(value) && value.Contains(":"))
                        result.Add(JsonConvert.DeserializeObject<T>(value));
                }
            }

            return result;
        }

        public override void Write(
            Utf8JsonWriter writer,
            List<T> value,
            JsonSerializerOptions options) =>
                writer.WriteStringValue(JsonConvert.SerializeObject(value));
    }


    public class ReviewSignOffDiscrepancies
    {
        public string? Type { get; set; }
        public int? NoOfSheets { get; set; }
        public int? Count { get; set; }
    }
    public class ReviewSignOffComments
    {
        public Guid? ReviewID { get; set; }
        public string? Comment { get; set; }
        public int? ReviewStatus { get; set; }
        public string? ReviewedUserMailId { get; set; }
        public DateTime? ReviewedTimeStamp { get; set; }
        public List<ReviewSignOffResponses>? AfReviewResponses { get; set; }
    }
    public class ReviewSignOffResponses
    {
        public string? ResponseUserMailId { get; set; }
        public string? ResponseDescription { get; set; }
        public int? Status { get; set; }
        public DateTime? ReviewResponseTimeStamp { get; set; }
    }
}

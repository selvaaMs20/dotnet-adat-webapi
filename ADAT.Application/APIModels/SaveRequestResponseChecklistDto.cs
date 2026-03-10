using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class SaveRequestResponseChecklistDto
    {
        public string engCode { get; set; }
        public int engId { get; set; }
        public string? checklistID { get; set; }
        public string? docId { get; set; }
        public string? checklistName { get; set; }
        //public int? No_Alt_Questions_Conf { get; set; }
        public bool? Applicability { get; set; }
        public bool? complianceStatus { get; set; }
        public string? summaryRemarks { get; set; }
        //public DateTime? Created_Timestamp { get; set; }
        //public string? Created_UserId { get; set; }
        //public DateTime? Last_Modified_Timestamp { get; set; }
        //public string? Last_Modified_UserId { get; set; }

        public string? userId { get; set; }

        public string? Status { get; set; }
        public List<ChecklistQuestionDto>? Questions { get; set; }
        public List<ChecklistAltQuestionDto>? altQuestion { get; set; }
    }

    public class ChecklistQuestionDto
    {
        public string? QID { get; set; }
        //public string? Question_Desc { get; set; }
        //public string? Expected_Response { get; set; }
        public string? selectedResponse { get; set; }
        //public string? Guidance_Note { get; set; }
        public string? Remarks { get; set; }
        public DateTime? createdTimestamp { get; set; }
        public string? createdUserId { get; set; }
        public DateTime? lastModifiedTimestamp { get; set; }
        public string? lastModifiedUserId { get; set; }

        public string? ExpectedResponse { get; set; }
    }

    public class ChecklistAltQuestionDto
    {
        //public string? MastQid { get; set; } = null!;

        public string? altQid { get; set; } = null!;

        //public string? AltQuestionDesc { get; set; } = null!;

        //public string? AltExpectedResponse { get; set; }

        public string? altSelectedResponse { get; set; }

        public string? Remarks { get; set; }

        public string? ExpectedResponse { get; set; }

        public DateTime? createdTimestamp { get; set; }

        public string? createdUserId { get; set; }

        public DateTime? lastModifiedTimestamp { get; set; }

        public string? lastModifiedUserId { get; set; }
    }
}

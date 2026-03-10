using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class ChecklistAltQuestionsDto
    {
        public string? EntityName { get; set; }
        public DateTime? AuditDate { get; set; }

        public string? ChecklistName { get; set; }

        public bool? ComplianceStatus { get; set; }
        public bool? Applicability { get; set; }

        public List<ListQuestion>? QuestionDto { get; set; }



    }

    public class ListAltQuestion
    {
        public string? MastQuestionId { get; set; }

        public string? AltQuestionId { get; set; }

        public string? QuestionName { get; set; }

        public bool? AltExpectedResponse { get; set; }

    }
}

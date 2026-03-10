using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class ChecklistQuestionsDto
    {
        public int? Id { get; set; }
        public string? EntityName { get; set; }
        public DateTime? AuditDate { get; set; }

        public string? ChecklistName { get; set; }

        public bool? ComplianceStatus { get; set; }
        public bool? Applicability { get; set; }


        public string? SummaryRemarks {  get; set; }

        public List<ListQuestion>? QuestionDto { get; set;}



    }

    public class ListQuestion
    {


        public string? QuestionId { get; set; }

        public string? QuestionName { get; set;}

        public string? Notes { get; set; }

        public string? ExpectedResponse { get; set; }

        public string? SelectedResponse { get; set; }

        public string? Remarks { get; set; }

        public bool IsAlternate { get; set; }

        
    }
}

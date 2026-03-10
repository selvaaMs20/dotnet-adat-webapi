using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class SaveResponseChecklistDto
    {
        public int engId { get; set; }
        public string? checklistID { get; set; }
        public string? docId { get; set; }
        public string? checklistName { get; set; }
        public int? noAltQuestionsConf { get; set; }
        public bool? Applicability { get; set; }
        public bool? complianceStatus { get; set; }
        public string? summaryRemarks { get; set; }
        public DateTime? createdTimestamp { get; set; }
        public string? createdUserId { get; set; }
        public DateTime? lastModifiedTimestamp { get; set; }
        public string? lastModifiedUserId { get; set; }

        public string? userId { get; set; }

        public string? Status { get; set; }
        public List<ChecklistQuestionDto>? Questions { get; set; }

        public List<ChecklistAltQuestionDto>? altQuestions { get; set; }

        public List<ChecklistAltQuestionDto> ?checklistAltQuestionDtos { get; set; }
        public string engagementCode { get; internal set; }

        
    }
}

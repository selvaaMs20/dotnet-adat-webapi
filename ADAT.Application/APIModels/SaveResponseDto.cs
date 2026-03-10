using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    //public class SaveResponseDto 
    //{
    //    public string? AltQuestionId { get; set; }
    //    public string? QuestionId { get; set; }
    //    public string? Notes { get; set; }
    //    public string? ChecklistId { get; set; }
    //    public string? Response { get; set; }
    //    public string? Remarks { get; set; }


    //}
    public class SaveResponseDto
    {
        //public List<SaveResponseDto> saveResponseDto { get; set; }

        public string eng_Code { get; set; }

        public string? Doc_Id { get; set; }
        public string? Checklist_ID { get; set; }

        public int Eng_Id { get; set; }

        public string? Checklist_Name { get; set; }

        public bool? Applicability { get; set; }
        public bool? Compliance_Status { get; set; }
        public string? Summary_Remarks { get; set; }

        public string? userId { get; set; }

        public string? Status { get; set; }

        public EngagementAfSignOffDetail signOffDetails { get; set; }

        public List<ChecklistQuestionDto>? Questions { get; set; }
        public List<ChecklistAltQuestionDto>? altquestion { get; set; }

    }
}
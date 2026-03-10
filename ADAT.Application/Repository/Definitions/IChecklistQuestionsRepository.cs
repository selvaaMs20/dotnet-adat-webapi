using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.Repository.Definitions
{
    public interface IChecklistQuestionsRepository
    {
        public APIResponseDTO<ChecklistQuestionsDto> QuestionsByChecklistId(string ChecklistId,string Engcode);
        public APIResponseDTO<SaveResponseChecklistDto> UpsertQuestion(SaveRequestResponseChecklistDto requestResponseChecklistDto);

        public APIResponseDTO<SaveResponseDto> SubmitResponse(SaveResponseDto saveResponseDtos);
    }
}

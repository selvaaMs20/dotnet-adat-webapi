using ADAT.Application.APIModels;
using ADAT.Application.Repository;
using ADAT.Application.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ADAT.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChecklistQuestionsController : ControllerBase
    {
        private readonly IChecklistQuestionsRepository _checklistQuestionsRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public ChecklistQuestionsController(IChecklistQuestionsRepository checklistQuestionsRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _checklistQuestionsRepository = checklistQuestionsRepository ??
                throw new ArgumentNullException(nameof(_checklistQuestionsRepository));
        }

        [HttpGet]
        [Route("QuestionsByChecklistId")]
        public ActionResult QuestionsByChecklistId(string checklistId,string engcode)
        {
            try
            {
                var response = _checklistQuestionsRepository.QuestionsByChecklistId(checklistId,engcode);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPost]
        [Route("UpsertQuestion")]
        public ActionResult UpsertQuestion(SaveRequestResponseChecklistDto requestResponseChecklistDto)
        {
            try
            {
                var response = _checklistQuestionsRepository.UpsertQuestion(requestResponseChecklistDto);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("SubmitResponse")]
        public ActionResult SubmitResponse(SaveResponseDto saveResponseDto)
        {
            try
            {
                var response = _checklistQuestionsRepository.SubmitResponse(saveResponseDto);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

    }
}

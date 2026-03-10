using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Repository.Definitions;
using Microsoft.AspNetCore.Mvc;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrialBalanceController : ControllerBase
    {

        private readonly ITrialBalanceRepository _trialBalanceRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public TrialBalanceController(ITrialBalanceRepository trialBalanceRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _trialBalanceRepository = trialBalanceRepository ??
                throw new ArgumentNullException(nameof(_trialBalanceRepository));
        }

        [HttpGet]
        [Route("GetAllEngagementBranchDetails")]
        public IActionResult GetAllEngBranchDetails(int clientDetailId, string engCode)
        {
            try
            {
                var response = _trialBalanceRepository.GetAllEngBranchDetails(clientDetailId, engCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<List<EngagementBranchDetailResponseDto>>))]
        [Route("UpsertEngagementBranchDetails")]
        public IActionResult UpsertEngBranchDetails(EngBranchDetailDtos engagementBranchDetail)
        {
            try
            {
                var response = _trialBalanceRepository.UpsertEngBranchDetails(engagementBranchDetail);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<List<TBProcessResponseDto>>))]
        [Route("GetTBProcessDetails")]
        public IActionResult GetProcessBranchDetails(string engCode)
        {
            try
            {
                var response = _trialBalanceRepository.GetTBProcessDetails(engCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<List<TBProcessResponseDto>>))]
        [Route("GetBranchDetailsByConsolidateType")]
        public IActionResult GetAllEngBranchDetailsByConsolidateType(string engCode,string consolidateType)
        {
            try
            {
                var response = _trialBalanceRepository.GetBranchDetailsByConsolidateType(engCode, consolidateType);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<string>))]
        [Route("TBStatusUpdate")]
        public IActionResult TBStatusUpdate(TBStatusUpdateDto statusUpdateRequest)
        {
            try
            {
                var response = _trialBalanceRepository.TBStatusUpdate(statusUpdateRequest);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<TBConsolidtaionResponseDto>))]
        [Route("TBConsolidation")]
        public IActionResult TBConsolidation(TBConsolidtaionDto consolidationRequest)
        {
            try
            {
                var response = _trialBalanceRepository.TBConsolidation(consolidationRequest);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<string>))]
        [Route("TBFileMovement")]
        public IActionResult TBFileMovement(TBFileMovementRequestDto tbFileMovement)
        {
            try
            {
                var response = _trialBalanceRepository.TBFileMovement(tbFileMovement);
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

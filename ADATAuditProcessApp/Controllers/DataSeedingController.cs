using ADAT.Application.APIModels;
using ADAT.Application.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Repository.Definitions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static ADAT.Application.APIModels.DataSeedingRepo.ExcelDto;

namespace ADAT.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataSeedingController : ControllerBase
    {
        private readonly IDataSeedingRepository _dataSeedingRepository;
        private readonly APIErrorHelper _aPIErrorHelper;

        public DataSeedingController(IDataSeedingRepository dataSeedingRepository, APIErrorHelper aPIErrorHelper)
        {
            _dataSeedingRepository = dataSeedingRepository;
            _aPIErrorHelper = aPIErrorHelper;
        }

        [HttpPost("GetExtractedData")]
        [ProducesResponseType(typeof(APIResponseDTO<List<ExcelTableDto>>), 200)]

        public async Task<IActionResult> GetExtractedData(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var response = await _dataSeedingRepository.GetExcelDataAsApiResponseAsync(file);
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost("MasterBulkInsert")]
        public async Task<IActionResult> MasterBulkInsert(IFormFile file, string tableName, string uploadBy, string userMailId)
        {
            var response = await _dataSeedingRepository.MasterBulkInsert(file, tableName, uploadBy, userMailId);
            return StatusCode(response.ResponseCode, response);
        }

        
        [HttpPost("MasterBatchBulkInsert")]
        public async Task<IActionResult> MasterBatchBulkInsert(IFormFile file, int batchSize, string tableName, string uploadBy, string userMailId)
        {
            var response = await _dataSeedingRepository.MasterBatchBulkInsert(file, batchSize, tableName,uploadBy,userMailId);
            return StatusCode(response.ResponseCode, response);
        }
    }
}

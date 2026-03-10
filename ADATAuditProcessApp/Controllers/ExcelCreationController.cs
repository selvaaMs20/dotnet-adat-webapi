using ADAT.Application.APIModels;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Repository.Definitions;
using Microsoft.AspNetCore.Mvc;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExcelCreationController : Controller
    {
        private readonly IExcelCreationRepository _excelCreationRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public ExcelCreationController(IExcelCreationRepository excelCreationRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _excelCreationRepository = excelCreationRepository ??
                throw new ArgumentNullException(nameof(_excelCreationRepository));
        }

        [HttpPost]
        [Route("GetEngUabUpExcel")]
        public IActionResult GetEngUabUpExcel(RiskRequestDto riskRequestDto)
        {
            try
            {
                byte[] excelContent = _excelCreationRepository.GetEngUabUpExcel(riskRequestDto);
                if (excelContent == null || excelContent.Length == 0)
                    return Ok("Error");

                string fileName = string.Empty;
                if (riskRequestDto.RiskProcess == Constants.UAB)
                    fileName = "Understanding account balance.xlsx";

                else if (riskRequestDto.RiskProcess == Constants.UP)
                    fileName = "Understanding Process.xlsx";
                //return File(excelContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                return CreateFileResult(excelContent, fileName);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("GetChecklistExcel")]
        public IActionResult GetChecklistExcel(string engagementCode, string checklistId)
        {

             try
            {
                string fileName = string.Empty;
                byte[] excelContent;
                (excelContent, fileName) = _excelCreationRepository.GetChecklistExcel(engagementCode, checklistId);

                return File(excelContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetEngUPUCExcel")]
        public IActionResult GetEngUPUCExcel(string EngCode, string ItemId, string ItemCategory)
        {
            try
            {
                byte[] excelContent = _excelCreationRepository.GetEngUPUCExcel(EngCode, ItemId, ItemCategory);
                return CreateFileResult(excelContent, "Understanding process & control.xlsx");
                //return File(excelContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Understanding process & control.xlsx");
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetEngDIExcel")]
        public IActionResult GetEngDIExcel(string EngCode, string ItemId, string ItemCategory, string ItemName,string ControlId)
        {
            try
            {
                byte[] excelContent = _excelCreationRepository.GetEngDIExcel(EngCode, ItemId, ItemCategory, ItemName, ControlId);
                return CreateFileResult(excelContent, $"Test of D&I_{ControlId}.xlsx");
                // return File(excelContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Test of D&I_{ControlId}.xlsx");
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains(MessageConstant.FileLocked))
                {
                    // Return a custom error message if the file is locked for shared use
                    return BadRequest(MessageConstant.FileLockedError);
                }
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetEngAPAExcel")]
        public IActionResult GetAPAExcel(string EngCode, string ItemId, string ItemCategory, string ItemName)
        {
            try
            {
                byte[] excelContent = _excelCreationRepository.GetAPAExcel(EngCode, ItemId, ItemCategory, ItemName);
                return CreateFileResult(excelContent, "APA.xlsx");
                //return File(excelContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "APA.xlsx");
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("GetEngOEExcel")]
        public IActionResult GetEngOEExcel(string EngCode, string ItemId, string ItemCategory, string ItemName, string ControlId)
        {
            try
            {
                byte[] excelContent = _excelCreationRepository.GetEngOEExcel(EngCode, ItemId, ItemCategory, ItemName, ControlId);
                return CreateFileResult(excelContent, $"Test of OE_{ControlId}.xlsx");
                //return File(excelContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Test of OE_{ControlId}.xlsx");
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("GetEngRAPExcel")]
        public IActionResult GetRAPExcel(string EngCode, string ItemId, string ItemCategory, string ItemName)
        {
            try
            {
                byte[] excelContent = _excelCreationRepository.GetRAPExcel(EngCode, ItemId, ItemCategory, ItemName);
                return CreateFileResult(excelContent, "RAP.xlsx");
                //return File(excelContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "RAP.xlsx");
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("GetEngAPMExcel")]
        public IActionResult GetAPMExcel(string EngCode,string ItemCategory)
        {
            try
            {
                byte[] excelContent = _excelCreationRepository.GetAPMExcel(EngCode,ItemCategory);
                return CreateFileResult(excelContent, "Audit Planning Memerandum.xlsx");
                //return File(excelContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Audit Planning Memerandum.xlsx");
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("GetEngASMExcel")]
        public IActionResult GetASMExcel(string EngCode, string ItemCategory)
        {
            try
            {
                byte[] excelContent = _excelCreationRepository.ASMWorkpaperDetails(EngCode, ItemCategory);
                return CreateFileResult(excelContent, ASMExcelConstants.FileName);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        //[HttpGet]
        //[Route("GetFileFromSPSite")]
        //public IActionResult GetFileFromSPSite(string FilePath)
        //{
        //    try
        //    {
        //        MemoryStream memoryStream = _excelCreationRepository.GetFileFromSPSite(FilePath);
        //        byte[] excelContent = memoryStream.ToArray();
        //        return File(excelContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Test of D&I.xlsx");
        //    }
        //    catch (Exception ex)
        //    {
        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw ex;
        //    }
        //}
        [HttpGet]
        [Route("GetITProcessExcel")]
        public IActionResult GetITProcessExcel(string EngCode, string ItemId, string ItemCategory)
        {
            try
            {
                byte[] excelContent = _excelCreationRepository.GetITProcessExcel(EngCode, ItemId, ItemCategory);
                return CreateFileResult(excelContent, "Understanding IT Landscape.xlsx");
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPost]
        [Route("GetBulkExcelValidation")]
        public IActionResult GetBulkExcelValidation(List<BulkValidationDto> bulkValidation)
        {
            try
            {
                byte[] excelContent = _excelCreationRepository.GetBulkExcelValidation(bulkValidation);
                return CreateFileResult(excelContent, "Bulk Upload Validation.xlsx");
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        private FileResult CreateFileResult(byte[] fileContent, string fileName)
        {
            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

    }
}

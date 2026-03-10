using ADAT.Application.APIModels;

namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface IExcelCreationRepository
    {
        byte[] GetEngUabUpExcel(RiskRequestDto riskRequestDto);

        (byte[],string) GetChecklistExcel(string engagementCode, string checklistId);
        public byte[] GetEngUPUCExcel(string EngCode, string ItemId, string ItemCategory);
        byte[] GetEngDIExcel(string EngCode, string ItemId, string ItemCategory, string ItemName, string ControlId);
        byte[] GetAPAExcel(string EngCode, string ItemId, string ItemCategory, string ItemName);
        byte[] GetEngOEExcel(string EngCode, string ItemId, string ItemCategory, string ItemName, string ControlId);

        byte[] GetRAPExcel(string EngCode, string ItemId, string ItemCategory, string ItemName);
        public byte[] ASMWorkpaperDetails(string Engcode,string ItemCategory);
        byte[] GetITProcessExcel(string EngCode, string ItemId, string ItemCategory);


        public byte[] GetAPMExcel(string EngCode, string ItemCategory);

        public byte[] GetBulkExcelValidation(List<BulkValidationDto> bulkValidation);


        // MemoryStream GetFileFromSPSite(string FilePath);
    }
}

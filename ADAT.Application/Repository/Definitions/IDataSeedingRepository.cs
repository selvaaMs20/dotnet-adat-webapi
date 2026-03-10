using ADAT.Application.APIModels;
using Microsoft.AspNetCore.Http;
using System.Data;
using static ADAT.Application.APIModels.DataSeedingRepo.ExcelDto;

namespace ADAT.Application.Repository.Definitions
{
    public interface IDataSeedingRepository
    {
        Task<DataSet> ReadExcelFileAsync(Stream fileStream);
        Task<APIResponseDTO<List<ExcelTableDto>>> GetExcelDataAsApiResponseAsync(IFormFile file);
        Task<APIResponseDTO<string>> MasterBulkInsert(IFormFile file, string tableName, string uploadBy, string userMailId);
        Task<APIResponseDTO<string>> MasterBatchBulkInsert(IFormFile file, int batchSize, string tableName, string uploadBy, string userMailId);
    }
}

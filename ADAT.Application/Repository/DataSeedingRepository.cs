using ADAT.Application.ADONET.Interface;
using ADAT.Application.APIModels;
using ADAT.Application.Repository.Definitions;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helper.Interface;
using ADATAuditProcessApp.Helpers;
using Azure;
using ExcelDataReader;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using PnP.Core.Services;
using System.Data;
using static ADAT.Application.APIModels.DataSeedingRepo.ExcelDto;

namespace ADAT.Application.Repository
{
    public class DataSeedingRepository : IDataSeedingRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly AppSettings _appSettings;
        private readonly ICommonService _commonService;

        public DataSeedingRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, IOptions<AppSettings> appSettings, ICommonService commonService)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _adatDBContext = adatDBContext;
            _commonService = commonService;
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        public async Task<DataSet> ReadExcelFileAsync(Stream fileStream)
        {
            using (var reader = ExcelReaderFactory.CreateReader(fileStream))
            {
                var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                    {
                        UseHeaderRow = true
                    }
                });

                return result;
            }
        }

        public async Task<APIResponseDTO<List<ExcelTableDto>>> GetExcelDataAsApiResponseAsync(IFormFile file)
        {
            var response = new APIResponseDTO<List<ExcelTableDto>>();
            try
            {
                var dataSet = await ReadExcelFileAsync(file.OpenReadStream());

                var tables = new List<ExcelTableDto>();

                foreach (DataTable table in dataSet.Tables)
                {
                    var rows = new List<ExcelRowDto>();

                    foreach (DataRow row in table.Rows)
                    {
                        var values = row.ItemArray.Select(item => item?.ToString()).ToList();
                        rows.Add(new ExcelRowDto { Values = values });
                    }

                    tables.Add(new ExcelTableDto { TableName = table.TableName, Rows = rows });
                }


                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, MessageConstant.DataRetrievedSuccessMessage);
                response.Result = tables;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public async Task<APIResponseDTO<string>> MasterBulkInsert(IFormFile file, string tableName,string uploadBy, string userMailId)
        {
            var response = new APIResponseDTO<string>();

            string destinationTableName;

            try
            {
                // Step 1: Read Excel file into a DataSet
                var dataSet = await ReadExcelFileAsync(file.OpenReadStream());

                // Step 2: Establish SQL connection
                string connectionString = GetConnectionString();

                // Get the previous row count from the table
                var previousRowCount = await GetRowCountAsync(tableName);

                var uploadTime = DateTime.UtcNow;

                await using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Step 3: Get the DataTable from the DataSet 
                    var dataTable = dataSet.Tables[0];

                    // Step 4: Initialize SqlBulkCopy for bulk upload
                    using (var bulkCopy = new SqlBulkCopy(connection))
                    {
                        // Set the table name based on the provided tableName using switch
                        switch (tableName)
                        {
                            case DataSeedingConstants.BasePackSectionConfigTable:
                                destinationTableName = DataSeedingConstants.BasePackSectionConfigTable;
                                break;
                            case DataSeedingConstants.ConSectionExclusionConfigTable:
                                destinationTableName = DataSeedingConstants.ConSectionExclusionConfigTable;
                                break;
                            case DataSeedingConstants.GenSectionExclusionConfigTable:
                                destinationTableName = DataSeedingConstants.GenSectionExclusionConfigTable;
                                break;
                            case DataSeedingConstants.BasepackSectionDetailsConfigTable:
                                destinationTableName = DataSeedingConstants.BasepackSectionDetailsConfigTable;
                                break;
                            default:
                                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, MessageConstant.InvalidTableNameErrorMessage);
                                return response;
                        }

                        bulkCopy.DestinationTableName = destinationTableName;


                        // Map columns from DataTable to SQL table
                        foreach (DataColumn column in dataTable.Columns)
                        {
                            bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                        }

                        // Step 5: Execute the bulk copy to append data to the existing table
                        await bulkCopy.WriteToServerAsync(dataTable);

                    }

                    // Get the  row count from the table after the seeding 
                    var newRowCount = await GetRowCountAsync(tableName);

                    // Log the data seeding
                    await LogDataSeedingAsync(tableName, file, uploadBy, userMailId, uploadTime, previousRowCount, dataTable.Rows.Count, newRowCount, false, null);


                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, string.Format(MessageConstant.BulkInsertSuccessMessage, dataTable.Rows.Count));

                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public async Task<APIResponseDTO<string>> MasterBatchBulkInsert(IFormFile file, int batchSize, string tableName, string uploadBy, string userMailId)
        {
            var response = new APIResponseDTO<string>();
            string destinationTableName;
            string connectionString = GetConnectionString();

            try
            {
                await using (var connection = new SqlConnection(connectionString))
                {

                    await connection.OpenAsync();

                    var dataSet = await ReadExcelFileAsync(file.OpenReadStream());

                    var dataTable = dataSet.Tables[0];

                    var totalRows = dataTable.Rows.Count;

                    int startRow = 0;

                    // Get the previous row count from the table
                    var previousRowCount = await GetRowCountAsync(tableName);

                    var uploadTime = DateTime.UtcNow;

                    while (startRow < totalRows)
                    {
                        using (var bulkCopy = new SqlBulkCopy(connection))
                        {
                            // Set the table name based on the provided tableName using switch
                            switch (tableName)
                            {
                                case DataSeedingConstants.BasePackSectionConfigTable:
                                    destinationTableName = DataSeedingConstants.BasePackSectionConfigTable;
                                    break;
                                case DataSeedingConstants.ConSectionExclusionConfigTable:
                                    destinationTableName = DataSeedingConstants.ConSectionExclusionConfigTable;
                                    break;
                                case DataSeedingConstants.GenSectionExclusionConfigTable:
                                    destinationTableName = DataSeedingConstants.GenSectionExclusionConfigTable;
                                    break;
                                case DataSeedingConstants.BasepackSectionDetailsConfigTable:
                                    destinationTableName = DataSeedingConstants.BasepackSectionDetailsConfigTable;
                                    break;
                                default:
                                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, MessageConstant.InvalidTableNameErrorMessage);
                                    return response;
                            }

                            bulkCopy.DestinationTableName = destinationTableName;

                            bulkCopy.BatchSize = batchSize;

                            // Define column mappings dynamically
                            ConfigureBulkCopyColumnMappings(bulkCopy, dataTable);

                            var batchTable = dataTable.Clone();

                            // Add rows to batchTable for the current batch
                            for (int i = startRow; i < startRow + batchSize && i < totalRows; i++)
                            {
                                batchTable.ImportRow(dataTable.Rows[i]);
                            }

                            try
                            {
                                // Perform the bulk copy operation
                                await bulkCopy.WriteToServerAsync(batchTable);
                            }
                            catch (Exception ex)
                            {
                                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
                            }
                        }

                        // Move to the next batch 
                        startRow += batchSize;
                    }

                    int newRowCount = await GetRowCountAsync(tableName);

                    // Log the data seeding
                    await LogDataSeedingAsync(tableName, file, uploadBy, userMailId, uploadTime, previousRowCount, totalRows, newRowCount, true, batchSize);

                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, string.Format(MessageConstant.BatchBulkInsertdSuccessMessage, totalRows));

                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }

            return response;
        }

        private void ConfigureBulkCopyColumnMappings(SqlBulkCopy bulkCopy, DataTable dataTable)
        {
            foreach (DataColumn column in dataTable.Columns)
            {
                // Map the columns assuming the column names in the DataTable are identical to those in the SQL Server table
                bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
            }
        }

        private string GetConnectionString()
        {
            return  _adatDBContext.Database.GetDbConnection().ConnectionString;
        }

        private async Task<int> GetRowCountAsync(string tableName)
        {
            int count = 0;

            switch (tableName)
            {
                case DataSeedingConstants.BasePackSectionConfigTable:
                    count = _adatDBContext.MasterAfBasePackSectionConfigs.Count();
                    break;
                case DataSeedingConstants.ConSectionExclusionConfigTable:
                    count = _adatDBContext.MasterAfConSectionExclusionConfigs.Count();
                    break;
                case DataSeedingConstants.GenSectionExclusionConfigTable:
                    count = _adatDBContext.MasterAfGenSectionExclusionConfigs.Count();
                    break;
                case DataSeedingConstants.BasepackSectionDetailsConfigTable:
                    count = _adatDBContext.MasterAfBasePackSectionDetailsConfigs.Count();
                    break;
                default:
                    throw new ArgumentException(MessageConstant.InvalidTableNameErrorMessage);
            }
            return count;
        }

        private async Task LogDataSeedingAsync(string tableName, IFormFile file, string uploadedBy, string userMailId, DateTime uploadTime, int previousRowCount, int rowsInserted, int newRowCount, bool isBatchUpload, int? batchSize)
        {
            var dataSeedingLog = new DataSeedLog
            {
                TableName = tableName,
                FileName = file.FileName,
                UploadedBy = uploadedBy,
                UserMailId = userMailId,
                UploadTime = uploadTime,
                RowsInserted = rowsInserted,
                PreviousRowCount = previousRowCount,
                TotalRows = newRowCount,
                Status = DataSeedingConstants.DataSeedSuccessStatus,
                IsBatchUpload = isBatchUpload,
                BatchSize = batchSize
            };

            _adatDBContext.DataSeedLogs.Add(dataSeedingLog);
            await _adatDBContext.SaveChangesAsync();
        }


    }
}

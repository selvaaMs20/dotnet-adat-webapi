using ADAT.Application.APIModels;
using ADAT.Application.Repository.Definitions;
using ADAT.Domain.DBModels;

using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Repository.Definitions;
using AngleSharp.Dom;
using Microsoft.Extensions.Options;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.News.DataModel;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Spire.Xls;
using System.Drawing;
using System.IO;
using static ADAT.Application.Helper.ToastMessagesConstants;
using Constants = ADATAuditProcessApp.Helper.Constants;
using ExcelHorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment;
using ExcelVerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment;

namespace ADATAuditProcessApp.Repository
{
    public class ExcelCreationRepository : IExcelCreationRepository
    {
        private readonly IChecklistQuestionsRepository _checklistQuestionsRepository;
        private readonly IChecklistResponseRespository _checklistResponseRespository;
        private readonly IRiskRepository _riskRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly ADATDBContext _adatDBContext;
        public readonly AppSettings _appSettings;
        public ExcelCreationRepository(IRiskRepository riskRepository, IChecklistQuestionsRepository checklistQuestionsRepository, IChecklistResponseRespository checklistResponseRespository, APIErrorHelper aPIErrorHelper, ADATDBContext aDATDBContext, IOptions<AppSettings> appSettings)
        {
            _adatDBContext = aDATDBContext;
            _aPIErrorHelper = aPIErrorHelper;
            _appSettings = appSettings.Value;
            _checklistQuestionsRepository = checklistQuestionsRepository ?? throw new ArgumentNullException(nameof(checklistQuestionsRepository));
            _checklistResponseRespository = checklistResponseRespository ?? throw new ArgumentNullException(nameof(checklistResponseRespository));
            _riskRepository = riskRepository ??
                throw new ArgumentNullException(nameof(_riskRepository));
        }

        public byte[] GetEngUabUpExcel(RiskRequestDto riskRequestDto)
        {
            byte[] excelContent = new byte[] { };
            try
            {
                EngagementUabUpResponseDto engagementUabUpResponseDto = _riskRepository.GetEngUabUp(riskRequestDto);
                EngagementDetail engagementDetails = GetEngagementDetailsByEngCode(riskRequestDto.EngCode);
                if (engagementUabUpResponseDto.EngagementFsUabUpDtos != null && engagementUabUpResponseDto.EngagementFsUabUpDtos.Count > 0)
                {
                    if (riskRequestDto.RiskProcess == Constants.UAB)
                    {
                        excelContent = CreateUabExcel(engagementUabUpResponseDto, engagementDetails);

                    }
                    var FolderPathName = FindFolderPathName(engagementDetails, riskRequestDto.ItemId, Constants.UC);
                    //Uploading Excel in SP Site and Save Path in DB
                    string FilePath = UploadExcelToSPSiteAndSavePath(engagementDetails.AuditFirmClientDetailsId, riskRequestDto.EngCode, riskRequestDto.ItemId, null, riskRequestDto.RiskProcess, FolderPathName, excelContent);

                }
                return excelContent;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        private byte[] CreateUabExcel(EngagementUabUpResponseDto engagementUabUpResponseDto, EngagementDetail engagementDetail)
        {
            string EngCode = "";
            if (engagementUabUpResponseDto.EngagementFsUabUpDtos != null && engagementUabUpResponseDto.EngagementFsUabUpDtos.Count > 0)
            {
                EngCode = engagementUabUpResponseDto.EngagementFsUabUpDtos[0].EngCode;
            }
            ExcelPackage.LicenseContext = LicenseContext.Commercial;
            ExcelDataStyle excelDataStyle = new ExcelDataStyle();
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Understanding account balance");
                worksheet.Protection.IsProtected = true;
                worksheet.Protection.SetPassword(_appSettings.ExcelPassword);
                RemoveExcelBorder(worksheet);
                Dictionary<int, double> columnWidths = new Dictionary<int, double>()
                {
                    {1,4 },
                    {2,29.7 },
                    {3,22.3 },
                    {4,34.4 },
                    {5,24.9 },
                    {6,18.9 },
                    {7,22.7 },
                    {8,20.4 },
                    {9,19.7 },
                    {10,18.9 }
                };


                worksheet.Cells[1, 2].Value = $"Engagement code: {EngCode}";
                worksheet.Cells[2, 2].Value = "Audit for the year ended " + GetFormattedAuditYear(engagementDetail?.PeriodEnd);
                excelDataStyle = new ExcelDataStyle { FontBold = true, CellsFontColor = "#0070C0", FontName = "Verdana", FontSize = 9 };
                ApplyStylesToCellsRange(worksheet.Cells[1, 2, 2, 2], excelDataStyle);

                worksheet.Cells[4, 2].Value = $"Section Name: {engagementUabUpResponseDto.EngagementFsUabUpDtos[0]?.ItemName}";
                worksheet.Cells[5, 2].Value = $"Step: Understanding the account balance";
                excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = "Verdana", FontSize = 9 };
                ApplyStylesToCellsRange(worksheet.Cells[4, 2, 5, 2], excelDataStyle);

                MergeRowsAndColumns(worksheet, 7, 2, 7, 8);
                worksheet.Cells[7, 2].RichText.Add("The auditor is required to assess the risk of material misstatements when performing their audits. In identifying the risk of material misstatements, the auditor understands the account balance and the internal control process relating to such account balance to identify risk factors that may be noted when gaining such understanding. For the identified risk factors, the auditor shall identify the risk of material misstatement, the account balances and assertions impacted by such risk and plan and perform control testing and substantive procedures to mitigate such risk. The auditor is required to document the response given for each of the understanding below. The auditor can also add any additional questions relating to understanding the account balance, add risks that are not previously identified below, based on the facts and circumstances applicable to the audit engagement.");
                var boldText = worksheet.Cells[7, 2].RichText.Add("\r\nNote- Confirm the summary of the discussion of understanding of the account balance along with the process and controls in writing (via e-mail) with the Entity personnel by sharing the details of such discussion with them and include the e-mail copy as an audit evidence for the discussions held. In case the process notes are provided by the Entity, in such case minutes of discussion of the account balance should be maintained as part of audit documentation along with copies of such process notes. ");
                boldText.Bold = true;

                excelDataStyle = new ExcelDataStyle
                {
                    ExcelFillStylePattern = ExcelFillStyle.Solid,
                    CellsBgColor = "#D9D9D9",
                    FontName = "Verdana",
                    FontSize = 9,
                    WrapText = true,
                    BorderStyle = ExcelBorderStyle.Thin,
                    BorderColor = "#000000"
                };
                ApplyStylesToCellsRange(worksheet.Cells[7, 2, 7, 8], excelDataStyle);

                worksheet.Row(7).Height = 122.4;


                foreach (var engagementFsUab in engagementUabUpResponseDto.EngagementFsUabUpDtos)
                {
                    int questionHeadingRowNo = worksheet.Dimension.End.Row + 2;
                    worksheet.Cells[questionHeadingRowNo, 2].Value = engagementFsUab.QuestionId;
                    worksheet.Cells[questionHeadingRowNo, 3].Value = engagementFsUab.QuestionName;
                    MergeRowsAndColumns(worksheet, questionHeadingRowNo, 3, questionHeadingRowNo, 8);
                    worksheet.Cells[questionHeadingRowNo, 9].Value = "Process ID";
                    worksheet.Cells[questionHeadingRowNo, 10].Value = "Process Name";
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#73AF00",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(worksheet.Cells[questionHeadingRowNo, 2, questionHeadingRowNo, 10], excelDataStyle);
                    SetRowHeightForMergedCells(worksheet, questionHeadingRowNo, 3, 8, columnWidths);

                    foreach (var process in engagementFsUab.EngProcessDetailResponseDtos)
                    {
                        int processRowNo = worksheet.Dimension.End.Row + 1;

                        worksheet.Cells[processRowNo, 9].Value = process.ProcessId;
                        worksheet.Cells[processRowNo, 10].Value = process.ProcessName;
                        excelDataStyle = new ExcelDataStyle
                        {
                            ExcelFillStylePattern = ExcelFillStyle.Solid,
                            CellsBgColor = "#D9D9D9",
                            FontName = "Verdana",
                            FontSize = 9,
                            WrapText = true,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000"
                        };
                        ApplyStylesToCellsRange(worksheet.Cells[processRowNo, 9, processRowNo, 10], excelDataStyle);
                    }

                    worksheet.Cells[questionHeadingRowNo + 1, 2].Value = engagementFsUab.Response;
                    worksheet.Cells[questionHeadingRowNo + 1, 2, questionHeadingRowNo + engagementFsUab.EngProcessDetailResponseDtos.Count(), 8].Merge = true;
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(worksheet.Cells[questionHeadingRowNo + 1, 2, questionHeadingRowNo + engagementFsUab.EngProcessDetailResponseDtos.Count(), 8], excelDataStyle);
                    SetRowHeightForMergedCells(worksheet, questionHeadingRowNo + 1, 2, 8, columnWidths);
                    //Risk
                    int RiskHeadingRowNo = worksheet.Dimension.End.Row + 2;
                    worksheet.Cells[RiskHeadingRowNo, 2].Value = "Process ID";
                    worksheet.Cells[RiskHeadingRowNo, 3].Value = "Risk ID";
                    worksheet.Cells[RiskHeadingRowNo, 4].Value = "Description of risk";
                    worksheet.Cells[RiskHeadingRowNo, 5].Value = "FS Level assigned to (GL Description/FS Notes/FS Lines)";
                    worksheet.Cells[RiskHeadingRowNo, 6].Value = "Branch/ Division/Unit \r\n(applicable to HO, if left blank or unless stated otherwise)";
                    worksheet.Cells[RiskHeadingRowNo, 7].Value = "Assertion Classification List";
                    worksheet.Cells[RiskHeadingRowNo, 8].Value = "Whether risk of material misstatement (Yes/No)";
                    worksheet.Cells[RiskHeadingRowNo, 9].Value = "Justification if the risk is not a risk of material misstatement";
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Center,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(worksheet.Cells[RiskHeadingRowNo, 2, RiskHeadingRowNo, 9], excelDataStyle);

                    foreach (var risk in engagementFsUab.engagementFsRiskDtos)
                    {
                        string Assertions = string.Empty, FSLevelAssignedTo = string.Empty, Branch = string.Empty;
                        if (risk.EngRiskAssertionsDtos != null && risk.EngRiskAssertionsDtos.Count() > 0)
                        {
                            Assertions = string.Join(",", risk.EngRiskAssertionsDtos.Where(k => k.AssertionName != null).Select(k => k.AssertionName + "-" + k.ClassificationName).ToArray());
                        }
                        if (risk.EngagementBranchDetailDtos != null && risk.EngagementBranchDetailDtos.Count() > 0)
                        {
                            Branch = string.Join(",", risk.EngagementBranchDetailDtos.Where(k => k.BranchLocation != null).Select(k => k.BranchLocation).ToArray());
                        }
                        if (risk.FSLevelAssignedSectionDtos != null && risk.FSLevelAssignedSectionDtos.Count() > 0)
                        {
                            FSLevelAssignedTo = string.Join(",", risk.FSLevelAssignedSectionDtos.Where(k => k.ItemName != null).Select(k => k.ItemName).ToArray());
                        }
                        int processRowNumber = worksheet.Dimension.End.Row + 1;
                        worksheet.Cells[processRowNumber, 2].Value = risk.ProcessId;
                        worksheet.Cells[processRowNumber, 3].Value = risk.RiskId;
                        worksheet.Cells[processRowNumber, 4].Value = risk.RiskDescription;
                        worksheet.Cells[processRowNumber, 5].Value = FSLevelAssignedTo;
                        worksheet.Cells[processRowNumber, 6].Value = Branch;
                        worksheet.Cells[processRowNumber, 7].Value = Assertions;
                        worksheet.Cells[processRowNumber, 8].Value = risk.Rommflag == true ? "Yes" : risk.Rommflag == false ? "No" : "";
                        worksheet.Cells[processRowNumber, 9].Value = risk.Justification;
                        excelDataStyle = new ExcelDataStyle
                        {
                            FontSize = 9,
                            FontName = "Verdana",
                            WrapText = true,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000"
                        };
                        ApplyStylesToCellsRange(worksheet.Cells[processRowNumber, 2, processRowNumber, 9], excelDataStyle);
                    }

                }
                worksheet.Cells.AutoFitColumns();
                worksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                SetColumnWidth(worksheet, columnWidths);
                return package.GetAsByteArray();
            }
        }

        public (byte[], string) GetChecklistExcel(string engagementCode, string checklistId)
        {
            byte[] excelContent = new byte[] { };
            try
            {
                EngagementDetail engagementDetails = GetEngagementDetailsByEngCode(engagementCode);
                // Fetch data from repositories
                ChecklistQuestionsDto checklistQuestions = _checklistQuestionsRepository.QuestionsByChecklistId(checklistId, engagementCode)?.Result;
                checkListResponseListDto checklistResponse = _checklistResponseRespository.ChecklistbyEngcode(engagementCode)?.Result.Result;

                //var checklistResponseApi = _checklistResponseRespository.ChecklistbyEngcode(engagementCode)?.Result;
                //var checklistResponse = checklistResponseApi?.Result;

                // Create the Excel file
                excelContent = CreateChecklistExcel(checklistQuestions, checklistResponse, checklistId);

                // Upload the Excel file to SP Site and save path in DB
                string fileName = "";
                string filePath = "";
                (filePath, fileName) = UploadChecklistExcel(engagementDetails.AuditFirmClientDetailsId, checklistResponse.engCode, checklistId, excelContent); // Specify your desired path here

                // Write the Excel file to the specified path
                // System.IO.File.WriteAllBytes(filePath, excelContent);

                return (excelContent, fileName);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);

                throw;
            }
        }



        private byte[] CreateChecklistExcel(ChecklistQuestionsDto checklistQuestions, checkListResponseListDto checklistResponse, string checklistId)
        {
            ExcelPackage.LicenseContext = LicenseContext.Commercial;
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Checklist");
                worksheet.Protection.IsProtected = true;
                worksheet.Protection.SetPassword(_appSettings.ExcelPassword);

                // Set up worksheet formatting and headers
                worksheet.Cells.Style.Font.Name = ExcelColorDesign.FontName;
                worksheet.Cells.Style.Font.Size = ExcelColorDesign.FontSize;


                worksheet.Cells[2, 2].Value = "Name of the Entity:";
                worksheet.Cells[2, 3].Value = checklistQuestions.EntityName;
                worksheet.Cells[2, 2].Style.Font.Bold = true;
                worksheet.Cells[2, 3].Style.Font.Bold = true;

                worksheet.Cells[3, 2].Value = "Engagement Code:";
                worksheet.Cells[3, 3].Value = checklistResponse.engCode;
                worksheet.Cells[3, 2].Style.Font.Bold = true;
                worksheet.Cells[3, 3].Style.Font.Bold = true;


                worksheet.Cells[4, 2].Value = "Period End Date:";
                worksheet.Cells[4, 3].Value = checklistQuestions.AuditDate;
                worksheet.Cells[4, 3].Style.Numberformat.Format = Constants.FormattedDateString;
                worksheet.Cells[4, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                worksheet.Cells[4, 2].Style.Font.Bold = true;
                worksheet.Cells[4, 3].Style.Font.Bold = true;

            

                worksheet.Cells[6, 2].Value = "Checklist Name:";
                worksheet.Cells[6, 3].Value = checklistQuestions.ChecklistName;
                worksheet.Cells[6, 2].Style.Font.Bold = true;
                worksheet.Cells[6, 3].Style.Font.Bold = true;

                worksheet.Cells[7, 2].Value = "Compliance Status:";
                worksheet.Cells[7, 3].Value = checklistQuestions.ComplianceStatus.HasValue ? (checklistQuestions.ComplianceStatus.Value ? "Yes" : "No"): "N/A";
                worksheet.Cells[7, 2].Style.Font.Bold = true;
                worksheet.Cells[7, 3].Style.Font.Bold = true;

                // Align the compliance status value to the left
                worksheet.Cells[7, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;





                worksheet.Cells[8, 2].Value = "Prepared By:";
                worksheet.Cells[8, 2].Style.Font.Bold = true;
                // worksheet.Cells[8, 3].Value = checklistResponse.sectionDetail[0].checklists[0].preparerSignoff.Last();
                worksheet.Cells[8, 3].Value = checklistResponse.sectionDetail
                 .SelectMany(section => section.checklists)
                 .Where(checklist => checklist.checklistId == checklistId)
                 .SelectMany(checklist => checklist.preparerSignoff)
                 .LastOrDefault();

                //var preparerSignoffTimestamp = checklistResponse.sectionDetail[0].checklists[0].preparerSignoffTimestamp.Last(); 
                //if (preparerSignoffTimestamp is DateTime preparerDate)
                //{
                //    worksheet.Cells[8, 4].Value = preparerDate.ToString("dd-MM-yyyy");
                //}

                worksheet.Cells[8, 4].Value = checklistResponse.sectionDetail
                .SelectMany(section => section.checklists)
                .Where(checklist => checklist.checklistId == checklistId)
                .SelectMany(checklist => checklist.preparerSignoffTimestamp)
                .LastOrDefault()?.ToString(Constants.FormattedDateString);


                //worksheet.Cells[8, 4].Value = checklistResponse.checklistResponse[0].preparerSignoffTimestamp.Last();
                //worksheet.Cells[8, 4].Style.Numberformat.Format = "dd-mm-yyyy";

                worksheet.Cells[9, 2].Value = "Reviewed By:";
                worksheet.Cells[9, 2].Style.Font.Bold = true;
                //worksheet.Cells[9, 3].Value = checklistResponse.sectionDetail[0].checklists[0].reviewerSignoff.Last();
                worksheet.Cells[9, 3].Value = checklistResponse.sectionDetail
                .SelectMany(section => section.checklists)
                .Where(checklist => checklist.checklistId == checklistId)
                .SelectMany(checklist => checklist.reviewerSignoff)
                .LastOrDefault();

                // worksheet.Cells[9, 4].Value = checklistResponse.sectionDetail[0].checklists[0].reviewerSignoffTimestamp.Last();
                worksheet.Cells[9, 4].Value = checklistResponse.sectionDetail
                 .SelectMany(section => section.checklists)
                 .Where(checklist => checklist.checklistId == checklistId)
                 .SelectMany(checklist => checklist.reviewerSignoffTimestamp)
                 .LastOrDefault()?.ToString(Constants.FormattedDateString);


                worksheet.Cells[9, 4].Style.Numberformat.Format = Constants.FormattedDateString;

                // Table headers
                worksheet.Cells[12, 2].Value = "Question ID";
                worksheet.Cells[12, 3].Value = "Question";
                worksheet.Cells[12, 4].Value = "Response";
                worksheet.Cells[12, 5].Value = "Remarks";

                // Populate the table
                int row = 13;
                foreach (var response in checklistQuestions.QuestionDto)
                {
                    worksheet.Cells[row, 2].Value = response.QuestionId;
                    worksheet.Cells[row, 3].Value = response.QuestionName;
                    worksheet.Cells[row, 3].Style.WrapText = true;
                    worksheet.Cells[row, 4].Value = response.SelectedResponse;
                    worksheet.Cells[row, 5].Value = response.Remarks;
                    row++;
                }

                worksheet.Column(3).Width=90; 
                worksheet.Column(2).AutoFit();
                worksheet.Column(4).AutoFit();
                worksheet.Column(5).Width = 60 ;


                // Apply styles
                var headerUpperCells = worksheet.Cells[11, 2, 11, 5];
                worksheet.Cells[11, 2, 11, 5].Merge = true;
                headerUpperCells.Style.Fill.PatternType = ExcelFillStyle.Solid;
                headerUpperCells.Style.Fill.BackgroundColor.SetColor(Color.LightGreen);

                var headerCells = worksheet.Cells[12, 2, 12, 5];
                // Center-align the text in row 12
                worksheet.Cells[12, 2, 12, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                headerCells.Style.Font.Bold = true;
                headerCells.Style.Fill.PatternType = ExcelFillStyle.Solid;
                headerCells.Style.Fill.BackgroundColor.SetColor(Color.DarkBlue);
                headerCells.Style.Font.Color.SetColor(Color.White);
                headerCells.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                //worksheet.Cells.AutoFitColumns();
                worksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                // Apply border to the table from row 11 to the last populated row
                var tableRange = worksheet.Cells[11, 2, row - 1, 5];
                tableRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                tableRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                tableRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                tableRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                // Add "Conclusion" and "Remarks" two lines after the last populated row
                worksheet.Cells[row + 1, 2].Value = "Conclusion";
                worksheet.Cells[row + 2, 2].Value = "Remarks (if non-compliant)";
                worksheet.Cells[row + 2, 3].Value = checklistQuestions.SummaryRemarks;

                // Apply styles to the new cells               
                var conclusionCell = worksheet.Cells[row + 1, 2];
                var blankCell = worksheet.Cells[row + 1, 3];
                var remarksLabelCell = worksheet.Cells[row + 2, 2];
                var remarksValueCell = worksheet.Cells[row + 2, 3];

                // Set background color
                blankCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                blankCell.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#D9D9D9"));
                conclusionCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                conclusionCell.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#D9D9D9"));
                remarksLabelCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                remarksLabelCell.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#D9D9D9"));
                remarksValueCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                remarksValueCell.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#D9D9D9"));

                // Set borders
                conclusionCell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                conclusionCell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                conclusionCell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                conclusionCell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                blankCell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                blankCell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                blankCell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                blankCell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                remarksLabelCell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                remarksLabelCell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                remarksLabelCell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                remarksLabelCell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                remarksValueCell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                remarksValueCell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                remarksValueCell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                remarksValueCell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                return package.GetAsByteArray();
            }
        }




        public byte[] GetEngDIExcel(string EngCode, string ItemId, string ItemCategory, string ItemName, string ControlId)
        {
            byte[] excelContent = new byte[] { };
            try
            {
                EngagementDetail engagementDetails = GetEngagementDetailsByEngCode(EngCode);
                ExcelDataStyle excelDataStyle = new ExcelDataStyle();
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                DIExcelDto dIExcelDto = _riskRepository.GetDIExcel(EngCode, ItemId, ItemCategory, ControlId);

                ExcelPackage packageForExistingExcel = null;
                ExcelWorksheets existingWorkSheets = null;
                var FolderPathName = FindFolderPathName(engagementDetails, ItemId, Constants.D_I);
                MemoryStream memoryStream = GetEngWorkpaperFromSPSite(EngCode, engagementDetails.AuditFirmClientDetailsId, null, ControlId, Constants.DI, $"{FolderPathName.DocmentName}_{ControlId}.xlsx");

                if (memoryStream.Length > 0)
                {
                    packageForExistingExcel = new ExcelPackage(memoryStream);
                    existingWorkSheets = packageForExistingExcel.Workbook.Worksheets;
                }

                using (var package = new ExcelPackage())
                {
                    var riskWorksheet = package.Workbook.Worksheets.Add("Risks");
                    riskWorksheet.Protection.IsProtected = true;
                    riskWorksheet.Protection.SetPassword("Athen@2023");
                    RemoveExcelBorder(riskWorksheet);
                    Dictionary<int, double> riskColumnWidths = new Dictionary<int, double>()
                     {
                                                                    {1,6 },
                                                                    {2,28 },
                                                                    {3,45},
                                                                    {4,24.9},
                                                                    {5,22.7},
                                                                    {6,19.7},
                     };

                    MergeRowsAndColumns(riskWorksheet, 2, 3, 2, 4);
                    riskWorksheet.Cells[2, 1].Value = "1";
                    riskWorksheet.Cells[2, 2].Value = "Control ID";
                    riskWorksheet.Cells[2, 3].Value = dIExcelDto.ControlId;


                    MergeRowsAndColumns(riskWorksheet, 3, 3, 3, 4);
                    riskWorksheet.Cells[3, 1].Value = "2";
                    riskWorksheet.Cells[3, 2].Value = "Control description";
                    riskWorksheet.Cells[3, 3].Value = dIExcelDto.ControlDescription;

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        HorizontalAlignment = ExcelHorizontalAlignment.Right,
                        BorderStyle = ExcelBorderStyle.None
                    };
                    ApplyStylesToCellsRange(riskWorksheet.Cells[2, 1, 3, 1], excelDataStyle);

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#002C6E"
                    };
                    ApplyStylesToCellsRange(riskWorksheet.Cells[2, 2, 3, 2], excelDataStyle);

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(riskWorksheet.Cells[2, 3, 3, 4], excelDataStyle);


                    MergeRowsAndColumns(riskWorksheet, 5, 2, 5, 4);
                    riskWorksheet.Cells[5, 2].Value = "Risks relevant to this control";


                    riskWorksheet.Cells[6, 2].Value = "Risk ID";
                    riskWorksheet.Cells[6, 3].Value = "Risk Description";
                    riskWorksheet.Cells[6, 4].Value = "FS Level assigned to (GL Description/FS Notes/FS Lines)";
                    riskWorksheet.Cells[6, 5].Value = "Assertion";
                    riskWorksheet.Cells[6, 6].Value = "Risk of Material Misstatement Due to Fraud?";

                    excelDataStyle = new ExcelDataStyle
                    {
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#F8CBAD",
                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(riskWorksheet.Cells[5, 2, 5, 4], excelDataStyle);
                    excelDataStyle.FontBold = false;
                    ApplyStylesToCellsRange(riskWorksheet.Cells[6, 2, 6, 6], excelDataStyle);

                    int riskRowIndex = 6;
                    int riskCount = 0;
                    foreach (var risk in dIExcelDto.DIRiskDetails)
                    {
                        riskRowIndex += 1;
                        riskCount += 1;
                        string Assertions = string.Empty, FSLevelAssignedTo = string.Empty;
                        if (risk.EngRiskAssertionsDtos != null && risk.EngRiskAssertionsDtos.Count() > 0)
                        {
                            Assertions = string.Join(",", risk.EngRiskAssertionsDtos.Where(k => k.AssertionName != null).Select(k => k.AssertionName + "-" + k.ClassificationName).ToArray());
                        }
                        if (risk.FsLevelAssignedSectionDtos != null && risk.FsLevelAssignedSectionDtos.Count() > 0)
                        {
                            FSLevelAssignedTo = string.Join(",", risk.FsLevelAssignedSectionDtos.Where(k => k.ItemName != null).Select(k => k.ItemName).ToArray());
                        }

                        riskWorksheet.Cells[riskRowIndex, 1].Value = riskCount;
                        riskWorksheet.Cells[riskRowIndex, 2].Value = risk.RiskId;
                        riskWorksheet.Cells[riskRowIndex, 3].Value = risk.RommDescription;
                        riskWorksheet.Cells[riskRowIndex, 4].Value = FSLevelAssignedTo;
                        riskWorksheet.Cells[riskRowIndex, 5].Value = Assertions;
                        riskWorksheet.Cells[riskRowIndex, 6].Value = risk.IsRiskFraud == true ? "Yes" : risk.IsRiskFraud == false ? "No" : "";
                        excelDataStyle = new ExcelDataStyle
                        {
                            FontName = "Verdana",
                            FontSize = 9,
                            WrapText = true,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#111111"
                        };
                        ApplyStylesToCellsRange(riskWorksheet.Cells[riskRowIndex, 2, riskRowIndex, 6], excelDataStyle);
                    }

                    riskWorksheet.Cells.AutoFitColumns();
                    riskWorksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    SetColumnWidth(riskWorksheet, riskColumnWidths);

                    ExcelWorksheet existingWorksheet = null;
                    if (existingWorkSheets != null)
                    {
                        existingWorksheet = existingWorkSheets.FirstOrDefault(k => k.Name == "Control_Id");
                    }
                    var controlWorksheet = package.Workbook.Worksheets.Add("Control_Id");
                    controlWorksheet.Protection.IsProtected = true;
                    controlWorksheet.Protection.SetPassword("Athen@2023");
                    RemoveExcelBorder(controlWorksheet);
                    Dictionary<int, double> controlColumnWidths = new Dictionary<int, double>()
                                                                {
                                                                    {1,6 },
                                                                    {2,80 },
                                                                    {3,45},
                                                                    {4,45},
                                                                };
                    controlWorksheet.Cells[1, 2].Value = EngCode;
                    controlWorksheet.Cells[2, 2].Value = "Audit for the year ended " + GetFormattedAuditYear(engagementDetails?.PeriodEnd);
                    excelDataStyle = new ExcelDataStyle { FontBold = true, CellsFontColor = "#0070C0", FontName = "Verdana", FontSize = 9 };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[1, 2, 2, 2], excelDataStyle);

                    controlWorksheet.Cells[4, 2].Value = "Test of controls- Design and Implementation";
                    controlWorksheet.Cells[5, 2].Value = "Guidance";
                    excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = "Verdana", FontSize = 9 };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[4, 2, 5, 2], excelDataStyle);

                    MergeRowsAndColumns(controlWorksheet, 7, 2, 7, 4);

                    controlWorksheet.Cells[7, 2].Value = "A control will necessarily be considered as 'relevant for the audit' if the control addresses a significant risk/ fraud risk, or is an automated control, or is relating to a population where the size of such population in terms of numbers is significant.";
                    excelDataStyle = new ExcelDataStyle
                    {
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#FFF2CC",
                        FontBold = false,
                        FontName = "Verdana",
                        FontSize = 9,
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[7, 2, 7, 4], excelDataStyle);
                    controlWorksheet.Row(7).Height = 32;

                    MergeRowsAndColumns(controlWorksheet, 10, 3, 10, 4);
                    controlWorksheet.Cells[10, 1].Value = "1";
                    controlWorksheet.Cells[10, 2].Value = "Control ID";
                    controlWorksheet.Cells[10, 3].Value = dIExcelDto.ControlId;


                    MergeRowsAndColumns(controlWorksheet, 11, 3, 11, 4);
                    controlWorksheet.Cells[11, 1].Value = "2";
                    controlWorksheet.Cells[11, 2].Value = "Control description";
                    controlWorksheet.Cells[11, 3].Value = dIExcelDto.ControlDescription;

                    MergeRowsAndColumns(controlWorksheet, 12, 3, 12, 4);
                    controlWorksheet.Cells[12, 1].Value = "3";
                    var controlRelevantDtls = controlWorksheet.Cells[12, 2].RichText.Add("Is this control relevant control for purpose of audit ");
                    controlRelevantDtls.Color = Color.White;
                    controlRelevantDtls.FontName = "Verdana";
                    controlRelevantDtls.Size = 9;
                    controlRelevantDtls.Bold = true;

                    var note = controlWorksheet.Cells[12, 2].RichText.Add("\r\n(This question will not populate if IFCoFR reporting is applicable or control reliance is selected as 'Yes' for audit/specific account balance)\r\n(If response to this question is 'NO' then the responses for the below rows can be greyed out)");
                    note.Bold = true;
                    note.FontName = "Verdana";
                    note.Size = 9;
                    note.Color = Color.Red;
                    controlWorksheet.Cells[12, 3].Value = GetValueFromExistingWorkSheet(existingWorksheet, 12, 3);


                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        HorizontalAlignment = ExcelHorizontalAlignment.Right,
                        BorderStyle = ExcelBorderStyle.None
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[10, 1, 12, 1], excelDataStyle);

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#002C6E"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[10, 2, 12, 2], excelDataStyle);

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[10, 3, 12, 4], excelDataStyle);

                    controlWorksheet.Cells[14, 2].Value = "Testing comprehensiveness of the control description";
                    controlWorksheet.Cells[14, 3].Value = "Conclusion (Yes/ No/ Not Applicable)";
                    controlWorksheet.Cells[14, 4].Value = "Remarks, if Not Applicable";

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[14, 2, 14, 4], excelDataStyle);

                    controlWorksheet.Cells[15, 2].Value = "1. Completeness - Does the control description evidence the operation of the control on every transaction, the control relates to.";
                    controlWorksheet.Cells[16, 2].Value = "2. Occurrence- Does the control description describe the evidence that the control was performed ";
                    controlWorksheet.Cells[17, 2].Value = "3. Accuracy- Does the control description evidence that the control when performed fully addresses the risk to which the control relates to";
                    controlWorksheet.Cells[18, 2].Value = "4. Cut-off- Does the control description evidence the performance of the control before the transaction/ event occur or before it impacts the financial statements";
                    controlWorksheet.Cells[19, 2].Value = "5. Access and control- Is the control being performed by the appropriate person (i.e. competent and person who is not conflicted)";

                    excelDataStyle = new ExcelDataStyle
                    {
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#FFF2CC",
                        FontBold = false,
                        FontName = "Verdana",
                        FontSize = 9,
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[15, 2, 19, 2], excelDataStyle);

                    for (int i = 15; i <= 19; i++)
                    {
                        controlWorksheet.Cells[i, 3].Value = GetValueFromExistingWorkSheet(existingWorksheet, i, 3);
                        controlWorksheet.Cells[i, 4].Value = GetValueFromExistingWorkSheet(existingWorksheet, i, 4);
                    }

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontBold = false,
                        FontName = "Verdana",
                        FontSize = 9,
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[15, 3, 19, 4], excelDataStyle);

                    FrameDIContent(controlWorksheet, 21, "1", "To appropriately evaluate the design of relevant controls, the auditor considers the following elements: [Refer Para IG 11.4 of IFC GN]", GetValueFromExistingWorkSheet(existingWorksheet, 21, 3));
                    FrameDIContent(controlWorksheet, 22, "1.1", "Nature and significance of the risks of material misstatement addressed by the control", GetValueFromExistingWorkSheet(existingWorksheet, 22, 3));
                    FrameDIContent(controlWorksheet, 23, "1.2", "Characteristics or details of the control", GetValueFromExistingWorkSheet(existingWorksheet, 23, 3));
                    FrameDIContent(controlWorksheet, 24, "1.3", "Factors to determine whether the control is appropriately designed, refer below: [Refer Para IG 11.5 to 11.11 of IFC GN]", GetValueFromExistingWorkSheet(existingWorksheet, 24, 3));

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#002C6E"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[21, 2, 24, 2], excelDataStyle);

                    FrameDIContent(controlWorksheet, 25, "1.3.1", "Appropriateness of the Control and its Correlation to the Risk/Assertion", GetValueFromExistingWorkSheet(existingWorksheet, 25, 3));
                    FrameDIContent(controlWorksheet, 26, "", "When determining appropriateness, a control that functions to prevent or detect misstatements should be more precise to mitigate the risk and address the related assertion. A control that is indirectly related to an assertion normally is less likely to prevent or detect misstatements in the assertion than a control that is directly related to an assertion. It is important that the assessment be applied for each risk/assertion that a control addresses.", GetValueFromExistingWorkSheet(existingWorksheet, 26, 3));

                    FrameDIContent(controlWorksheet, 27, "1.3.2", "Appropriateness of the control considering the nature and significance of the risk", GetValueFromExistingWorkSheet(existingWorksheet, 27, 3));
                    FrameDIContent(controlWorksheet, 28, "", "The greater the significance of the risk, the more precise the controls are expected to be.", GetValueFromExistingWorkSheet(existingWorksheet, 28, 3));

                    FrameDIContent(controlWorksheet, 29, "1.3.3", "Frequency and consistency with which the control is performed", GetValueFromExistingWorkSheet(existingWorksheet, 29, 3));
                    FrameDIContent(controlWorksheet, 30, "", "A control that is performed routinely and consistently is generally more precise than one performed sporadically. A review control that has clearly defined procedures and which is designed to be performed each quarter would be more precise than a review control that has undefined process steps and which is performed infrequently or on an ad-hoc basis. Similarly, when general IT controls are effective, an automated control is expected to operate more consistently than a manual control.", GetValueFromExistingWorkSheet(existingWorksheet, 30, 3));

                    FrameDIContent(controlWorksheet, 31, "1.3.4", "Competence and authority of the person(s) performing the control", GetValueFromExistingWorkSheet(existingWorksheet, 31, 3));
                    FrameDIContent(controlWorksheet, 32, "", "The experience level of the person performing the control and their organisational position \r\naffects the effectiveness of a control. Qualification, experience , knowledge of the process/policies, organisational position needs to be evaluated for the control owner.", GetValueFromExistingWorkSheet(existingWorksheet, 32, 3));

                    FrameDIContent(controlWorksheet, 33, "1.3.5", "Level of aggregation and predictability", GetValueFromExistingWorkSheet(existingWorksheet, 33, 3));
                    FrameDIContent(controlWorksheet, 34, "", "A control that is performed at a more detailed/granular level generally is more precise than one performed at a higher level. The precision of those controls also depends on the predictability (i.e., the more predictable the expected result, the greater the precision to identify potential material misstatements).", GetValueFromExistingWorkSheet(existingWorksheet, 34, 3));

                    FrameDIContent(controlWorksheet, 35, "1.3.6", "Dependency on other controls or information", GetValueFromExistingWorkSheet(existingWorksheet, 35, 3));
                    FrameDIContent(controlWorksheet, 36, "", "If the control is dependent upon other controls (e.g., the effective operation of general IT controls) or Information Used in Control (IUC), the design of the control cannot be concluded upon without also considering the effectiveness of the other control(s) or the accuracy and completeness of the IUC. When evaluating the design of a control that is dependent on IUC, the auditor should identify and test the effectiveness of relevant controls that address the accuracy and completeness of the IUC that the controls is dependent upon.", GetValueFromExistingWorkSheet(existingWorksheet, 36, 3));

                    FrameDIContent(controlWorksheet, 37, "1.3.7", "Criteria for investigation and process for follow up", GetValueFromExistingWorkSheet(existingWorksheet, 37, 3));
                    FrameDIContent(controlWorksheet, 38, "", "For review-type controls (unless the review is performed with regard to each transaction), the threshold for investigating deviations or differences and its relationship to materiality is an important but subjective determination of a control’s precision. It is equally important that there is an appropriate process to follow-up on any exceptions or unusual items noted from the review, including tracking open items for timely resolution and determining that responses are appropriate and supported as necessary.", GetValueFromExistingWorkSheet(existingWorksheet, 38, 3));

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#002C6E",
                        Indent = 3
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[25, 2, 25, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[27, 2, 27, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[29, 2, 29, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[31, 2, 31, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[33, 2, 33, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[35, 2, 35, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[37, 2, 37, 2], excelDataStyle);

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#DDEBF7",
                        CellsFontColor = "#000000",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#002C6E",
                        Indent = 3
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[26, 2, 26, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[28, 2, 28, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[30, 2, 30, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[32, 2, 32, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[34, 2, 34, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[36, 2, 36, 2], excelDataStyle);
                    ApplyStylesToCellsRange(controlWorksheet.Cells[38, 2, 38, 2], excelDataStyle);

                    FrameDIContent(controlWorksheet, 39, "1.4", "Whether management review control? If yes, additional factors to consider:", GetValueFromExistingWorkSheet(existingWorksheet, 39, 3));
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#002C6E"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[39, 2, 39, 2], excelDataStyle);

                    FrameDIContent(controlWorksheet, 40, "1.4.1", "Relevance of inputs considered for review (prior-period data, competitor information, industry data, forecast etc)", GetValueFromExistingWorkSheet(existingWorksheet, 40, 3));
                    FrameDIContent(controlWorksheet, 41, "1.4.2", "Reliability of the inputs used in review", GetValueFromExistingWorkSheet(existingWorksheet, 41, 3));
                    FrameDIContent(controlWorksheet, 42, "1.4.3", "What quantitative or qualitative metrics or thresholds are used in the execution of the review to identify outliers (i.e., unexpected or unusual items) that may require follow-up or investigation for the risk addressed by the control? \r\nIf no consistent thresholds are established, what are the criteria used to identify items that would be considered unexpected or unusual and require follow-up or investigation", GetValueFromExistingWorkSheet(existingWorksheet, 42, 3));
                    FrameDIContent(controlWorksheet, 43, "1.4.4", "Consideration of the effect of changes in external and internal factors on the subject matter of the review", GetValueFromExistingWorkSheet(existingWorksheet, 43, 3));
                    FrameDIContent(controlWorksheet, 44, "1.4.5", "What procedures are performed to investigate or follow up on the outliers, i.e., items that have been identified as unexpected or unusual (e.g., follow-up with the preparer or other personnel, verification of information by the reviewer in the system)?", GetValueFromExistingWorkSheet(existingWorksheet, 44, 3));
                    FrameDIContent(controlWorksheet, 45, "1.4.6", "What happens when an error or exception is identified as a result of the review?", GetValueFromExistingWorkSheet(existingWorksheet, 45, 3));
                    excelDataStyle.Indent = 3;
                    ApplyStylesToCellsRange(controlWorksheet.Cells[40, 2, 45, 2], excelDataStyle);

                    FrameDIContent(controlWorksheet, 46, "2", "Evaluation of Segregation of Duties - whether any conflict exists for the control activity being carried out by the control owner, which might impact the control design and implementation", GetValueFromExistingWorkSheet(existingWorksheet, 46, 3));
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#002C6E"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[46, 2, 46, 2], excelDataStyle);

                    FrameDIContent(controlWorksheet, 47, "", "The following are the typical set of tasks / activities that need to be segregated from a generic perspective:\r\n- Initiating a transaction (including developing appropriate documentation).\r\n- Authorising the transaction.\r\n- Recording the transaction.\r\n- Monitoring custody of the physical asset.\r\n- Reconciling subsidiary ledgers with the general ledger.\r\n- Processing master file transactions.\r\n- Authorising master file transactions.\r\n- Following up on issues or discrepancies.\r\n- Controlling systems development and daily operations in computer-based accounting systems\r\n(Note the above is not an exhaustive list, it is only examples.)", GetValueFromExistingWorkSheet(existingWorksheet, 47, 3));
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#DDEBF7",
                        CellsFontColor = "#000000",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#002C6E",
                        Indent = 3
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[47, 2, 47, 2], excelDataStyle);

                    FrameDIContent(controlWorksheet, 48, "3", "Implementation procedure (Inquiry supported by Observation/ Inspection/ Re-performance)", dIExcelDto.ImplementationProcedure);
                    FrameDIContent(controlWorksheet, 49, "4", "Implementation testing and supporting documents/ working paper", GetValueFromExistingWorkSheet(existingWorksheet, 49, 3));
                    FrameDIContent(controlWorksheet, 50, "5", "Risk Associated with the Control (RAWC)\r\n(Higher, Not Higher) [Normally assessed as part of evaluating design and implementation]", GetValueFromExistingWorkSheet(existingWorksheet, 50, 3));
                    FrameDIContent(controlWorksheet, 51, "6", "Basis for RAWC classification, evaluate using below factors: [Refer Para IG 13.9 of IFC GN]", GetValueFromExistingWorkSheet(existingWorksheet, 51, 3));
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Left,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#002C6E"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[48, 2, 51, 2], excelDataStyle);

                    FrameDIContent(controlWorksheet, 52, "6.1", "Nature and materiality of misstatements that the control is intended to prevent or detect", GetValueFromExistingWorkSheet(existingWorksheet, 52, 3));
                    FrameDIContent(controlWorksheet, 53, "6.2", "Inherent risk associated with the related account(s) and assertion(s)", GetValueFromExistingWorkSheet(existingWorksheet, 53, 3));
                    FrameDIContent(controlWorksheet, 54, "6.3", "Changes in the volume or nature of transactions", GetValueFromExistingWorkSheet(existingWorksheet, 54, 3));
                    FrameDIContent(controlWorksheet, 55, "6.4", "Whether the account has a history of errors", GetValueFromExistingWorkSheet(existingWorksheet, 55, 3));
                    FrameDIContent(controlWorksheet, 56, "6.5", "Effectiveness of entity-level controls, especially controls that monitor other controls", GetValueFromExistingWorkSheet(existingWorksheet, 56, 3));
                    FrameDIContent(controlWorksheet, 57, "6.6", "Nature of the control (i.e. detective/ preventive) and the frequency with which it operate", GetValueFromExistingWorkSheet(existingWorksheet, 57, 3));
                    FrameDIContent(controlWorksheet, 58, "6.7", "Competence of the personnel who perform the control or monitor its performance and whether there have been changes in key personnel who perform the control or monitor its performance;", GetValueFromExistingWorkSheet(existingWorksheet, 58, 3));
                    FrameDIContent(controlWorksheet, 59, "6.8", "Degree to which the control relies on the effectiveness of other controls (e.g., the control environment or information technology general controls)", GetValueFromExistingWorkSheet(existingWorksheet, 59, 3));
                    FrameDIContent(controlWorksheet, 60, "6.9", "Whether the control is automated or manual", dIExcelDto.NatureOfControl);
                    excelDataStyle.Indent = 3;
                    ApplyStylesToCellsRange(controlWorksheet.Cells[52, 2, 60, 2], excelDataStyle);

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        HorizontalAlignment = ExcelHorizontalAlignment.Right,
                        BorderStyle = ExcelBorderStyle.None
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[21, 1, 60, 1], excelDataStyle);

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        WrapText = true
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[21, 3, 60, 3], excelDataStyle);

                    FrameDIContent(controlWorksheet, 62, "", "Conclusion: (Based on conclusion captured in D&I Process step of Risk Flow)\r\n", "");
                    FrameDIContent(controlWorksheet, 63, "", "Conclusion of test of Design of Control - Effective / Ineffective", dIExcelDto.DesignOfControlConclusion);
                    FrameDIContent(controlWorksheet, 64, "", "Conclusion of test of Implementation of Control - Effective / Ineffective", dIExcelDto.ImplementationOfControlConclusion);

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#73AF00",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[62, 2, 62, 2], excelDataStyle);
                    excelDataStyle.FontBold = false;
                    ApplyStylesToCellsRange(controlWorksheet.Cells[63, 2, 64, 2], excelDataStyle);


                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = "Verdana",
                        FontSize = 9,
                        WrapText = true
                    };
                    ApplyStylesToCellsRange(controlWorksheet.Cells[63, 3, 64, 3], excelDataStyle);

                    controlWorksheet.Cells[12, 3, 12, 3].Style.Locked = false; //3
                    controlWorksheet.Cells[15, 3, 19, 4].Style.Locked = false;
                    controlWorksheet.Cells[21, 3, 47, 3].Style.Locked = false;
                    controlWorksheet.Cells[49, 3, 59, 3].Style.Locked = false;

                    controlWorksheet.Cells.AutoFitColumns();
                    controlWorksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    SetColumnWidth(controlWorksheet, controlColumnWidths);

                    var allCellsRange = controlWorksheet.Cells[1, 1, 65, 4];
                    allCellsRange.Style.Border.BorderAround(ExcelBorderStyle.Thick, ColorTranslator.FromHtml("#0404d4"));

                    excelContent = package.GetAsByteArray();
                }
                //Uploading Excel in SP Site and Save Path in DB
                string FilePath = UploadExcelToSPSiteAndSavePath(engagementDetails.AuditFirmClientDetailsId, EngCode, ItemId, ControlId, Constants.DI, FolderPathName, excelContent);
                return excelContent;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public byte[] GetEngOEExcel(string EngCode, string ItemId, string ItemCategory, string ItemName, string ControlId)
        {
            byte[] excelContent = new byte[] { };
            try
            {
                EngagementDetail engagementDetails = GetEngagementDetailsByEngCode(EngCode);
                ExcelDataStyle excelDataStyle = new ExcelDataStyle();
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                OEExcelDto OeExcelDto = _riskRepository.GetOEExcel(EngCode, ItemId, ItemCategory, ControlId);
                if (OeExcelDto.DIRiskDetails != null && OeExcelDto.DIRiskDetails.Count > 0 && OeExcelDto.ControlId != null)
                {
                    using (var package = new ExcelPackage())
                    {
                        var riskWorksheet = package.Workbook.Worksheets.Add("Risks");
                        riskWorksheet.Protection.IsProtected = true;
                        riskWorksheet.Protection.SetPassword("Athen@2023");
                        RemoveExcelBorder(riskWorksheet);
                        Dictionary<int, double> riskColumnWidths = new Dictionary<int, double>()
                                                                {
                                                                    {1,6 },
                                                                    {2,28 },
                                                                    {3,45},
                                                                    {4,24.9},
                                                                    {5,22.7},
                                                                    {6,19.7},
                                                                };


                        MergeRowsAndColumns(riskWorksheet, 2, 3, 2, 4);
                        riskWorksheet.Cells[2, 1].Value = "1";
                        riskWorksheet.Cells[2, 2].Value = "Control ID";
                        riskWorksheet.Cells[2, 3].Value = OeExcelDto.ControlId;


                        MergeRowsAndColumns(riskWorksheet, 3, 3, 3, 4);
                        riskWorksheet.Cells[3, 1].Value = "2";
                        riskWorksheet.Cells[3, 2].Value = "Control description";
                        riskWorksheet.Cells[3, 3].Value = OeExcelDto.ControlDescription;

                        excelDataStyle = new ExcelDataStyle
                        {
                            FontName = "Verdana",
                            FontSize = 9,
                            HorizontalAlignment = ExcelHorizontalAlignment.Right,
                            BorderStyle = ExcelBorderStyle.None
                        };
                        ApplyStylesToCellsRange(riskWorksheet.Cells[2, 1, 3, 1], excelDataStyle);

                        excelDataStyle = new ExcelDataStyle
                        {
                            FontBold = true,
                            FontName = "Verdana",
                            FontSize = 9,
                            ExcelFillStylePattern = ExcelFillStyle.Solid,
                            CellsBgColor = "#002C6E",
                            CellsFontColor = "#FFFFFF",
                            WrapText = true,
                            HorizontalAlignment = ExcelHorizontalAlignment.Left,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#002C6E"
                        };
                        ApplyStylesToCellsRange(riskWorksheet.Cells[2, 2, 3, 2], excelDataStyle);

                        excelDataStyle = new ExcelDataStyle
                        {
                            FontName = "Verdana",
                            FontSize = 9,
                            WrapText = true,
                            HorizontalAlignment = ExcelHorizontalAlignment.Left,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000"
                        };
                        ApplyStylesToCellsRange(riskWorksheet.Cells[2, 3, 3, 4], excelDataStyle);


                        MergeRowsAndColumns(riskWorksheet, 5, 2, 5, 4);
                        riskWorksheet.Cells[5, 2].Value = "Risks relevant to this control";


                        riskWorksheet.Cells[6, 2].Value = "Risk ID";
                        riskWorksheet.Cells[6, 3].Value = "Risk Description";
                        riskWorksheet.Cells[6, 4].Value = "FS Level assigned to (GL Description/FS Notes/FS Lines)";
                        riskWorksheet.Cells[6, 5].Value = "Assertion";
                        riskWorksheet.Cells[6, 6].Value = "Risk of Material Misstatement Due to Fraud?";

                        excelDataStyle = new ExcelDataStyle
                        {
                            ExcelFillStylePattern = ExcelFillStyle.Solid,
                            CellsBgColor = "#F8CBAD",
                            FontBold = true,
                            FontName = "Verdana",
                            FontSize = 9,
                            WrapText = true,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000"
                        };
                        ApplyStylesToCellsRange(riskWorksheet.Cells[5, 2, 5, 4], excelDataStyle);
                        excelDataStyle.FontBold = false;
                        ApplyStylesToCellsRange(riskWorksheet.Cells[6, 2, 6, 6], excelDataStyle);

                        int riskRowIndex = 6;
                        int riskCount = 0;
                        foreach (var risk in OeExcelDto.DIRiskDetails)
                        {
                            riskRowIndex += 1;
                            riskCount += 1;
                            string Assertions = string.Empty, FSLevelAssignedTo = string.Empty;
                            if (risk.EngRiskAssertionsDtos != null && risk.EngRiskAssertionsDtos.Count() > 0)
                            {
                                Assertions = string.Join(",", risk.EngRiskAssertionsDtos.Where(k => k.AssertionName != null).Select(k => k.AssertionName + "-" + k.ClassificationName).ToArray());
                            }
                            if (risk.FsLevelAssignedSectionDtos != null && risk.FsLevelAssignedSectionDtos.Count() > 0)
                            {
                                FSLevelAssignedTo = string.Join(",", risk.FsLevelAssignedSectionDtos.Where(k => k.ItemName != null).Select(k => k.ItemName).ToArray());
                            }

                            riskWorksheet.Cells[riskRowIndex, 1].Value = riskCount;
                            riskWorksheet.Cells[riskRowIndex, 2].Value = risk.RiskId;
                            riskWorksheet.Cells[riskRowIndex, 3].Value = risk.RommDescription;
                            riskWorksheet.Cells[riskRowIndex, 4].Value = FSLevelAssignedTo;
                            riskWorksheet.Cells[riskRowIndex, 5].Value = Assertions;
                            riskWorksheet.Cells[riskRowIndex, 6].Value = risk.IsRiskFraud == true ? "Yes" : risk.IsRiskFraud == false ? "No" : "";
                            excelDataStyle = new ExcelDataStyle
                            {
                                FontName = "Verdana",
                                FontSize = 9,
                                WrapText = true,
                                BorderStyle = ExcelBorderStyle.Thin,
                                BorderColor = "#111111"
                            };
                            ApplyStylesToCellsRange(riskWorksheet.Cells[riskRowIndex, 2, riskRowIndex, 6], excelDataStyle);
                        }

                        riskWorksheet.Cells.AutoFitColumns();
                        riskWorksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                        SetColumnWidth(riskWorksheet, riskColumnWidths);

                        ExcelWorksheet existingWorksheet = null;

                        var controlWorksheet = package.Workbook.Worksheets.Add("Control_Id");
                        controlWorksheet.Protection.IsProtected = true;
                        controlWorksheet.Protection.SetPassword("Athen@2023");
                        RemoveExcelBorder(controlWorksheet);
                        Dictionary<int, double> controlColumnWidths = new Dictionary<int, double>()
                                                                {
                                                                    {1,6 },
                                                                    {2,80 },
                                                                    {3,45},
                                                                    {4,45},
                                                                };
                        controlWorksheet.Cells[1, 2].Value = EngCode;
                        controlWorksheet.Cells[2, 2].Value = "Audit for the year ended " + GetFormattedAuditYear(engagementDetails?.PeriodEnd);
                        excelDataStyle = new ExcelDataStyle { FontBold = true, CellsFontColor = "#0070C0", FontName = "Verdana", FontSize = 9 };
                        ApplyStylesToCellsRange(controlWorksheet.Cells[1, 2, 2, 2], excelDataStyle);

                        controlWorksheet.Cells[4, 2].Value = "Test of controls- Opearating effectiveness";
                        controlWorksheet.Cells[5, 2].Value = "Guidance";
                        excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = "Verdana", FontSize = 9 };
                        ApplyStylesToCellsRange(controlWorksheet.Cells[4, 2, 5, 2], excelDataStyle);

                        MergeRowsAndColumns(controlWorksheet, 7, 2, 7, 4);

                        controlWorksheet.Cells[7, 2].Value = "The controls to be populated will only be those controls where the Design and Implementation of the Control has been selected to be Effective";
                        excelDataStyle = new ExcelDataStyle
                        {
                            ExcelFillStylePattern = ExcelFillStyle.Solid,
                            CellsBgColor = "#FFF2CC",
                            FontBold = false,
                            FontName = "Verdana",
                            FontSize = 9,
                            WrapText = true,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000"
                        };
                        ApplyStylesToCellsRange(controlWorksheet.Cells[7, 2, 7, 4], excelDataStyle);
                        controlWorksheet.Row(7).Height = 32;

                        MergeRowsAndColumns(controlWorksheet, 10, 3, 10, 4);
                        controlWorksheet.Cells[10, 1].Value = "1";
                        controlWorksheet.Cells[10, 2].Value = "Control ID";
                        controlWorksheet.Cells[10, 3].Value = OeExcelDto.ControlId;


                        MergeRowsAndColumns(controlWorksheet, 11, 3, 11, 4);
                        controlWorksheet.Cells[11, 1].Value = "2";
                        controlWorksheet.Cells[11, 2].Value = "Control description";
                        controlWorksheet.Cells[11, 3].Value = OeExcelDto.ControlDescription;

                        MergeRowsAndColumns(controlWorksheet, 12, 3, 12, 4);
                        controlWorksheet.Cells[12, 1].Value = "3";
                        controlWorksheet.Cells[12, 2].Value = "Conclusion of test of Design of Control";
                        controlWorksheet.Cells[12, 3].Value = OeExcelDto.DesignOfControlConclusion;

                        MergeRowsAndColumns(controlWorksheet, 13, 3, 13, 4);
                        controlWorksheet.Cells[13, 1].Value = "4";
                        controlWorksheet.Cells[13, 2].Value = "Conclusion of test of Implementation of Control";
                        controlWorksheet.Cells[13, 3].Value = OeExcelDto.ImplementationOfControlConclusion;

                        MergeRowsAndColumns(controlWorksheet, 14, 3, 14, 4);
                        controlWorksheet.Cells[14, 1].Value = "5";
                        controlWorksheet.Cells[14, 2].Value = "Test Operating Effectiveness (Inquiry supported by Observation/ Inspection/ Re-performance)";
                        controlWorksheet.Cells[14, 3].Value = "";

                        MergeRowsAndColumns(controlWorksheet, 15, 3, 15, 4);
                        controlWorksheet.Cells[15, 1].Value = "6";
                        controlWorksheet.Cells[15, 2].Value = "Describe";
                        controlWorksheet.Cells[15, 3].Value = "";

                        //var borderStyle = ExcelBorderStyle.Thin;
                        //var borderColor = System.Drawing.Color.White;
                        //controlWorksheet.Cells[4, 15].Style.Border.Bottom.Style = borderStyle;
                        //controlWorksheet.Cells[4, 15].Style.Border.Bottom.Color.SetColor(borderColor);

                        MergeRowsAndColumns(controlWorksheet, 16, 3, 16, 4);
                        //controlWorksheet.Cells[13, 1].Value = "6";
                        controlWorksheet.Cells[16, 2].Value = "(a) Nature of testing operating effectiveness";
                        controlWorksheet.Cells[16, 3].Value = OeExcelDto.Nature;

                        MergeRowsAndColumns(controlWorksheet, 17, 3, 17, 4);
                        //controlWorksheet.Cells[13, 1].Value = "6";
                        controlWorksheet.Cells[17, 2].Value = "(b) Timing of testing operating effectiveness";
                        controlWorksheet.Cells[17, 3].Value = OeExcelDto.Timing;

                        MergeRowsAndColumns(controlWorksheet, 18, 3, 18, 4);
                        //controlWorksheet.Cells[13, 1].Value = "6";
                        controlWorksheet.Cells[18, 2].Value = "(c) Extent of testing operating effectiveness";
                        controlWorksheet.Cells[18, 3].Value = OeExcelDto.Extent;

                        MergeRowsAndColumns(controlWorksheet, 19, 3, 19, 4);
                        controlWorksheet.Cells[19, 1].Value = "7";
                        controlWorksheet.Cells[19, 2].Value = "Operating effectiveness testing and supporting documents/ working paper";
                        controlWorksheet.Cells[19, 3].Value = "";

                        MergeRowsAndColumns(controlWorksheet, 20, 3, 20, 4);
                        controlWorksheet.Cells[20, 1].Value = "8";
                        controlWorksheet.Cells[20, 2].Value = "Conclusion of test of Operating Effectiveness of Control";
                        controlWorksheet.Cells[20, 3].Value = OeExcelDto.ConclusionOfTestOE;

                        MergeRowsAndColumns(controlWorksheet, 21, 3, 21, 4);
                        controlWorksheet.Cells[21, 1].Value = "9";
                        controlWorksheet.Cells[21, 2].Value = "Approach on substantive testing (on sampling considering dual-purpose approach)";
                        controlWorksheet.Cells[21, 3].Value = "";

                        MergeRowsAndColumns(controlWorksheet, 22, 3, 22, 4);
                        controlWorksheet.Cells[22, 1].Value = "10";
                        controlWorksheet.Cells[22, 2].Value = "Conclusion on test of the accuracy and validity of the transaction";
                        controlWorksheet.Cells[22, 3].Value = "";

                        excelDataStyle = new ExcelDataStyle
                        {
                            FontName = "Verdana",
                            FontSize = 9,
                            HorizontalAlignment = ExcelHorizontalAlignment.Right,
                            BorderStyle = ExcelBorderStyle.None
                        };
                        ApplyStylesToCellsRange(controlWorksheet.Cells[10, 1, 22, 1], excelDataStyle);

                        excelDataStyle = new ExcelDataStyle
                        {
                            FontBold = true,
                            FontName = "Verdana",
                            FontSize = 9,
                            ExcelFillStylePattern = ExcelFillStyle.Solid,
                            CellsBgColor = "#002C6E",
                            CellsFontColor = "#FFFFFF",
                            WrapText = true,
                            HorizontalAlignment = ExcelHorizontalAlignment.Left,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#002C6E"
                        };
                        ApplyStylesToCellsRange(controlWorksheet.Cells[10, 2, 22, 2], excelDataStyle);

                        excelDataStyle = new ExcelDataStyle
                        {
                            FontName = "Verdana",
                            FontSize = 9,
                            WrapText = true,
                            HorizontalAlignment = ExcelHorizontalAlignment.Left,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000"
                        };
                        ApplyStylesToCellsRange(controlWorksheet.Cells[10, 3, 22, 4], excelDataStyle);

                        controlWorksheet.Cells[28, 3, 28, 3].Style.Locked = false;
                        controlWorksheet.Cells[29, 3, 29, 3].Style.Locked = false;

                        controlWorksheet.Cells.AutoFitColumns();
                        controlWorksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                        SetColumnWidth(controlWorksheet, controlColumnWidths);

                        var allCellsRange = controlWorksheet.Cells[1, 1, 65, 4];
                        allCellsRange.Style.Border.BorderAround(ExcelBorderStyle.Thick, ColorTranslator.FromHtml("#0404d4"));

                        excelContent = package.GetAsByteArray();
                    }
                    ItemName = ItemName.TrimEnd();
                    //Uploading Excel in SP Site and Save Path in DB
                    var FolderPathName = FindFolderPathName(engagementDetails, ItemId, Constants.OET);
                    string FilePath = UploadExcelToSPSiteAndSavePath(engagementDetails.AuditFirmClientDetailsId, EngCode, ItemId, ControlId, Constants.OET, FolderPathName, excelContent);

                }

                return excelContent;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private string GetValueFromExistingWorkSheet(ExcelWorksheet existingWorksheet, int Row, int Column)
        {
            if (existingWorksheet != null && existingWorksheet.Cells[Row, Column].Value != null)
            {
                return existingWorksheet.Cells[Row, Column].Value.ToString();
            }
            else
            {
                return "";
            }
        }

        private void FrameDIContent(ExcelWorksheet worksheet, int rowNo, string index, string question, string answer = "")
        {
            MergeRowsAndColumns(worksheet, rowNo, 3, rowNo, 4);
            worksheet.Cells[rowNo, 1].Value = index;
            worksheet.Cells[rowNo, 2].Value = question;
            worksheet.Cells[rowNo, 3].Value = answer;
        }

        public void RemoveExcelBorder(ExcelWorksheet worksheet)
        {
            var borderStyle = ExcelBorderStyle.Thin;
            var borderColor = System.Drawing.Color.White;
            worksheet.Cells.Style.Border.Top.Style = borderStyle;
            worksheet.Cells.Style.Border.Top.Color.SetColor(borderColor);

            worksheet.Cells.Style.Border.Left.Style = borderStyle;
            worksheet.Cells.Style.Border.Left.Color.SetColor(borderColor);

            worksheet.Cells.Style.Border.Right.Style = borderStyle;
            worksheet.Cells.Style.Border.Right.Color.SetColor(borderColor);

            worksheet.Cells.Style.Border.Bottom.Style = borderStyle;
            worksheet.Cells.Style.Border.Bottom.Color.SetColor(borderColor);
        }

        private void ApplyStylesToCellsRange(ExcelRange cells, ExcelDataStyle excelDataStyle)
        {
            if (excelDataStyle.FontBold != null)
            {
                cells.Style.Font.Bold = excelDataStyle.FontBold;
            }
            if (excelDataStyle.FontName != null)
            {
                cells.Style.Font.Name = excelDataStyle.FontName;
            }
            if (excelDataStyle.FontSize != null && excelDataStyle.FontSize > 0)
            {
                cells.Style.Font.Size = excelDataStyle.FontSize;
            }
            if (excelDataStyle.ExcelFillStylePattern != null)
            {
                cells.Style.Fill.PatternType = excelDataStyle.ExcelFillStylePattern;
            }
            if (excelDataStyle.CellsBgColor != null)
            {
                cells.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml(excelDataStyle.CellsBgColor));
            }
            if (excelDataStyle.CellsFontColor != null)
            {
                cells.Style.Font.Color.SetColor(ColorTranslator.FromHtml(excelDataStyle.CellsFontColor));
            }
            if (excelDataStyle.WrapText != null)
            {
                cells.Style.WrapText = excelDataStyle.WrapText;
            }
            if (excelDataStyle.HorizontalAlignment != null)
            {
                cells.Style.HorizontalAlignment = excelDataStyle.HorizontalAlignment;
            }
            if (excelDataStyle.VerticalAlignment != null)
            {
                cells.Style.VerticalAlignment = excelDataStyle.VerticalAlignment;
            }

            if (excelDataStyle.BorderStyle != ExcelBorderStyle.None && excelDataStyle.BorderColor != null)
            {
                cells.Style.Border.Top.Style = excelDataStyle.BorderStyle;
                cells.Style.Border.Top.Color.SetColor(ColorTranslator.FromHtml(excelDataStyle.BorderColor));
                cells.Style.Border.Left.Style = excelDataStyle.BorderStyle;
                cells.Style.Border.Left.Color.SetColor(ColorTranslator.FromHtml(excelDataStyle.BorderColor));
                cells.Style.Border.Right.Style = excelDataStyle.BorderStyle;
                cells.Style.Border.Right.Color.SetColor(ColorTranslator.FromHtml(excelDataStyle.BorderColor));
                cells.Style.Border.Bottom.Style = excelDataStyle.BorderStyle;
                cells.Style.Border.Bottom.Color.SetColor(ColorTranslator.FromHtml(excelDataStyle.BorderColor));
            }

        }

        public void MergeRowsAndColumns(ExcelWorksheet worksheeet, int FromRowNo, int FromColumnNo, int ToRowNo, int ToColumnNo)
        {
            worksheeet.Cells[FromRowNo, FromColumnNo, ToRowNo, ToColumnNo].Merge = true;
        }
        public void SetColumnWidth(ExcelWorksheet worksheet, Dictionary<int, double> columnWidths)
        {
            foreach (var column in columnWidths)
            {
                worksheet.Column(column.Key).Width = column.Value;
            }
        }
        public void SetRowHeightForMergedCells(ExcelWorksheet worksheet, int RowNumber, int FromColumn, int ToColumn, Dictionary<int, double> columnWidths)
        {
            double ColumnWidth = columnWidths.Where(x => x.Key >= FromColumn && x.Key <= ToColumn).Sum(k => k.Value);
            var cell = worksheet.Cells[RowNumber, FromColumn];
            if (worksheet.Cells[RowNumber, FromColumn].Text.Length != 0)
            {
                worksheet.Row(RowNumber).Height = (cell.Style.Font.Size * (Math.Ceiling(cell.Value.ToString().Length / ColumnWidth))) * 3;
            }
        }
        public string GetExcelCellAddress(int row, int column)
        {
            char columnLetter = (char)('A' + column - 1);
            return columnLetter.ToString() + row.ToString();
        }

        private EngagementDetail GetEngagementDetailsByEngCode(string EngCode)
        {
            return _adatDBContext.EngagementDetails.FirstOrDefault(k => k.EngagementCode == EngCode);
        }
        private string GetFormattedAuditYear(DateTime? PeriodEnd)
        {
            string FormattedPeriodEnd = "";
            if (PeriodEnd != null)
            {
                FormattedPeriodEnd = Convert.ToDateTime(PeriodEnd).ToString("dd MMMM yyyy");
            }
            return FormattedPeriodEnd;
        }

        private AuditFirmClientDetail GetAuditFirmClientDetails(int? AuditFirmClientId)
        {
            return _adatDBContext.AuditFirmClientDetails.FirstOrDefault(k => k.Id == AuditFirmClientId);
        }
        private string GetAuditFirmCode(int? AuditFirmId)
        {
            var AuditFirmDetails = _adatDBContext.AuditFirmDetails.FirstOrDefault(k => k.Id == AuditFirmId);
            if (AuditFirmDetails != null)
            {
                return AuditFirmDetails.FirmCode;
            }
            return "";
        }
        private string UploadExcelToSPSiteAndSavePath(int? AuditFirmClientDetailId, string EngCode, string? ItemId, string? ControlId, string RiskProcess, DocumentDetailsDto FolderPathName, Byte[] bytes)
        {
            if (FolderPathName.SectionName != null && FolderPathName.DocmentName != null)
            {
                var formatedEngCode = EngCode.Replace("-", "_");
                AuditFirmClientDetail auditFirmClientDetail = GetAuditFirmClientDetails(AuditFirmClientDetailId);

                string AuditFirmCode = GetAuditFirmCode(auditFirmClientDetail?.FirmDetailsId);
                string SiteUrl = $"{_appSettings.SPBaseUrl}/sites/{AuditFirmCode}/{auditFirmClientDetail?.AuditClientRequestId}";
                string SPPath = "";
                if (RiskProcess == Constants.ITPR)
                    SPPath = $"{_appSettings.SPBaseUrl}/sites/{AuditFirmCode}/{auditFirmClientDetail?.AuditClientRequestId}/{formatedEngCode}/{FolderPathName.SectionName}";
                else
                    SPPath = $"{_appSettings.SPBaseUrl}/sites/{AuditFirmCode}/{auditFirmClientDetail?.AuditClientRequestId}/{formatedEngCode}/{FolderPathName.SectionName}/{FolderPathName.SubsectionName}";

                string FileName = string.Empty;
                string FilePath = string.Empty;
                if (RiskProcess.ToLower() == Constants.DI.ToLower() || RiskProcess.ToLower() == Constants.OET.ToLower())
                    FileName = $"{FolderPathName.DocmentName}_{ControlId}.xlsx";

                else
                    FileName = $"{FolderPathName.DocmentName}.xlsx";

                if (RiskProcess.ToLower() == Constants.ITPR.ToLower())
                    FilePath = UploadBlobToSpSite(SiteUrl, SPPath, FileName, bytes, FolderPathName);

                else
                    FilePath = UploadBlobToSpSite(SiteUrl, SPPath, FileName, bytes, FolderPathName);

                if (RiskProcess.ToLower() == Constants.DI.ToLower())
                    UpdateSPFlgInAFSectionDetailsConfig(EngCode, ItemId, Constants.D_I); // In Af section details config table, this risk step placed as D&I

                else
                    UpdateSPFlgInAFSectionDetailsConfig(EngCode, ItemId, RiskProcess.ToLower());

                var EngagementWorkPaperAttachments = new EngagementWorkPaperAttachment();

                if (RiskProcess.ToLower() == Constants.DI.ToLower())
                    EngagementWorkPaperAttachments = _adatDBContext.EngagementWorkPaperAttachments.Where(x => x.EngCode == EngCode && x.RiskProcess.ToLower() == RiskProcess.ToLower() && x.ControlId == ControlId).FirstOrDefault();

                else
                    EngagementWorkPaperAttachments = _adatDBContext.EngagementWorkPaperAttachments.Where(x => x.EngCode == EngCode && x.RiskProcess.ToLower() == RiskProcess.ToLower() && x.ItemId == ItemId).FirstOrDefault();

                if (EngagementWorkPaperAttachments == null)
                {
                    EngagementWorkPaperAttachmentDto attachment = new EngagementWorkPaperAttachmentDto
                    {
                        EngCode = EngCode,
                        ItemId = RiskProcess.ToLower() == Constants.DI.ToLower() ? null : ItemId,
                        ControlId = ControlId,
                        RiskProcess = RiskProcess,
                        CreatedTimestamp = DateTime.UtcNow,
                        LastModifiedTimestamp = DateTime.UtcNow,
                        Url = FilePath
                    };
                    _riskRepository.CreateEngagementAttachment(attachment);
                }
                return FilePath;
            }
            else return null;
        }

        private (string, string) UploadChecklistExcel(int? AuditFirmClientDetailId, string EngCode, string checklistId, Byte[] bytes)
        {

            {
                var formatedEngCode = EngCode.Replace("-", "_");
                AuditFirmClientDetail auditFirmClientDetail = GetAuditFirmClientDetails(AuditFirmClientDetailId);

                var packId = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == EngCode)?.AuditFileBasePackId;

                var basePackCode = _adatDBContext.MasterAfBasePacks.FirstOrDefault(x => x.Id == packId)?.BasePackCode;

                //Get docId using packId and checklistid
                var docId = _adatDBContext.MasterChecklistTypes
                    .FirstOrDefault(x => x.ChecklistId == checklistId && x.PackId == basePackCode)
                    ?.DocId;

                var engagementDetailsId = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == EngCode)?.Id;

                var sectionCodeDocId = _adatDBContext.EngagementAfSectionDetailsConfigs
                .Where(x => x.DocumentType == Constants.CHKLT && x.EngagementCode == EngCode && x.DocumentCode == docId)
                .Select(x => new { x.SectionCode, x.DocumentCode, x.SubSectionCode, x.DocumentName })
                .ToList();

                var documentName = sectionCodeDocId.Select(x => x.DocumentName).FirstOrDefault();

                sectionCodeDocId = sectionCodeDocId
                    .Where(val => _adatDBContext.EngagementAfSectionConfigs.Any(config => config.SectionCode == val.SectionCode && config.InscopeFlg == true))
                    .ToList();

                var updatedSectionCodeDocId = sectionCodeDocId
                .Where(val => _adatDBContext.MasterChecklistTypes.Any(Checklist => Checklist.DocId == val.DocumentCode))
                .Select(val => new
                {
                    val.SectionCode,
                    val.DocumentCode,
                    val.SubSectionCode,

                    ChecklistId = _adatDBContext.MasterChecklistTypes
                        .FirstOrDefault(Checklist => Checklist.DocId == val.DocumentCode)
                        ?.ChecklistId
                })
                .ToList();


                var sectionName = updatedSectionCodeDocId
                    .Where(val => _adatDBContext.MasterChecklists.Any(checklist => checklist.ChecklistId == val.ChecklistId))
                    .Select(val => new
                    {
                        val.SectionCode,

                        SectionName = _adatDBContext.EngagementAfSectionConfigs
                            .FirstOrDefault(x => x.SectionCode == val.SectionCode && x.EngagementDetailsId == engagementDetailsId)
                            ?.SectionName
                    })
                    .FirstOrDefault(); // Since we expect only one unique SectionCode


                var subSectionName = updatedSectionCodeDocId
                    .Where(val => _adatDBContext.MasterChecklists.Any(checklist => checklist.ChecklistId == val.ChecklistId && val.SubSectionCode != null))
                    .Select(val => new
                    {
                        val.SubSectionCode,

                        SubSectionName = _adatDBContext.EngagementAfSectionDetailsConfigs
                            .FirstOrDefault(x => x.SubSectionCode == val.SubSectionCode && x.EngagementDetailsId == engagementDetailsId)
                            ?.SubSectionName
                    })
                    .ToList();


                string AuditFirmCode = GetAuditFirmCode(auditFirmClientDetail?.FirmDetailsId);
                string SiteUrl = $"{_appSettings.SPBaseUrl}/sites/{AuditFirmCode}/{auditFirmClientDetail?.AuditClientRequestId}";
                string SPPath = "";

                if (subSectionName != null && subSectionName.Count > 0)
                    SPPath = $"{_appSettings.SPBaseUrl}/sites/{AuditFirmCode}/{auditFirmClientDetail?.AuditClientRequestId}/{formatedEngCode}/{sectionName.SectionName}/{subSectionName.First()}";
                else
                    //SPPath = $"{formatedEngCode}/{sectionName.SectionName}/{documentName}";
                    SPPath = $"{_appSettings.SPBaseUrl}/sites/{AuditFirmCode}/{auditFirmClientDetail?.AuditClientRequestId}/{formatedEngCode}/{sectionName.SectionName}";
                //{_appSettings.SPBaseUrl}/sites/{AuditFirmCode}/{auditFirmClientDetail?.AuditClientRequestId}

                string FileName = string.Empty;
                string FilePath = string.Empty;

                FileName = $"{documentName}.xlsx";
                FilePath = UploadBlobToSpSite(SiteUrl, SPPath, FileName, bytes,null);

                var existingSignOffDetails = _adatDBContext.EngagementAfSignOffDetails
                    .Where(s => s.EngagementCode == EngCode && s.DocumentNumber == docId)
                    .OrderByDescending(s => s.Id) // Assuming 'Id' is the primary key or a column that defines the order
                    .FirstOrDefault();

                if (existingSignOffDetails != null)
                {
                    // Update the DocumentUrl field
                    existingSignOffDetails.DocumentUrl = FilePath;
                    // Mark only the DocumentUrl property as modified
                    _adatDBContext.Entry(existingSignOffDetails).Property(e => e.DocumentUrl).IsModified = true;
                    // Save changes
                    _adatDBContext.SaveChanges();
                }
                return (FilePath, FileName);
            }

        }

        private string UploadBlobToSpSite(string SiteUrl, string SPPath, string FileName, Byte[] bytes, DocumentDetailsDto FolderPathName)
        {
            try
            {
                using (var ctx = new PnP.Framework.AuthenticationManager().GetACSAppOnlyContext(SiteUrl, _appSettings.SpClientId, _appSettings.SpClientSecret))
                {
                    ctx.ExecuteQuery();
                    Microsoft.SharePoint.Client.Folder folder = ctx.Web.GetFolderByServerRelativeUrl(SPPath);
                    ctx.Load(folder);
                    ctx.ExecuteQuery();

                    var uploadFile = folder.Files.Add(new FileCreationInformation
                    {
                        Overwrite = true,
                        Content = bytes,
                        Url = FileName,
                    });
                    ctx.Load(uploadFile);
                    ctx.ExecuteQuery();

                    //Update the SP Work Paper column values
                    uploadFile.ListItemAllFields[SPWorkPaperColumns.Section] = FolderPathName.SectionNumber;
                    uploadFile.ListItemAllFields[SPWorkPaperColumns.SubSection] = FolderPathName.SubsectionNumber;
                    uploadFile.ListItemAllFields[SPWorkPaperColumns.DocumentNumber] = FolderPathName.DocumentNumber;
                    uploadFile.ListItemAllFields.Update();
                    ctx.ExecuteQuery();

                    return $"{SPPath}/{FileName}";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public MemoryStream GetEngWorkpaperFromSPSite(string EngCode, int? AuditFirmClientDetailId, string? ItemId, string? ControlId, string RiskProcess, string FileName)
        {

            string EngWorkPaperAttach = string.Empty;

            if (RiskProcess.ToLower() == Constants.DI.ToLower())
            {
                EngWorkPaperAttach = _adatDBContext.EngagementWorkPaperAttachments.FirstOrDefault(x => x.EngCode == EngCode && x.RiskProcess.ToLower() == RiskProcess.ToLower() && x.ControlId == ControlId)?.Url;
            }
            else
            {
                EngWorkPaperAttach = _adatDBContext.EngagementWorkPaperAttachments.FirstOrDefault(x => x.EngCode == EngCode && x.RiskProcess.ToLower() == RiskProcess.ToLower() && x.ItemId == ItemId)?.Url;
            }

            AuditFirmClientDetail auditFirmClientDetail = GetAuditFirmClientDetails(AuditFirmClientDetailId);
            string AuditFirmCode = GetAuditFirmCode(auditFirmClientDetail?.FirmDetailsId);
            string SiteUrl = $"{_appSettings.SPBaseUrl}/sites/{AuditFirmCode}/{auditFirmClientDetail?.AuditClientRequestId}";

            if (EngWorkPaperAttach == null || EngWorkPaperAttach == string.Empty)
            {
                return new MemoryStream();
            }
            EngWorkPaperAttach = EngWorkPaperAttach.Replace($"/{FileName}", "");
            MemoryStream memoryStream = new MemoryStream();
            try
            {
                using (var ctx = new PnP.Framework.AuthenticationManager().GetACSAppOnlyContext(SiteUrl, _appSettings.SpClientId, _appSettings.SpClientSecret))
                {
                    ctx.ExecuteQuery();
                    Microsoft.SharePoint.Client.Folder folder = ctx.Web.GetFolderByServerRelativeUrl(EngWorkPaperAttach);
                    ctx.Load(folder);
                    ctx.ExecuteQuery();
                    var fileCollection = folder.Files;
                    ctx.Load(fileCollection, files => files.Include(f => f.Name));
                    ctx.ExecuteQuery();
                    var file = fileCollection.Where(k => k.Name == FileName).FirstOrDefault();
                    if (file != null)
                    {
                        ctx.Load(file);
                        var fileStream1 = file.OpenBinaryStream();
                        ctx.ExecuteQuery();
                        fileStream1.Value.CopyTo(memoryStream);
                    }
                    return memoryStream;
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public List<string> GetAllControlsFromDiWorkpaperFromSPSite(string EngCode, int? AuditFirmClientDetailId, string? ItemId)
        {
            var response = new List<string>();
            string EngWorkPaperAttach = string.Empty;

            EngWorkPaperAttach = _adatDBContext.EngagementWorkPaperAttachments.FirstOrDefault(x => x.EngCode == EngCode && x.ItemId == ItemId && x.RiskProcess.ToLower() == Constants.DI.ToLower())?.Url;

            AuditFirmClientDetail auditFirmClientDetail = GetAuditFirmClientDetails(AuditFirmClientDetailId);
            string AuditFirmCode = GetAuditFirmCode(auditFirmClientDetail?.FirmDetailsId);
            string SiteUrl = $"{_appSettings.SPBaseUrl}/sites/{AuditFirmCode}/{auditFirmClientDetail?.AuditClientRequestId}";

            if (EngWorkPaperAttach != null && EngWorkPaperAttach != string.Empty)
            {

                EngWorkPaperAttach = EngWorkPaperAttach.Replace($"{EngWorkPaperAttach.Split("/").LastOrDefault()}", "");
                MemoryStream memoryStream = new MemoryStream();
                try
                {
                    using (var ctx = new PnP.Framework.AuthenticationManager().GetACSAppOnlyContext(SiteUrl, _appSettings.SpClientId, _appSettings.SpClientSecret))
                    {
                        ctx.ExecuteQuery();
                        Microsoft.SharePoint.Client.Folder folder = ctx.Web.GetFolderByServerRelativeUrl(EngWorkPaperAttach);
                        ctx.Load(folder);
                        ctx.ExecuteQuery();
                        var fileCollection = folder.Files;
                        ctx.Load(fileCollection, files => files.Include(f => f.Name));
                        ctx.ExecuteQuery();
                        foreach (var file in fileCollection)
                        {
                            ctx.Load(file);
                            var fileStream1 = file.OpenBinaryStream();
                            ctx.ExecuteQuery();
                            fileStream1.Value.CopyTo(memoryStream);
                            if (memoryStream.Length > 0)
                            {
                                ExcelPackage packageForExistingExcel = new ExcelPackage(memoryStream);
                                ExcelWorksheets existingWorkSheets = packageForExistingExcel.Workbook.Worksheets;
                                var existingWorksheet = existingWorkSheets.FirstOrDefault(k => k.Name == "Control_Id");
                                var result = GetValueFromExistingWorkSheet(existingWorksheet, 12, 3);
                                if (GetValueFromExistingWorkSheet(existingWorksheet, 12, 3).ToLower() == "yes")
                                {
                                    response.Add(GetValueFromExistingWorkSheet(existingWorksheet, 10, 3));
                                }
                            }
                        }

                    }
                    return response;

                }
                catch (Exception ex)
                {
                    _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                    throw;
                }
            }
            else
            {
                return response;
            }
        }

        public byte[] GetEngUPUCExcel(string EngCode, string ItemId, string ItemCategory)
        {
            byte[] excelContent = new byte[] { };
            try
            {

                EngagementUabUpResponseDto engagementUabUpResponseDto = _riskRepository.GetEngUabUp(new RiskRequestDto { EngCode= EngCode, ItemCategory= ItemCategory, ItemId=ItemId,QuestionCategory=Constants.AB,RiskProcess=Constants.UAB });
                UPAndUCExcelResponseDto UCRiskDetailsResponse = _riskRepository.GetEngUPUCExcel(EngCode, ItemId, ItemCategory);
                EngagementDetail engagementDetails = GetEngagementDetailsByEngCode(EngCode);
                ExcelPackage.LicenseContext = LicenseContext.Commercial;

                string ItemName = GetItemName(ItemId);
                using (var package = new ExcelPackage())
                {
                    var worksheet1 = package.Workbook.Worksheets.Add(UCExcelConstants.UAB);
                    var worksheet2 = package.Workbook.Worksheets.Add(UCExcelConstants.UPUC);

                    for (int i = 0; i < 2; i++)
                    {
                        package.Workbook.Worksheets[i].Protection.IsProtected = true;
                        package.Workbook.Worksheets[i].Protection.SetPassword(_appSettings.ExcelPassword);
                        RemoveExcelBorder(package.Workbook.Worksheets[i]);
                        RemoveExcelBorder(package.Workbook.Worksheets[i]);
                    }
                    fetchUABDetails(worksheet1, engagementUabUpResponseDto,engagementDetails);
                    fetchUPAndUCDetails(worksheet2, UCRiskDetailsResponse, engagementDetails, ItemName);

                    excelContent = package.GetAsByteArray();
                    var FolderPathName = FindFolderPathName(engagementDetails, ItemId, Constants.UC);
                    string FilePath = UploadExcelToSPSiteAndSavePath(engagementDetails.AuditFirmClientDetailsId, EngCode, ItemId, null, Constants.UC, FolderPathName, excelContent);
                    return excelContent;
                }


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        private void fetchUPAndUCDetails(ExcelWorksheet worksheet2, UPAndUCExcelResponseDto uCRiskDetailsResponse, EngagementDetail engagementDetails,string ItemName)
        {
            ExcelDataStyle excelDataStyle = new ExcelDataStyle();
            Dictionary<int, double> columnWidths2 = new Dictionary<int, double>()
                {
                    {1,4 },
                    {2,17.5 },
                    {3,39},
                    {4,15 },
                    {5,15.5 },
                    {6,18 },
                    {7,9.5 },
                    {8,23 },
                    {9,9 },
                    {10,16 },
                    {11,80 },
                    {12,18 },
                    {13,22 },
                    {14,18 },
                    {15,21 },
                    {16,16 },
                    {17,34 },
                    {18,16 },
                };
            worksheet2.Cells[1, 2].Value = engagementDetails.EngagementCode;
            worksheet2.Cells[2, 2].Value = $"{UCExcelConstants.AuditEndYear} {GetFormattedAuditYear(engagementDetails?.PeriodEnd)}";
            excelDataStyle = new ExcelDataStyle { FontBold = true, CellsFontColor = UCExcelConstants.CellFontColor, FontName = UCExcelConstants.Verdana, FontSize = 9 };
            ApplyStylesToCellsRange(worksheet2.Cells[1, 2, 2, 2], excelDataStyle);

            worksheet2.Cells[4, 2].Value = ItemName;
            worksheet2.Cells[5, 2].Value = UCExcelConstants.UPUC;
            excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = UCExcelConstants.Verdana, FontSize = 9 };
            ApplyStylesToCellsRange(worksheet2.Cells[4, 2, 5, 2], excelDataStyle);

            MergeRowsAndColumns(worksheet2, 7, 2, 7, 9);

            worksheet2.Cells[7, 2].RichText.Add(UCExcelConstants.AuditorMisstatements);
            var boldText2 = worksheet2.Cells[7, 2].RichText.Add(UCExcelConstants.AuditorMisstatementNotes);
            boldText2.Bold = true;
            worksheet2.Row(7).Height = 122.4;
            excelDataStyle = new ExcelDataStyle
            {
                ExcelFillStylePattern = ExcelFillStyle.Solid,
                CellsBgColor = UCExcelConstants.AuditorMisstatementCellBgColor,
                FontName = UCExcelConstants.Verdana,
                FontSize = 9,
                WrapText = true,
                BorderStyle = ExcelBorderStyle.Thin,
                BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
            };
            ApplyStylesToCellsRange(worksheet2.Cells[7, 2, 7, 9], excelDataStyle);

            foreach (var engagementUabUp in uCRiskDetailsResponse.uPAndUCProcessDetailsDto)
            {
                int processRowNo = worksheet2.Dimension.End.Row + 2;
                worksheet2.Cells[processRowNo, 2].Value = engagementUabUp.ProcessId;
                worksheet2.Cells[processRowNo, 3].Value = engagementUabUp.ProcessName;
                MergeRowsAndColumns(worksheet2, processRowNo, 3, processRowNo, 9);
                worksheet2.Cells[processRowNo, 10].Value = UCExcelConstants.QuestionID;
                worksheet2.Cells[processRowNo, 11].Value = UCExcelConstants.QuestionName;
                excelDataStyle = new ExcelDataStyle
                {
                    FontBold = true,
                    FontName = UCExcelConstants.Verdana,
                    FontSize = 9,
                    ExcelFillStylePattern = ExcelFillStyle.Solid,
                    CellsBgColor = UCExcelConstants.ProcessIDBgColor,
                    CellsFontColor = UCExcelConstants.ProcessIDFontColor,
                    WrapText = true,
                    BorderStyle = ExcelBorderStyle.Thin,
                    BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
                };
                ApplyStylesToCellsRange(worksheet2.Cells[processRowNo, 2, processRowNo, 11], excelDataStyle);
                SetRowHeightForMergedCells(worksheet2, processRowNo, 3, 9, columnWidths2);

                if (engagementUabUp.EngQuestionDto != null)
                {

                    foreach (var question in engagementUabUp.EngQuestionDto)
                    {

                        int questionRowNo = worksheet2.Dimension.End.Row + 1;

                        worksheet2.Cells[questionRowNo, 10].Value = question.QuestionId;
                        worksheet2.Cells[questionRowNo, 11].Value = question.QuestionName;
                        worksheet2.Row(questionRowNo).Height = 20;
                        //MergeRowsAndColumns(worksheet2, questionRowNo, 3, questionRowNo, 9);
                        excelDataStyle = new ExcelDataStyle
                        {
                            ExcelFillStylePattern = ExcelFillStyle.Solid,
                            CellsBgColor = UCExcelConstants.AuditorMisstatementCellBgColor,
                            FontName = UCExcelConstants.Verdana,
                            FontSize = 9,
                            WrapText = true,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = UCExcelConstants.AuditorMisstatementBorderColor,
                        };
                        ApplyStylesToCellsRange(worksheet2.Cells[questionRowNo, 10, questionRowNo, 11], excelDataStyle);
                        worksheet2.Cells[processRowNo + 1, 2].Value = engagementUabUp.Response;
                    }
                    worksheet2.Cells[processRowNo + 1, 2, processRowNo + engagementUabUp.EngQuestionDto.Count(), 9].Merge = true;
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontName = UCExcelConstants.Verdana,
                        FontSize = 9,
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
                    };
                    ApplyStylesToCellsRange(worksheet2.Cells[processRowNo + 1, 2, processRowNo + engagementUabUp.EngQuestionDto.Count(), 9], excelDataStyle);
                    SetRowHeightForMergedCells(worksheet2, processRowNo + 1, 2, 9, columnWidths2);
                }

                //Risks
                int RiskHeadingRowNo = worksheet2.Dimension.End.Row + 2;
                worksheet2.Cells[RiskHeadingRowNo, 2].Value = UCExcelConstants.RiskId;
                worksheet2.Cells[RiskHeadingRowNo, 3].Value = UCExcelConstants.RiskDescription;
                worksheet2.Cells[RiskHeadingRowNo, 4].Value = UCExcelConstants.FSLevelItem;
                worksheet2.Cells[RiskHeadingRowNo, 5].Value = UCExcelConstants.Branch;
                worksheet2.Cells[RiskHeadingRowNo, 6].Value = UCExcelConstants.Assertion;
                worksheet2.Cells[RiskHeadingRowNo, 7].Value = UCExcelConstants.RiskMisstatement;
                worksheet2.Cells[RiskHeadingRowNo, 8].Value = UCExcelConstants.Justification;
                worksheet2.Cells[RiskHeadingRowNo, 9].Value = UCExcelConstants.Fraud;
                worksheet2.Cells[RiskHeadingRowNo, 10].Value = UCExcelConstants.ControlID;
                worksheet2.Cells[RiskHeadingRowNo, 11].Value = UCExcelConstants.ControlDes;
                worksheet2.Cells[RiskHeadingRowNo, 12].Value = UCExcelConstants.Nature;
                worksheet2.Cells[RiskHeadingRowNo, 13].Value = UCExcelConstants.Automate;
                worksheet2.Cells[RiskHeadingRowNo, 14].Value = UCExcelConstants.Frequency;
                worksheet2.Cells[RiskHeadingRowNo, 15].Value = UCExcelConstants.Owner;
                worksheet2.Cells[RiskHeadingRowNo, 16].Value = UCExcelConstants.IUCID;
                worksheet2.Cells[RiskHeadingRowNo, 17].Value = UCExcelConstants.IUCDes;
                worksheet2.Cells[RiskHeadingRowNo, 18].Value = UCExcelConstants.IUCSource;
                excelDataStyle = new ExcelDataStyle
                {
                    FontBold = true,
                    FontName = UCExcelConstants.Verdana,
                    FontSize = 9,
                    ExcelFillStylePattern = ExcelFillStyle.Solid,
                    CellsBgColor = UCExcelConstants.RiskBgColor,
                    CellsFontColor = UCExcelConstants.ProcessIDFontColor,
                    WrapText = true,
                    HorizontalAlignment = ExcelHorizontalAlignment.Center,
                    BorderStyle = ExcelBorderStyle.Thin,
                    BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
                };
                ApplyStylesToCellsRange(worksheet2.Cells[RiskHeadingRowNo, 2, RiskHeadingRowNo, 18], excelDataStyle);

                foreach (var risk in engagementUabUp.UCRiskDetailsDto)
                {
                    string Assertions = string.Empty, FSLevelAssignedTo = string.Empty, Branch = string.Empty;
                    if (risk.EngRiskAssertionsDtos != null && risk.EngRiskAssertionsDtos.Count() > 0)
                    {
                        Assertions = string.Join(",", risk.EngRiskAssertionsDtos.Where(k => k.AssertionName != null).Select(k => k.AssertionName + "-" + k.ClassificationName).ToArray());
                    }
                    if (risk.EngagementBranches != null && risk.EngagementBranches.Count() > 0)
                    {
                        Branch = string.Join(",", risk.EngagementBranches.Where(k => k.BranchLocation != null).Select(k => k.BranchLocation).ToArray());
                    }
                    if (risk.FsLevelAssignedSectionDtos != null && risk.FsLevelAssignedSectionDtos.Count() > 0)
                    {
                        FSLevelAssignedTo = string.Join(",", risk.FsLevelAssignedSectionDtos.Where(k => k.ItemName != null).Select(k => k.ItemName).ToArray());
                    }
                    int riskRowNo = worksheet2.Dimension.End.Row + 1;
                    int ControlRowNo = riskRowNo;
                    worksheet2.Cells[riskRowNo, 2].Value = risk.RiskId;
                    worksheet2.Cells[riskRowNo, 3].Value = risk.RiskDescription;
                    worksheet2.Cells[riskRowNo, 4].Value = FSLevelAssignedTo;
                    worksheet2.Cells[riskRowNo, 5].Value = Branch;
                    worksheet2.Cells[riskRowNo, 6].Value = Assertions;
                    worksheet2.Cells[riskRowNo, 7].Value = risk.RommFlag == true ? "Yes" : risk.RommFlag == false ? "No" : "";
                    worksheet2.Cells[riskRowNo, 8].Value = risk.Justification;
                    worksheet2.Cells[riskRowNo, 9].Value = risk.IsRiskFraud == true ? "Yes" : risk.IsRiskFraud == false ? "No" : "";
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontSize = 9,
                        FontName = UCExcelConstants.Verdana,
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
                    };
                    if (risk.ControlDetailsDtos == null || risk.ControlDetailsDtos.Count == 0)
                    {
                        ApplyStylesToCellsRange(worksheet2.Cells[riskRowNo, 2, riskRowNo, 18], excelDataStyle);
                    }
                    else
                    {
                        foreach (var control in risk.ControlDetailsDtos)
                        {
                            int iucRowNo = 0;
                            worksheet2.Cells[ControlRowNo, 10].Value = control.ControlId;
                            worksheet2.Cells[ControlRowNo, 11].Value = control.ControlDescription;
                            worksheet2.Cells[ControlRowNo, 12].Value = control.NatureControl;
                            worksheet2.Cells[ControlRowNo, 13].Value = control.ITSystemName;
                            worksheet2.Cells[ControlRowNo, 14].Value = control.ControlFrequencyName;
                            worksheet2.Cells[ControlRowNo, 15].Value = control.ControlOwner;

                            if (control.IUCDetails == null || control.IUCDetails.Count == 0)
                            {
                                ApplyStylesToCellsRange(worksheet2.Cells[ControlRowNo, 2, ControlRowNo, 18], excelDataStyle);
                            }
                            else
                            {
                                foreach (var iuc in control.IUCDetails)
                                {
                                    worksheet2.Cells[iucRowNo + ControlRowNo, 16].Value = iuc.IUCId;
                                    worksheet2.Cells[iucRowNo + ControlRowNo, 17].Value = iuc.IUCDescription;
                                    worksheet2.Cells[iucRowNo + ControlRowNo, 18].Value = iuc.IUCSource;
                                    ApplyStylesToCellsRange(worksheet2.Cells[iucRowNo + ControlRowNo, 2, iucRowNo + ControlRowNo, 18], excelDataStyle);
                                    iucRowNo += 1;
                                }
                            }
                            ControlRowNo = worksheet2.Dimension.End.Row + 1;
                        }
                    }
                }
            }
            worksheet2.Cells.AutoFitColumns();
            worksheet2.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
            SetColumnWidth(worksheet2, columnWidths2);
        }

        private void fetchUABDetails(ExcelWorksheet worksheet1, EngagementUabUpResponseDto engagementUabUpResponseDto, EngagementDetail engagementDetails)
        {
            ExcelDataStyle excelDataStyle = new ExcelDataStyle();
            Dictionary<int, double> columnWidths1 = new Dictionary<int, double>()
                     {
                         {1,4 },
                         {2,29.7 },
                         {3,22.3 },
                         {4,34.4 },
                         {5,24.9 },
                         {6,18.9 },
                         {7,22.7 },
                         {8,20.4 },
                         {9,19.7 },
                         {10,18.9 }
                     };
            worksheet1.Cells[1, 2].Value = $"{UCExcelConstants.EngCode} {engagementDetails.EngagementCode}";
            worksheet1.Cells[2, 2].Value = $"{UCExcelConstants.AuditEndYear} {GetFormattedAuditYear(engagementDetails?.PeriodEnd)}";
            excelDataStyle = new ExcelDataStyle { FontBold = true, CellsFontColor = UCExcelConstants.CellFontColor, FontName = UCExcelConstants.Verdana, FontSize = 9 };
            ApplyStylesToCellsRange(worksheet1.Cells[1, 2, 2, 2], excelDataStyle);

            worksheet1.Cells[4, 2].Value = $"{UCExcelConstants.SectionName} {engagementUabUpResponseDto.EngagementFsUabUpDtos[0]?.ItemName}";
            worksheet1.Cells[5, 2].Value = $"{UCExcelConstants.UABStep}";
            excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = UCExcelConstants.Verdana, FontSize = 9 };
            ApplyStylesToCellsRange(worksheet1.Cells[4, 2, 5, 2], excelDataStyle);

            MergeRowsAndColumns(worksheet1, 7, 2, 7, 8);
            worksheet1.Cells[7, 2].RichText.Add(UCExcelConstants.AuditorMisstatements);
            var boldText = worksheet1.Cells[7, 2].RichText.Add(UCExcelConstants.AuditorMisstatementNotes);
            boldText.Bold = true;

            excelDataStyle = new ExcelDataStyle
            {
                ExcelFillStylePattern = ExcelFillStyle.Solid,
                CellsBgColor = UCExcelConstants.AuditorMisstatementCellBgColor,
                FontName = UCExcelConstants.Verdana,
                FontSize = 9,
                WrapText = true,
                BorderStyle = ExcelBorderStyle.Thin,
                BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
            };
            ApplyStylesToCellsRange(worksheet1.Cells[7, 2, 7, 8], excelDataStyle);

            worksheet1.Row(7).Height = 122.4;


            foreach (var engagementFsUab in engagementUabUpResponseDto.EngagementFsUabUpDtos)
            {
                int questionHeadingRowNo = worksheet1.Dimension.End.Row + 2;
                worksheet1.Cells[questionHeadingRowNo, 2].Value = engagementFsUab.QuestionId;
                worksheet1.Cells[questionHeadingRowNo, 3].Value = engagementFsUab.QuestionName;
                MergeRowsAndColumns(worksheet1, questionHeadingRowNo, 3, questionHeadingRowNo, 8);
                worksheet1.Cells[questionHeadingRowNo, 9].Value = UCExcelConstants.ProcessID;
                worksheet1.Cells[questionHeadingRowNo, 10].Value = UCExcelConstants.ProcessName;
                excelDataStyle = new ExcelDataStyle
                {
                    FontBold = true,
                    FontName = UCExcelConstants.Verdana,
                    FontSize = 9,
                    ExcelFillStylePattern = ExcelFillStyle.Solid,
                    CellsBgColor = UCExcelConstants.ProcessIDBgColor,
                    CellsFontColor = UCExcelConstants.ProcessIDFontColor,
                    WrapText = true,
                    BorderStyle = ExcelBorderStyle.Thin,
                    BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
                };
                ApplyStylesToCellsRange(worksheet1.Cells[questionHeadingRowNo, 2, questionHeadingRowNo, 10], excelDataStyle);
                SetRowHeightForMergedCells(worksheet1, questionHeadingRowNo, 3, 8, columnWidths1);

                foreach (var process in engagementFsUab.EngProcessDetailResponseDtos)
                {
                    int processRowNo = worksheet1.Dimension.End.Row + 1;

                    worksheet1.Cells[processRowNo, 9].Value = process.ProcessId;
                    worksheet1.Cells[processRowNo, 10].Value = process.ProcessName;
                    excelDataStyle = new ExcelDataStyle
                    {
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = UCExcelConstants.AuditorMisstatementCellBgColor,
                        FontName = UCExcelConstants.Verdana,
                        FontSize = 9,
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
                    };
                    ApplyStylesToCellsRange(worksheet1.Cells[processRowNo, 9, processRowNo, 10], excelDataStyle);
                }

                worksheet1.Cells[questionHeadingRowNo + 1, 2].Value = engagementFsUab.Response;
                worksheet1.Cells[questionHeadingRowNo + 1, 2, questionHeadingRowNo + engagementFsUab.EngProcessDetailResponseDtos.Count(), 8].Merge = true;
                excelDataStyle = new ExcelDataStyle
                {
                    FontName = UCExcelConstants.Verdana,
                    FontSize = 9,
                    WrapText = true,
                    BorderStyle = ExcelBorderStyle.Thin,
                    BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
                };
                ApplyStylesToCellsRange(worksheet1.Cells[questionHeadingRowNo + 1, 2, questionHeadingRowNo + engagementFsUab.EngProcessDetailResponseDtos.Count(), 8], excelDataStyle);
                SetRowHeightForMergedCells(worksheet1, questionHeadingRowNo + 1, 2, 8, columnWidths1);
                //Risk
                int RiskHeadingRowNo = worksheet1.Dimension.End.Row + 2;
                worksheet1.Cells[RiskHeadingRowNo, 2].Value = UCExcelConstants.ProcessID;
                worksheet1.Cells[RiskHeadingRowNo, 3].Value = UCExcelConstants.RiskId;
                worksheet1.Cells[RiskHeadingRowNo, 4].Value = UCExcelConstants.RiskDescription;
                worksheet1.Cells[RiskHeadingRowNo, 5].Value = UCExcelConstants.FSLevelItem;
                worksheet1.Cells[RiskHeadingRowNo, 6].Value = UCExcelConstants.Branch;
                worksheet1.Cells[RiskHeadingRowNo, 7].Value = UCExcelConstants.Assertion;
                worksheet1.Cells[RiskHeadingRowNo, 8].Value = UCExcelConstants.RiskMisstatement;
                worksheet1.Cells[RiskHeadingRowNo, 9].Value = UCExcelConstants.Justification;
                excelDataStyle = new ExcelDataStyle
                {
                    FontBold = true,
                    FontName = UCExcelConstants.Verdana,
                    FontSize = 9,
                    ExcelFillStylePattern = ExcelFillStyle.Solid,
                    CellsBgColor = UCExcelConstants.RiskBgColor,
                    CellsFontColor = UCExcelConstants.ProcessIDFontColor,
                    WrapText = true,
                    HorizontalAlignment = ExcelHorizontalAlignment.Center,
                    BorderStyle = ExcelBorderStyle.Thin,
                    BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
                };
                ApplyStylesToCellsRange(worksheet1.Cells[RiskHeadingRowNo, 2, RiskHeadingRowNo, 9], excelDataStyle);

                foreach (var risk in engagementFsUab.engagementFsRiskDtos)
                {
                    string Assertions = string.Empty, FSLevelAssignedTo = string.Empty, Branch = string.Empty;
                    if (risk.EngRiskAssertionsDtos != null && risk.EngRiskAssertionsDtos.Count() > 0)
                    {
                        Assertions = string.Join(",", risk.EngRiskAssertionsDtos.Where(k => k.AssertionName != null).Select(k => k.AssertionName + "-" + k.ClassificationName).ToArray());
                    }
                    if (risk.EngagementBranchDetailDtos != null && risk.EngagementBranchDetailDtos.Count() > 0)
                    {
                        Branch = string.Join(",", risk.EngagementBranchDetailDtos.Where(k => k.BranchLocation != null).Select(k => k.BranchLocation).ToArray());
                    }
                    if (risk.FSLevelAssignedSectionDtos != null && risk.FSLevelAssignedSectionDtos.Count() > 0)
                    {
                        FSLevelAssignedTo = string.Join(",", risk.FSLevelAssignedSectionDtos.Where(k => k.ItemName != null).Select(k => k.ItemName).ToArray());
                    }
                    int processRowNumber = worksheet1.Dimension.End.Row + 1;
                    worksheet1.Cells[processRowNumber, 2].Value = risk.ProcessId;
                    worksheet1.Cells[processRowNumber, 3].Value = risk.RiskId;
                    worksheet1.Cells[processRowNumber, 4].Value = risk.RiskDescription;
                    worksheet1.Cells[processRowNumber, 5].Value = FSLevelAssignedTo;
                    worksheet1.Cells[processRowNumber, 6].Value = Branch;
                    worksheet1.Cells[processRowNumber, 7].Value = Assertions;
                    worksheet1.Cells[processRowNumber, 8].Value = risk.Rommflag == true ? "Yes" : risk.Rommflag == false ? "No" : "";
                    worksheet1.Cells[processRowNumber, 9].Value = risk.Justification;
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontSize = 9,
                        FontName = UCExcelConstants.Verdana,
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = UCExcelConstants.AuditorMisstatementBorderColor
                    };
                    ApplyStylesToCellsRange(worksheet1.Cells[processRowNumber, 2, processRowNumber, 9], excelDataStyle);
                }

            }
            worksheet1.Cells.AutoFitColumns();
            worksheet1.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
            SetColumnWidth(worksheet1, columnWidths1);

        }

        public string GetItemName(string ItemId)
        {
            return _adatDBContext.MasterAfBasePackSectionConfigs.Where(k => k.SectionCode == ItemId).Select(k => k.SectionName).FirstOrDefault();
        }
        public byte[] GetAPAExcel(string EngCode, string ItemId, string ItemCategory, string ItemName)
        {
            byte[] excelContent = new byte[] { };
            try
            {
                EngagementDetail engagementDetails = GetEngagementDetailsByEngCode(EngCode);
                APAExcelDto aPAExcelDto = _riskRepository.GetAPAExcel(EngCode, ItemId, ItemCategory);
                if (aPAExcelDto.APARiskDtos != null && aPAExcelDto.APARiskDtos.Count > 0)
                {
                    ExcelPackage.LicenseContext = LicenseContext.Commercial;
                    ExcelDataStyle excelDataStyle = new ExcelDataStyle();
                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Audit Plan By Account");
                        worksheet.Protection.IsProtected = true;
                        worksheet.Protection.SetPassword(_appSettings.ExcelPassword);
                        RemoveExcelBorder(worksheet);
                        Dictionary<int, double> columnWidths = new Dictionary<int, double>()
                    {
                        {1,4 },
                        {2,15.9 },
                        {3,19.3 },
                        {4,17.4 },
                        {5,20.5 },
                        {6,23.5 },
                        {7,17.5 },
                        {8,18.9 },
                        {9,13.1 },
                        {10,18.5 },
                        {11,14.8 },
                        {12,23.8 },
                        {13, 23.4},
                        {14,18.6 },
                        {15, 18.9},
                        {16, 25.7},
                        {17, 14.1},
                        {18, 15.1},
                        {19, 13.1},
                        {20, 16.9},
                        {21,20.5 },
                        {22, 25.5},
                        {23, 23.5},
                        {24, 17.3},
                        {25, 21.7},
                        {26, 22.7},
                        {27, 20.7},
                        {28, 20.7},
                        {29, 20.7},
                        {30, 18.9},
                        {31,20.1 },
                        {32, 14.1},
                        {33, 17.1},
                        {34,13.1 }
                    };
                        worksheet.Cells[1, 2].Value = $"Engagement code: {EngCode}";
                        worksheet.Cells[2, 2].Value = "Audit for the year ended " + GetFormattedAuditYear(engagementDetails?.PeriodEnd);
                        excelDataStyle = new ExcelDataStyle { FontBold = true, CellsFontColor = "#0070C0", FontName = "Verdana", FontSize = 9 };
                        ApplyStylesToCellsRange(worksheet.Cells[1, 2, 2, 2], excelDataStyle);

                        worksheet.Cells[4, 2].Value = $"{ItemName}";
                        worksheet.Cells[5, 2].Value = $"Audit Plan By Account";
                        excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = "Verdana", FontSize = 9 };
                        ApplyStylesToCellsRange(worksheet.Cells[4, 2, 5, 2], excelDataStyle);
                        int RiskHeadingRowNo = worksheet.Dimension.End.Row + 1;
                        worksheet.Cells[RiskHeadingRowNo, 2].Value = "Process ID";
                        worksheet.Cells[RiskHeadingRowNo, 3].Value = "Process description";
                        worksheet.Cells[RiskHeadingRowNo, 4].Value = "Risk ID";
                        worksheet.Cells[RiskHeadingRowNo, 5].Value = "Description of risk of material misstatement";
                        worksheet.Cells[RiskHeadingRowNo, 6].Value = "FS Level assigned to (GL Description/FS Notes/FS Lines)";
                        worksheet.Cells[RiskHeadingRowNo, 7].Value = "Branch/ Division/Unit";
                        worksheet.Cells[RiskHeadingRowNo, 8].Value = "Assertions";
                        worksheet.Cells[RiskHeadingRowNo, 9].Value = "Due to Fraud";
                        // worksheet.Cells[RiskHeadingRowNo, 10].Value = "Classification of risk";
                        worksheet.Cells[RiskHeadingRowNo, 10].Value = "Control ID";
                        worksheet.Cells[RiskHeadingRowNo, 11].Value = "Description of control activity";
                        worksheet.Cells[RiskHeadingRowNo, 12].Value = "Nature of control (Manual/Review/Automated/Semi-Automated)";
                        worksheet.Cells[RiskHeadingRowNo, 13].Value = "Relevant IT System (Automated Controls)";
                        worksheet.Cells[RiskHeadingRowNo, 14].Value = "Control frequency";
                        worksheet.Cells[RiskHeadingRowNo, 15].Value = "Control performed by (Name and designation all-preparer,reviewer/approver)";
                        worksheet.Cells[RiskHeadingRowNo, 16].Value = "IUD ID";
                        worksheet.Cells[RiskHeadingRowNo, 17].Value = "Information Used In Control (IUC)";
                        worksheet.Cells[RiskHeadingRowNo, 18].Value = "Whether IUC is system generated or manual";
                        worksheet.Cells[RiskHeadingRowNo, 19].Value = "Dependent Control ID";
                        worksheet.Cells[RiskHeadingRowNo, 20].Value = "Procedure for testing Design & Implementation";
                        worksheet.Cells[RiskHeadingRowNo, 21].Value = "Conclusion on Testing Design";
                        worksheet.Cells[RiskHeadingRowNo, 22].Value = "Conclusion on Testing Implementation";
                        worksheet.Cells[RiskHeadingRowNo, 23].Value = "Risk Associated With Control";
                        worksheet.Cells[RiskHeadingRowNo, 24].Value = "Operating Procedure ID";
                        worksheet.Cells[RiskHeadingRowNo, 25].Value = "Operating effectiveness testing procedure";
                        worksheet.Cells[RiskHeadingRowNo, 26].Value = "Nature of Operating effectiveness testing procedure";
                        worksheet.Cells[RiskHeadingRowNo, 27].Value = "Timing of Operating effectiveness testing procedure";
                        worksheet.Cells[RiskHeadingRowNo, 28].Value = "Extent of Operating effectiveness testing procedure";
                        worksheet.Cells[RiskHeadingRowNo, 29].Value = "Substantive Procedure ID";
                        worksheet.Cells[RiskHeadingRowNo, 30].Value = "Substantive testing procedure";
                        worksheet.Cells[RiskHeadingRowNo, 31].Value = "IPE ID";
                        worksheet.Cells[RiskHeadingRowNo, 32].Value = "IPE";
                        worksheet.Cells[RiskHeadingRowNo, 33].Value = "Whether IPE is system generated or manual";
                        excelDataStyle = new ExcelDataStyle
                        {
                            FontBold = true,
                            FontName = "Verdana",
                            FontSize = 9,
                            ExcelFillStylePattern = ExcelFillStyle.Solid,
                            CellsBgColor = "#002C6E",
                            CellsFontColor = "#FFFFFF",
                            WrapText = true,
                            HorizontalAlignment = ExcelHorizontalAlignment.Left,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#002C6E"
                        };
                        ApplyStylesToCellsRange(worksheet.Cells[RiskHeadingRowNo, 2, RiskHeadingRowNo, 33], excelDataStyle);

                        foreach (var risk in aPAExcelDto.APARiskDtos)
                        {

                            var ControlMergeCount = 0;
                            var STMergeCount = 0;
                            var ProcessMergeCount = 0;
                            var RiskMergeCount = 0;

                            string Assertions = string.Empty, FSLevelAssignedTo = string.Empty, Branch = string.Empty;
                            if (risk.EngRiskAssertionsDtos != null && risk.EngRiskAssertionsDtos.Count() > 0)
                                Assertions = string.Join(",", risk.EngRiskAssertionsDtos.Where(k => k.AssertionName != null).Select(k => k.AssertionName + "-" + k.ClassificationName).ToArray());

                            if (risk.EngBranchDtos != null && risk.EngBranchDtos.Count() > 0)
                                Branch = string.Join(",", risk.EngBranchDtos.Where(k => k.BranchLocation != null).Select(k => k.BranchLocation).ToArray());

                            if (risk.FsLevelAssignedSectionDtos != null && risk.FsLevelAssignedSectionDtos.Count() > 0)
                                FSLevelAssignedTo = string.Join(",", risk.FsLevelAssignedSectionDtos.Where(k => k.ItemName != null).Select(k => k.ItemName).ToArray());

                            int riskRowNo = worksheet.Dimension.End.Row + 1;
                            int ControlRowNo = riskRowNo;
                            int STRowNo = riskRowNo;
                            int ProcrssRowNo = riskRowNo;
                            worksheet.Cells[riskRowNo, 4].Value = risk.RiskId;
                            worksheet.Cells[riskRowNo, 5].Value = risk.RommDescription;
                            worksheet.Cells[riskRowNo, 6].Value = FSLevelAssignedTo;
                            worksheet.Cells[riskRowNo, 7].Value = Branch;
                            worksheet.Cells[riskRowNo, 8].Value = Assertions;
                            worksheet.Cells[riskRowNo, 9].Value = risk.IsRiskFraud == true ? "Yes" : risk.IsRiskFraud == false ? "No" : "";
                            excelDataStyle = new ExcelDataStyle
                            {
                                FontSize = 9,
                                FontName = "Verdana",
                                WrapText = true,
                                BorderStyle = ExcelBorderStyle.Thin,
                                BorderColor = "#000000"
                            };
                            if (risk.APAControlDtos == null || risk.APAControlDtos.Count == 0)
                                ApplyStylesToCellsRange(worksheet.Cells[riskRowNo, 2, riskRowNo, 33], excelDataStyle);

                            else
                            {
                                foreach (var control in risk.APAControlDtos)
                                {

                                    ApplyStylesToCellsRange(worksheet.Cells[riskRowNo, 2, riskRowNo, 33], excelDataStyle);
                                    int iucRowNo = 0;
                                    if (control.APAIUCDtos == null || control.APAIUCDtos.Count == 0)
                                        ApplyStylesToCellsRange(worksheet.Cells[ControlRowNo, 2, ControlRowNo, 33], excelDataStyle);
                                    else
                                    {
                                        foreach (var iuc in control.APAIUCDtos)
                                        {
                                            worksheet.Cells[iucRowNo + ControlRowNo, 16].Value = iuc.IUCId;
                                            worksheet.Cells[iucRowNo + ControlRowNo, 17].Value = iuc.IUCDescription;
                                            worksheet.Cells[iucRowNo + ControlRowNo, 18].Value = iuc.Origin;
                                            ApplyStylesToCellsRange(worksheet.Cells[iucRowNo + ControlRowNo, 2, iucRowNo + ControlRowNo, 33], excelDataStyle);
                                            iucRowNo += 1;

                                        }
                                    }
                                    // This condition for merging control details if the iuc count is above one
                                    if (control.APAIUCDtos.Count > 1)
                                    {
                                        ControlMergeCount = ControlMergeCount + control.APAIUCDtos.Count;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 10, ControlRowNo + (control.APAIUCDtos.Count - 1), 10);
                                        worksheet.Cells[ControlRowNo, 10].Value = control.ControlId;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 11, ControlRowNo + (control.APAIUCDtos.Count - 1), 11);
                                        worksheet.Cells[ControlRowNo, 11].Value = control.ControlDescription;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 12, ControlRowNo + (control.APAIUCDtos.Count - 1), 12);
                                        worksheet.Cells[ControlRowNo, 12].Value = control.NatureOfControl;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 13, ControlRowNo + (control.APAIUCDtos.Count - 1), 13);
                                        worksheet.Cells[ControlRowNo, 13].Value = control.Itsystem;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 14, ControlRowNo + (control.APAIUCDtos.Count - 1), 14);
                                        worksheet.Cells[ControlRowNo, 14].Value = control.ControlFrequency;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 15, ControlRowNo + (control.APAIUCDtos.Count - 1), 15);
                                        worksheet.Cells[ControlRowNo, 15].Value = control.ControlOwner;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 20, ControlRowNo + (control.APAIUCDtos.Count - 1), 20);
                                        worksheet.Cells[ControlRowNo, 20].Value = control.DiimplementationProcedure;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 21, ControlRowNo + (control.APAIUCDtos.Count - 1), 21);
                                        worksheet.Cells[ControlRowNo, 21].Value = control.DesignOfControlConclusion;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 22, ControlRowNo + (control.APAIUCDtos.Count - 1), 22);
                                        worksheet.Cells[ControlRowNo, 22].Value = control.ImplementationOfControlConclusion;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 23, ControlRowNo + (control.APAIUCDtos.Count - 1), 23);
                                        worksheet.Cells[ControlRowNo, 23].Value = control.RiskAssociateWithControl;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 24, ControlRowNo + (control.APAIUCDtos.Count - 1), 24);
                                        worksheet.Cells[ControlRowNo, 24].Value = control.OEID;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 25, ControlRowNo + (control.APAIUCDtos.Count - 1), 25);
                                        worksheet.Cells[ControlRowNo, 25].Value = control.OEDescription;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 26, ControlRowNo + (control.APAIUCDtos.Count - 1), 26);
                                        worksheet.Cells[ControlRowNo, 26].Value = control.OENature;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 27, ControlRowNo + (control.APAIUCDtos.Count - 1), 27);
                                        worksheet.Cells[ControlRowNo, 27].Value = control.OETiming;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 28, ControlRowNo + (control.APAIUCDtos.Count - 1), 28);
                                        worksheet.Cells[ControlRowNo, 28].Value = control.OEExtent;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 19, ControlRowNo + (control.APAIUCDtos.Count - 1), 19);
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 20, ControlRowNo + (control.APAIUCDtos.Count - 1), 20);
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 23, ControlRowNo + (control.APAIUCDtos.Count - 1), 23);
                                        ApplyStylesToCellsRange(worksheet.Cells[ControlRowNo, 2, ControlRowNo, 33], excelDataStyle);
                                        ControlRowNo = ControlRowNo + control.APAIUCDtos.Count;
                                    }
                                    else
                                    {
                                        ControlMergeCount = ControlMergeCount + 1;
                                        worksheet.Cells[ControlRowNo, 10].Value = control.ControlId;
                                        worksheet.Cells[ControlRowNo, 11].Value = control.ControlDescription;
                                        worksheet.Cells[ControlRowNo, 12].Value = control.NatureOfControl;
                                        worksheet.Cells[ControlRowNo, 13].Value = control.Itsystem;
                                        worksheet.Cells[ControlRowNo, 14].Value = control.ControlFrequency;
                                        worksheet.Cells[ControlRowNo, 15].Value = control.ControlOwner;
                                        worksheet.Cells[ControlRowNo, 20].Value = control.DiimplementationProcedure;
                                        worksheet.Cells[ControlRowNo, 21].Value = control.DesignOfControlConclusion;
                                        worksheet.Cells[ControlRowNo, 22].Value = control.ImplementationOfControlConclusion;
                                        worksheet.Cells[ControlRowNo, 23].Value = control.RiskAssociateWithControl;
                                        worksheet.Cells[ControlRowNo, 24].Value = control.OEID;
                                        worksheet.Cells[ControlRowNo, 25].Value = control.OEDescription;
                                        worksheet.Cells[ControlRowNo, 26].Value = control.OENature;
                                        worksheet.Cells[ControlRowNo, 27].Value = control.OETiming;
                                        worksheet.Cells[ControlRowNo, 28].Value = control.OEExtent;
                                        ApplyStylesToCellsRange(worksheet.Cells[ControlRowNo, 2, ControlRowNo, 33], excelDataStyle);
                                        ControlRowNo = ControlRowNo + 1;
                                    }
                                }
                            }

                            if (risk.APAStDetailsDtos == null || risk.APAStDetailsDtos.Count == 0)
                                ApplyStylesToCellsRange(worksheet.Cells[riskRowNo, 2, riskRowNo, 33], excelDataStyle);

                            else
                            {
                                foreach (var ST in risk.APAStDetailsDtos)
                                {
                                    int ipeRowNo = 0;
                                    if (ST.APAIPEDetailsDtos == null || ST.APAIPEDetailsDtos.Count == 0)
                                        ApplyStylesToCellsRange(worksheet.Cells[STRowNo, 2, STRowNo, 33], excelDataStyle);

                                    else
                                    {
                                        foreach (var ipe in ST.APAIPEDetailsDtos)
                                        {
                                            worksheet.Cells[ipeRowNo + STRowNo, 31].Value = ipe.Ipeid;
                                            worksheet.Cells[ipeRowNo + STRowNo, 32].Value = ipe.Ipedescription;
                                            worksheet.Cells[ipeRowNo + STRowNo, 33].Value = ipe.Ipesource;
                                            ApplyStylesToCellsRange(worksheet.Cells[ipeRowNo + STRowNo, 2, ipeRowNo + STRowNo, 33], excelDataStyle);
                                            ipeRowNo += 1;
                                        }

                                    }
                                    // This condition for merging St details if the ipe count is above one 
                                    if (ST.APAIPEDetailsDtos.Count > 1)
                                    {
                                        STMergeCount = STMergeCount + ST.APAIPEDetailsDtos.Count;
                                        MergeRowsAndColumns(worksheet, STRowNo, 29, STRowNo + (ST.APAIPEDetailsDtos.Count - 1), 29);
                                        worksheet.Cells[STRowNo, 29].Value = ST.STID;
                                        MergeRowsAndColumns(worksheet, STRowNo, 30, STRowNo + (ST.APAIPEDetailsDtos.Count - 1), 30);
                                        worksheet.Cells[STRowNo, 30].Value = ST.STIDDescription;
                                        STRowNo = STRowNo + ST.APAIPEDetailsDtos.Count;
                                    }
                                    else
                                    {
                                        STMergeCount = STMergeCount + 1;
                                        ApplyStylesToCellsRange(worksheet.Cells[STRowNo, 29], excelDataStyle);
                                        worksheet.Cells[STRowNo, 29].Value = ST.STID;
                                        worksheet.Cells[STRowNo, 30].Value = ST.STIDDescription;
                                        STRowNo += 1;
                                    }

                                }
                            }
                            if (risk.APAProcessDtos != null && risk.APAProcessDtos.Count > 1)
                                ProcessMergeCount = ProcessMergeCount + risk.APAProcessDtos.Count;
                            else
                                ProcessMergeCount = ProcessMergeCount + 1;

                            if (risk.APAProcessDtos == null || risk.APAProcessDtos.Count == 0)
                                ApplyStylesToCellsRange(worksheet.Cells[ProcrssRowNo, 2, ProcrssRowNo, 33], excelDataStyle);
                            else
                            {
                                foreach (var process in risk.APAProcessDtos)
                                {
                                    worksheet.Cells[ProcrssRowNo, 2].Value = process.ProcessId;
                                    worksheet.Cells[ProcrssRowNo, 3].Value = process.ProcessDescription;

                                    ApplyStylesToCellsRange(worksheet.Cells[ProcrssRowNo, 2, ProcrssRowNo, 33], excelDataStyle);
                                    ProcrssRowNo = ProcrssRowNo + 1;
                                }
                            }

                            // Getting maximum count from St,Control, and Process this is for merging risk details with highest count
                            var l = new List<int>() { ProcessMergeCount, ControlMergeCount, STMergeCount };
                            RiskMergeCount = l.Max();
                            if (RiskMergeCount > 1)
                            {

                                // Only if the count is above one means, we need to merge, otherwise no need to merge the cells
                                if (ProcessMergeCount == 0)
                                {
                                    MergeRowsAndColumns(worksheet, riskRowNo, 2, riskRowNo + (RiskMergeCount - 1), 2);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 3, riskRowNo + (RiskMergeCount - 1), 3);
                                }
                                if (risk.APAStDetailsDtos?.Count == 0)
                                {
                                    MergeRowsAndColumns(worksheet, riskRowNo, 29, riskRowNo + (RiskMergeCount - 1), 29);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 30, riskRowNo + (RiskMergeCount - 1), 30);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 31, riskRowNo + (RiskMergeCount - 1), 31);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 32, riskRowNo + (RiskMergeCount - 1), 32);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 33, riskRowNo + (RiskMergeCount - 1), 33);
                                }
                                if (risk.APAControlDtos.Count == 0)
                                {
                                    MergeRowsAndColumns(worksheet, riskRowNo, 10, riskRowNo + (RiskMergeCount - 1), 10);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 11, riskRowNo + (RiskMergeCount - 1), 11);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 12, riskRowNo + (RiskMergeCount - 1), 12);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 13, riskRowNo + (RiskMergeCount - 1), 13);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 14, riskRowNo + (RiskMergeCount - 1), 14);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 15, riskRowNo + (RiskMergeCount - 1), 15);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 21, riskRowNo + (RiskMergeCount - 1), 21);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 22, riskRowNo + (RiskMergeCount - 1), 22);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 23, riskRowNo + (RiskMergeCount - 1), 23);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 24, riskRowNo + (RiskMergeCount - 1), 24);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 25, riskRowNo + (RiskMergeCount - 1), 25);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 26, riskRowNo + (RiskMergeCount - 1), 26);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 27, riskRowNo + (RiskMergeCount - 1), 27);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 28, riskRowNo + (RiskMergeCount - 1), 28);
                                }

                                MergeRowsAndColumns(worksheet, riskRowNo, 4, riskRowNo + (RiskMergeCount - 1), 4);
                                MergeRowsAndColumns(worksheet, riskRowNo, 5, riskRowNo + (RiskMergeCount - 1), 5);
                                MergeRowsAndColumns(worksheet, riskRowNo, 6, riskRowNo + (RiskMergeCount - 1), 6);
                                MergeRowsAndColumns(worksheet, riskRowNo, 7, riskRowNo + (RiskMergeCount - 1), 7);
                                MergeRowsAndColumns(worksheet, riskRowNo, 8, riskRowNo + (RiskMergeCount - 1), 8);
                                MergeRowsAndColumns(worksheet, riskRowNo, 9, riskRowNo + (RiskMergeCount - 1), 9);

                            }
                            // After merging the cells, removing border for adjusting the count, for ex, Overall count is 7, St is 3, control is 5 means, St having 5 empty cells, so then we need to remove the last index of st cells to maximum count.
                            if (risk.APAProcessDtos != null && risk.APAProcessDtos.Count >= 1 && risk.APAProcessDtos.Count < RiskMergeCount)
                            {
                                RemoveBorder(riskRowNo + (ProcessMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 2);
                                RemoveBorder(riskRowNo + (ProcessMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 3);
                            }
                            if (STMergeCount >= 1 && STMergeCount < RiskMergeCount)
                            {
                                RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 29);
                                RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 30);
                                RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 31);
                                RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 32);
                                RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 33);
                            }
                            if (ControlMergeCount >= 1 && ControlMergeCount < RiskMergeCount)
                            {
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 10);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 11);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 12);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 13);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 14);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 15);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 16);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 17);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 18);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 19);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 20);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 21);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 22);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 23);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 24);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 25);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 26);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 27);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 28);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 29);
                            }

                        }
                        // Remove St Id Border its mentioned because st is not related to control, so that look wise differ from control
                        RemoveBorder(7, worksheet.Dimension.End.Row, worksheet, 29);
                        worksheet.Cells.AutoFitColumns();
                        worksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                        SetColumnWidth(worksheet, columnWidths);
                        excelContent = package.GetAsByteArray();
                        var FolderPathName = FindFolderPathName(engagementDetails, ItemId, Constants.APA);
                        string FilePath = UploadExcelToSPSiteAndSavePath(engagementDetails.AuditFirmClientDetailsId, EngCode, ItemId, null, Constants.APA, FolderPathName, excelContent);

                    }
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return excelContent;
        }
        private void RemoveBorder(int v, int row, ExcelWorksheet Ec, int index)
        {
            for (int i = v; i <= row; i++)
            {

                var borderStyle = ExcelBorderStyle.Thin;
                var borderColor = System.Drawing.Color.White;

                Ec.Cells[i, index].Style.Border.Top.Style = borderStyle;
                Ec.Cells[i, index].Style.Border.Top.Color.SetColor(borderColor);
                if (i != Ec.Dimension.End.Row)
                {
                    Ec.Cells[i, index].Style.Border.Bottom.Style = borderStyle;
                    Ec.Cells[i, index].Style.Border.Bottom.Color.SetColor(borderColor);
                }

            }
        }

        public byte[] GetRAPExcel(string EngCode, string ItemId, string ItemCategory, string ItemName)
        {
            byte[] excelContent = new byte[] { };
            try
            {
                EngagementDetail engagementDetails = GetEngagementDetailsByEngCode(EngCode);
                APAExcelDto aPAExcelDto = _riskRepository.GetRAPExcel(EngCode, ItemId, ItemCategory);
                if (aPAExcelDto.APARiskDtos != null && aPAExcelDto.APARiskDtos.Count > 0)
                {
                    ExcelPackage.LicenseContext = LicenseContext.Commercial;
                    ExcelDataStyle excelDataStyle = new ExcelDataStyle();
                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("RAP");
                        worksheet.Protection.IsProtected = true;
                        worksheet.Protection.SetPassword(_appSettings.ExcelPassword);
                        RemoveExcelBorder(worksheet);
                        Dictionary<int, double> columnWidths = new Dictionary<int, double>()
                    {
                        {1,4 },
                        {2,15.9 },
                        {3,19.3 },
                        {4,17.4 },
                        {5,20.5 },
                        {6,23.5 },
                        {7,17.5 },
                        {8,18.9 },
                        {9,13.1 },
                        {10,18.5 },
                        {11,14.8 },
                        {12,23.8 },
                        {13, 23.4},
                        {14,18.6 },
                        {15, 18.9},
                        {16, 25.7},
                        {17, 14.1},
                        {18, 15.1},
                        {19, 13.1},
                        {20, 16.9},
                        {21,20.5 },
                        {22, 25.5},
                        {23, 23.5},
                        {24, 17.3},
                        {25, 21.7},
                        {26, 22.7},
                        {27, 20.7},
                        {28, 20.7},
                        {29, 20.7},
                        {30, 18.9},
                        {31,20.1 },
                        {32, 14.1},
                        {33, 17.1},
                        {34,13.1 }
                    };
                        //APAExcelDto aPAExcelDto = JsonConvert.DeserializeObject<APAExcelDto>("{\r\n  \"apaRiskDtos\": [\r\n     {\r\n      \"apaProcessDtos\": [\r\n        {\r\n          \"processId\": \"PPE-UPC-P02\",\r\n          \"processDescription\": \"Raising purchase requisitions and purchase orders\"\r\n        },\r\n        {\r\n          \"processId\": \"PPE-UPC-P03\",\r\n          \"processDescription\": \"Receipt of capital goods, preparation of Goods Receipt Note (GRN) and recording purchase\"\r\n        },\r\n        {\r\n          \"processId\": \"PPE-UPC-P04\",\r\n          \"processDescription\": \"Capitalisation of assets purchased including measurement of the property, plant and equipment and componentisation\"\r\n        }],\r\n      \"riskId\": \"PPE-R-06\",\r\n      \"rommDescription\": \"Expenditure of a non-capital nature (e.g., repairs and maintenance) has been incorrectly capitalised and vice-versa\",\r\n      \"fsLevelAssignedSectionDtos\": [\r\n         {\r\n        \"itemId\": \"1060000\",\r\n        \"itemName\": \"Property, plant and equipment (Net)\",\r\n        \"isNewFS\": false,\r\n        \"isFSEditable\": false\r\n      },\r\n      {\r\n        \"itemId\": \"1080000\",\r\n        \"itemName\": \"Capital work-in-progress\",\r\n        \"isNewFS\": false,\r\n        \"isFSEditable\": false\r\n      },\r\n      {\r\n        \"itemId\": \"1490000\",\r\n        \"itemName\": \"Other expenses\",\r\n        \"isNewFS\": false,\r\n        \"isFSEditable\": false\r\n      }\r\n        ],\r\n      \"engBranchDtos\": [\r\n      {\r\n        \"branchLocation\": \"CL\",\r\n        \"branchId\": 10\r\n      },\r\n      {\r\n\r\n        \"branchLocation\": \"Bangalore\",\r\n        \"branchId\": 11\r\n      }\r\n    ],\r\n      \"engRiskAssertionsDtos\": null,\r\n      \"isRiskFraud\": true,\r\n      \"apaControlDtos\": [{\r\n          \"controlId\": \"PPE-C-02\",\r\n          \"controlDescription\": \"In case controls exercised through IT system(s): Each capital purchase order(PO) is tagged to the item in the approved capital budget. As such, a capital PO cannot be raised for an item which is not there in the approved capital budget. Revenue POs prepared by the User Department (Preparer) are approved by the User Department (Reviewer) after ensuring that the items being ordered do not form part of the list of capital items and exist as an item of inventory/ consumable within the inventory system.  In other cases: The User Department (Preparer) verifies the item in capital PO raised is included in the itemised capital budget (or list of capital items) of the User Department before submitting such capital POs for the approval by the User Department (Approver). The User Department (Approver) reviews if the items in the capital PO is in the list of capital items before approving the capital PO.in case of revenue POs, the User Department (Preparer) verifies whether the item is part of inventory/ consumable within the inventory system. Further, in case the value of the item/ PO is above a set limit, whether such item could be of a capital nature is also verified by obtaining further information from the user department as to why the item is of a revenue nature. Based on review of the information obtained, the User Department (Preparer) prepares the revenue PO and submits it to the User Department (Reviewer/ Approver) for final approval. The User Department (Reviewer/ Approver) after verifying the information submitted and ensuring that the same is complete and accurate, approves the PO. \",\r\n          \"natureOfControl\": \"automated\",\r\n          \"itsystem\": 2,\r\n          \"controlFrequency\": 2,\r\n          \"controlOwner\": \"87 Owner\",\r\n          \"apaiucDtos\": [\r\n            {\r\n              \"iucId\": \"PPE-IUC-10\",\r\n              \"iucDescription\": \"Approval from User Department(s) for direct purchase of capital items\",\r\n              \"origin\": \"1\"\r\n            },\r\n            {\r\n              \"iucId\": \"PPE-IUC-11\",\r\n              \"iucDescription\": \"Installation certificate/ such other document to confirm on capitalisation of property, plant and equipment/ capital-work-in-progress status\",\r\n              \"origin\": \"1\"\r\n            }\r\n           \r\n          ],\r\n          \"designOfControlConclusion\": \"Not Effective\",\r\n          \"implementationOfControlConclusion\": \"Not Effective\",\r\n           \"riskAssociateWithControl\": \"Higher\",\r\n          \"diimplementationProcedure\": \"Inquiry with Inspection\",\r\n          \"oeid\": \"Master-OE-02\",\r\n          \"oeDescription\": \"For the samples selected validate if the control has been performed as described in the control activity.\",\r\n          \"oeNature\": \"Inquiry with Observation\",\r\n          \"oeTiming\": \"Enter Timing\",\r\n          \"oeExtent\": \"Enter Extent\"\r\n        }],\r\n      \"apaStDetailsDtos\": [\r\n         {\r\n          \"stid\": \"PPE-SP-08\",\r\n          \"stidDescription\": \"Obtain a list of all items capitalised during the period under audit. Select samples and verify the entry for capitalisation, along with the details of costs as per invoice of item purchased and related costs/components (such as installation charges, freight, expenditure during construction period, cost of decommissioning / restoration and other similar obligations, as applicable, etc.) and whether the same meets the definition of 'cost of an item of property, plant and equipment' and 'separate component' as defined under the applicable accounting standard and the accounting policy of the entity. With respect to the expenditure during the construction period, verify the details of the costs capitalised and ascertain if such costs are eligible for capitalisation. In order to verify if all costs has been considered for capitalisation, compare the costs capitalised with the related budgeted costs and in case any budgeted cost has not been incurred, inquire the reasons for the same and validate the appropriateness of the reasons. With respect to the expenditure for decommissioning, verify the details relating to the budgeted costs or any such estimate has been obtained/ worked out, and whether they have been capitalised. \",\r\n          \"apaipeDetailsDtos\": [\r\n            {\r\n              \"ipeid\": \"INTBOR-IPE-02\",\r\n              \"ipedescription\": \"Borrowings that have been fully settled during the period\",\r\n              \"ipesource\": \"System\"\r\n            },\r\n            {\r\n              \"ipeid\": \"INTBOR-IPE-03\",\r\n              \"ipedescription\": \"Listing of the borrowings outstanding as at the balance sheet date\",\r\n              \"ipesource\": \"System\"\r\n            }\r\n          ]\r\n        }]\r\n    },\r\n    {\r\n      \"apaProcessDtos\": [\r\n        {\r\n          \"processId\": \"PPE-UPC-P05\",\r\n          \"processDescription\": \"Updation of Investment Property Register (IPR)\"\r\n        }\r\n      ],\r\n      \"riskId\": \"PPE-R-03\",\r\n      \"rommDescription\": \"Expenditures of a non-capital nature (e.g., repairs and maintenance) is incorrectly considered in the capital purchase order or vice-versa\",\r\n      \"fsLevelAssignedSectionDtos\": null,\r\n      \"engBranchDtos\": null,\r\n      \"engRiskAssertionsDtos\": null,\r\n      \"isRiskFraud\": true,\r\n      \"apaControlDtos\": [\r\n        {\r\n          \"controlId\": \"PPE-C-02\",\r\n          \"controlDescription\": \"In case controls exercised through IT system(s): Each capital purchase order(PO) is tagged to the item in the approved capital budget. As such, a capital PO cannot be raised for an item which is not there in the approved capital budget. Revenue POs prepared by the User Department (Preparer) are approved by the User Department (Reviewer) after ensuring that the items being ordered do not form part of the list of capital items and exist as an item of inventory/ consumable within the inventory system.  In other cases: The User Department (Preparer) verifies the item in capital PO raised is included in the itemised capital budget (or list of capital items) of the User Department before submitting such capital POs for the approval by the User Department (Approver). The User Department (Approver) reviews if the items in the capital PO is in the list of capital items before approving the capital PO.in case of revenue POs, the User Department (Preparer) verifies whether the item is part of inventory/ consumable within the inventory system. Further, in case the value of the item/ PO is above a set limit, whether such item could be of a capital nature is also verified by obtaining further information from the user department as to why the item is of a revenue nature. Based on review of the information obtained, the User Department (Preparer) prepares the revenue PO and submits it to the User Department (Reviewer/ Approver) for final approval. The User Department (Reviewer/ Approver) after verifying the information submitted and ensuring that the same is complete and accurate, approves the PO. \",\r\n          \"natureOfControl\": \"automated\",\r\n          \"itsystem\": \"ERP 1\",\r\n          \"controlFrequency\": \"Fortnightly\",\r\n          \"controlOwner\": \"87 Owner\",\r\n          \"apaiucDtos\": [\r\n            {\r\n              \"iucId\": \"PPE-IUC-10\",\r\n              \"iucDescription\": \"Approval from User Department(s) for direct purchase of capital items\",\r\n              \"origin\": \"1\"\r\n            },\r\n            {\r\n              \"iucId\": \"PPE-IUC-22\",\r\n              \"iucDescription\": \"Property, Plant and Equipment Register (PPE Register)\",\r\n              \"origin\": \"1\"\r\n            },\r\n            {\r\n              \"iucId\": \"PPE-IUC-23\",\r\n              \"iucDescription\": \"User Department information for asset capitalisation\",\r\n              \"origin\": \"1\"\r\n            },\r\n            {\r\n              \"iucId\": \"PPE-IUC-23\",\r\n              \"iucDescription\": \"User Department information for asset capitalisation\",\r\n              \"origin\": \"1\"\r\n            }\r\n          ],\r\n          \"designOfControlConclusion\": \"Not Effective\",\r\n          \"implementationOfControlConclusion\": \"Not Effective\",\r\n           \"riskAssociateWithControl\": \"Higher\",\r\n          \"diimplementationProcedure\": \"Inquiry with Inspection\",\r\n          \"oeid\": \"Master-OE-02\",\r\n          \"oeDescription\": \"For the samples selected validate if the control has been performed as described in the control activity.\",\r\n          \"oeNature\": \"Inquiry with Observation\",\r\n          \"oeTiming\": \"Enter Timing\",\r\n          \"oeExtent\": \"Enter Extent\"\r\n        },\r\n        {\r\n          \"controlId\": \"PPE-C-07\",\r\n          \"controlDescription\": \"Purchase of capital goods may be recorded at the incorrect amount.\",\r\n          \"natureOfControl\": \"automated\",\r\n          \"itsystem\": \"ERP 1\",\r\n          \"controlFrequency\": \"Fortnightly\",\r\n          \"controlOwner\": \"DFGRT\",\r\n          \"apaiucDtos\": [\r\n            {\r\n              \"iucId\": \"PPE-IUC-23\",\r\n              \"iucDescription\": \"User Department information for asset capitalisation\",\r\n              \"origin\": \"1\"\r\n            }],\r\n          \"designOfControlConclusion\": \"Not Effective\",\r\n          \"implementationOfControlConclusion\": \"Not Effective\",\r\n          \"oeid\": \"Master-OE-03\",\r\n          \"oeDescription\": \"For the samples selected validate if the control has been performed as described in the control activity.\",\r\n          \"oeNature\": \"Inquiry with Observation\",\r\n          \"oeTiming\": \"Enter Timing\",\r\n          \"oeExtent\": \"Enter Extent\"\r\n        }\r\n      ],\r\n      \"apaStDetailsDtos\": [\r\n        {\r\n          \"stid\": \"PPE-SP-08\",\r\n          \"stidDescription\": \"Obtain a list of all items capitalised during the period under audit. Select samples and verify the entry for capitalisation, along with the details of costs as per invoice of item purchased and related costs/components (such as installation charges, freight, expenditure during construction period, cost of decommissioning / restoration and other similar obligations, as applicable, etc.) and whether the same meets the definition of 'cost of an item of property, plant and equipment' and 'separate component' as defined under the applicable accounting standard and the accounting policy of the entity. With respect to the expenditure during the construction period, verify the details of the costs capitalised and ascertain if such costs are eligible for capitalisation. In order to verify if all costs has been considered for capitalisation, compare the costs capitalised with the related budgeted costs and in case any budgeted cost has not been incurred, inquire the reasons for the same and validate the appropriateness of the reasons. With respect to the expenditure for decommissioning, verify the details relating to the budgeted costs or any such estimate has been obtained/ worked out, and whether they have been capitalised. \",\r\n          \"apaipeDetailsDtos\": [\r\n            {\r\n              \"ipeid\": \"INTBOR-IPE-02\",\r\n              \"ipedescription\": \"Borrowings that have been fully settled during the period\",\r\n              \"ipesource\": \"System\"\r\n            },\r\n            {\r\n              \"ipeid\": \"INTBOR-IPE-03\",\r\n              \"ipedescription\": \"Listing of the borrowings outstanding as at the balance sheet date\",\r\n              \"ipesource\": \"System\"\r\n            }\r\n          ]\r\n        },\r\n        {\r\n          \"stid\": \"PPE-SP-05\",\r\n          \"stidDescription\": \"Obtain the Property, Plant and Equipment Register and agree the same to the general ledger (GL) balance. In case of any differences noted, obtain the reconciliation of the Property, Plant and Equipment Register to the general ledger. Test the reconciling items and after ascertaining the reasons for such differences along with necessary supporting documents, verify if the rectification entry is posted for the differences, if required. Also assess the impact on auditor's report when reporting on maintenance of property books of account, in case of any differences or un-reconciled items.\",\r\n          \"apaipeDetailsDtos\": []\r\n        },\r\n        {\r\n          \"stid\": \"PPE-SP-06\",\r\n          \"stidDescription\": \"Obtain the Property, Plant and Equipment Register and agree the same to the general ledger (GL) balance. In case of any differences noted, obtain the reconciliation of the Property, Plant and Equipment Register to the general ledger. Test the reconciling items and after ascertaining the reasons for such differences along with necessary supporting documents, verify if the rectification entry is posted for the differences, if required. Also assess the impact on auditor's report when reporting on maintenance of property books of account, in case of any differences or un-reconciled items.\",\r\n          \"apaipeDetailsDtos\": [\r\n            {\r\n              \"ipeid\": \"PPE-IPE-04\",\r\n              \"ipedescription\": \"List of all capital items purchased in the current period under audit\",\r\n              \"ipesource\": \"System\"\r\n            }\r\n          ]\r\n        }\r\n      ]\r\n    }\r\n  ]\r\n}");


                        worksheet.Cells[1, 2].Value = $"Engagement code: {EngCode}";
                        worksheet.Cells[2, 2].Value = "Audit for the year ended " + GetFormattedAuditYear(engagementDetails?.PeriodEnd);
                        excelDataStyle = new ExcelDataStyle { FontBold = true, CellsFontColor = "#0070C0", FontName = "Verdana", FontSize = 9 };
                        ApplyStylesToCellsRange(worksheet.Cells[1, 2, 2, 2], excelDataStyle);

                        worksheet.Cells[4, 2].Value = $"{ItemName}";
                        worksheet.Cells[5, 2].Value = $"Reference Audit Programme";
                        excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = "Verdana", FontSize = 9 };
                        ApplyStylesToCellsRange(worksheet.Cells[4, 2, 5, 2], excelDataStyle);
                        int RiskHeadingRowNo = worksheet.Dimension.End.Row + 1;
                        worksheet.Cells[RiskHeadingRowNo, 2].Value = "Process ID";
                        worksheet.Cells[RiskHeadingRowNo, 3].Value = "Process description";
                        worksheet.Cells[RiskHeadingRowNo, 4].Value = "Risk ID";
                        worksheet.Cells[RiskHeadingRowNo, 5].Value = "Description of risk of material misstatement";
                        worksheet.Cells[RiskHeadingRowNo, 6].Value = "FS Level assigned to (GL Description/FS Notes/FS Lines)";
                        worksheet.Cells[RiskHeadingRowNo, 7].Value = "Branch/ Division/Unit";
                        worksheet.Cells[RiskHeadingRowNo, 8].Value = "Assertions";
                        worksheet.Cells[RiskHeadingRowNo, 9].Value = "Due to Fraud";
                        // worksheet.Cells[RiskHeadingRowNo, 10].Value = "Classification of risk";
                        worksheet.Cells[RiskHeadingRowNo, 10].Value = "Control ID";
                        worksheet.Cells[RiskHeadingRowNo, 11].Value = "Description of control activity";
                        worksheet.Cells[RiskHeadingRowNo, 12].Value = "Nature of control (Manual/Review/Automated/Semi-Automated)";
                        worksheet.Cells[RiskHeadingRowNo, 13].Value = "Relevant IT System (Automated Controls)";
                        worksheet.Cells[RiskHeadingRowNo, 14].Value = "Control frequency";
                        worksheet.Cells[RiskHeadingRowNo, 15].Value = "Control performed by (Name and designation all-preparer,reviewer/approver)";
                        worksheet.Cells[RiskHeadingRowNo, 16].Value = "IUD ID";
                        worksheet.Cells[RiskHeadingRowNo, 17].Value = "Information Used In Control (IUC)";
                        worksheet.Cells[RiskHeadingRowNo, 18].Value = "Whether IUC is system generated or manual";
                        worksheet.Cells[RiskHeadingRowNo, 19].Value = "Dependent Control ID";
                        worksheet.Cells[RiskHeadingRowNo, 20].Value = "Procedure for testing Design & Implementation";
                        worksheet.Cells[RiskHeadingRowNo, 21].Value = "Conclusion on Testing Design";
                        worksheet.Cells[RiskHeadingRowNo, 22].Value = "Conclusion on Testing Implementation";
                        worksheet.Cells[RiskHeadingRowNo, 23].Value = "Risk Associated With Control";
                        worksheet.Cells[RiskHeadingRowNo, 24].Value = "Operating Procedure ID";
                        worksheet.Cells[RiskHeadingRowNo, 25].Value = "Operating effectiveness testing procedure";
                        worksheet.Cells[RiskHeadingRowNo, 26].Value = "Nature of Operating effectiveness testing procedure";
                        worksheet.Cells[RiskHeadingRowNo, 27].Value = "Timing of Operating effectiveness testing procedure";
                        worksheet.Cells[RiskHeadingRowNo, 28].Value = "Extent of Operating effectiveness testing procedure";
                        worksheet.Cells[RiskHeadingRowNo, 29].Value = "Substantive Procedure ID";
                        worksheet.Cells[RiskHeadingRowNo, 30].Value = "Substantive testing procedure";
                        worksheet.Cells[RiskHeadingRowNo, 31].Value = "IPE ID";
                        worksheet.Cells[RiskHeadingRowNo, 32].Value = "IPE";
                        worksheet.Cells[RiskHeadingRowNo, 33].Value = "Whether IPE is system generated or manual";

                        excelDataStyle = new ExcelDataStyle
                        {
                            FontBold = true,
                            FontName = "Verdana",
                            FontSize = 9,
                            ExcelFillStylePattern = ExcelFillStyle.Solid,
                            CellsBgColor = "#002C6E",
                            CellsFontColor = "#FFFFFF",
                            WrapText = true,
                            HorizontalAlignment = ExcelHorizontalAlignment.Center,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000"
                        };
                        ApplyStylesToCellsRange(worksheet.Cells[RiskHeadingRowNo, 2, RiskHeadingRowNo, 33], excelDataStyle);
                        excelDataStyle = new ExcelDataStyle
                        {
                            FontBold = true,
                            FontName = "Verdana",
                            FontSize = 9,
                            ExcelFillStylePattern = ExcelFillStyle.Solid,
                            CellsBgColor = "#548235",
                            CellsFontColor = "#FFFFFF",
                            WrapText = true,
                            HorizontalAlignment = ExcelHorizontalAlignment.Center,
                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000"
                        };
                        worksheet.Cells[RiskHeadingRowNo, 34].Value = "Conclusion on Substantive Testing";
                        ApplyStylesToCellsRange(worksheet.Cells[RiskHeadingRowNo, 34], excelDataStyle);

                        foreach (var risk in aPAExcelDto.APARiskDtos)
                        {

                            var ControlMergeCount = 0;
                            var STMergeCount = 0;
                            var ProcessMergeCount = 0;
                            var RiskMergeCount = 0;

                            string Assertions = string.Empty, FSLevelAssignedTo = string.Empty, Branch = string.Empty;
                            if (risk.EngRiskAssertionsDtos != null && risk.EngRiskAssertionsDtos.Count() > 0)
                            {
                                Assertions = string.Join(",", risk.EngRiskAssertionsDtos.Where(k => k.AssertionName != null).Select(k => k.AssertionName + "-" + k.ClassificationName).ToArray());
                            }
                            if (risk.EngBranchDtos != null && risk.EngBranchDtos.Count() > 0)
                            {
                                Branch = string.Join(",", risk.EngBranchDtos.Where(k => k.BranchLocation != null).Select(k => k.BranchLocation).ToArray());
                            }
                            if (risk.FsLevelAssignedSectionDtos != null && risk.FsLevelAssignedSectionDtos.Count() > 0)
                            {
                                FSLevelAssignedTo = string.Join(",", risk.FsLevelAssignedSectionDtos.Where(k => k.ItemName != null).Select(k => k.ItemName).ToArray());
                            }
                            int riskRowNo = worksheet.Dimension.End.Row + 1;
                            int ControlRowNo = riskRowNo;
                            int STRowNo = riskRowNo;
                            int ProcrssRowNo = riskRowNo;
                            worksheet.Cells[riskRowNo, 4].Value = risk.RiskId;
                            worksheet.Cells[riskRowNo, 5].Value = risk.RommDescription;
                            worksheet.Cells[riskRowNo, 6].Value = FSLevelAssignedTo;
                            worksheet.Cells[riskRowNo, 7].Value = Branch;
                            worksheet.Cells[riskRowNo, 8].Value = Assertions;
                            worksheet.Cells[riskRowNo, 9].Value = risk.IsRiskFraud == true ? "Yes" : risk.IsRiskFraud == false ? "No" : "";
                            excelDataStyle = new ExcelDataStyle
                            {
                                FontSize = 9,
                                FontName = "Verdana",
                                WrapText = true,
                                BorderStyle = ExcelBorderStyle.Thin,
                                BorderColor = "#000000"
                            };
                            if (risk.APAControlDtos == null || risk.APAControlDtos.Count == 0)
                            {
                                ApplyStylesToCellsRange(worksheet.Cells[riskRowNo, 2, riskRowNo, 34], excelDataStyle);
                            }
                            else
                            {

                                foreach (var control in risk.APAControlDtos)
                                {

                                    ApplyStylesToCellsRange(worksheet.Cells[riskRowNo, 2, riskRowNo, 34], excelDataStyle);
                                    int iucRowNo = 0;
                                    if (control.APAIUCDtos == null || control.APAIUCDtos.Count == 0)
                                    {
                                        ApplyStylesToCellsRange(worksheet.Cells[ControlRowNo, 2, ControlRowNo, 34], excelDataStyle);
                                    }
                                    else
                                    {
                                        foreach (var iuc in control.APAIUCDtos)
                                        {
                                            worksheet.Cells[iucRowNo + ControlRowNo, 16].Value = iuc.IUCId;
                                            worksheet.Cells[iucRowNo + ControlRowNo, 17].Value = iuc.IUCDescription;
                                            worksheet.Cells[iucRowNo + ControlRowNo, 18].Value = iuc.Origin;
                                            ApplyStylesToCellsRange(worksheet.Cells[iucRowNo + ControlRowNo, 2, iucRowNo + ControlRowNo, 34], excelDataStyle);
                                            iucRowNo += 1;

                                        }
                                    }
                                    // This condition for merging control details if the iuc count is above one
                                    if (control.APAIUCDtos.Count > 1)
                                    {
                                        ControlMergeCount = ControlMergeCount + control.APAIUCDtos.Count;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 10, ControlRowNo + (control.APAIUCDtos.Count - 1), 10);
                                        worksheet.Cells[ControlRowNo, 10].Value = control.ControlId;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 11, ControlRowNo + (control.APAIUCDtos.Count - 1), 11);
                                        worksheet.Cells[ControlRowNo, 11].Value = control.ControlDescription;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 12, ControlRowNo + (control.APAIUCDtos.Count - 1), 12);
                                        worksheet.Cells[ControlRowNo, 12].Value = control.NatureOfControl;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 13, ControlRowNo + (control.APAIUCDtos.Count - 1), 13);
                                        worksheet.Cells[ControlRowNo, 13].Value = control.Itsystem;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 14, ControlRowNo + (control.APAIUCDtos.Count - 1), 14);
                                        worksheet.Cells[ControlRowNo, 14].Value = control.ControlFrequency;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 15, ControlRowNo + (control.APAIUCDtos.Count - 1), 15);
                                        worksheet.Cells[ControlRowNo, 15].Value = control.ControlOwner;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 20, ControlRowNo + (control.APAIUCDtos.Count - 1), 20);
                                        worksheet.Cells[ControlRowNo, 20].Value = control.DiimplementationProcedure;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 21, ControlRowNo + (control.APAIUCDtos.Count - 1), 21);
                                        worksheet.Cells[ControlRowNo, 21].Value = control.DesignOfControlConclusion;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 22, ControlRowNo + (control.APAIUCDtos.Count - 1), 22);
                                        worksheet.Cells[ControlRowNo, 22].Value = control.ImplementationOfControlConclusion;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 23, ControlRowNo + (control.APAIUCDtos.Count - 1), 23);
                                        worksheet.Cells[ControlRowNo, 23].Value = control.RiskAssociateWithControl;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 24, ControlRowNo + (control.APAIUCDtos.Count - 1), 24);
                                        worksheet.Cells[ControlRowNo, 24].Value = control.OEID;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 25, ControlRowNo + (control.APAIUCDtos.Count - 1), 25);
                                        worksheet.Cells[ControlRowNo, 25].Value = control.OEDescription;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 26, ControlRowNo + (control.APAIUCDtos.Count - 1), 26);
                                        worksheet.Cells[ControlRowNo, 26].Value = control.OENature;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 27, ControlRowNo + (control.APAIUCDtos.Count - 1), 27);
                                        worksheet.Cells[ControlRowNo, 27].Value = control.OETiming;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 28, ControlRowNo + (control.APAIUCDtos.Count - 1), 28);
                                        worksheet.Cells[ControlRowNo, 28].Value = control.OEExtent;
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 19, ControlRowNo + (control.APAIUCDtos.Count - 1), 19);
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 20, ControlRowNo + (control.APAIUCDtos.Count - 1), 20);
                                        MergeRowsAndColumns(worksheet, ControlRowNo, 23, ControlRowNo + (control.APAIUCDtos.Count - 1), 23);
                                        ApplyStylesToCellsRange(worksheet.Cells[ControlRowNo, 2, ControlRowNo, 34], excelDataStyle);
                                        ControlRowNo = ControlRowNo + control.APAIUCDtos.Count;
                                    }
                                    else
                                    {
                                        ControlMergeCount = ControlMergeCount + 1;
                                        worksheet.Cells[ControlRowNo, 10].Value = control.ControlId;
                                        worksheet.Cells[ControlRowNo, 11].Value = control.ControlDescription;
                                        worksheet.Cells[ControlRowNo, 12].Value = control.NatureOfControl;
                                        worksheet.Cells[ControlRowNo, 13].Value = control.Itsystem;
                                        worksheet.Cells[ControlRowNo, 14].Value = control.ControlFrequency;
                                        worksheet.Cells[ControlRowNo, 15].Value = control.ControlOwner;
                                        worksheet.Cells[ControlRowNo, 20].Value = control.DiimplementationProcedure;
                                        worksheet.Cells[ControlRowNo, 21].Value = control.DesignOfControlConclusion;
                                        worksheet.Cells[ControlRowNo, 22].Value = control.ImplementationOfControlConclusion;
                                        worksheet.Cells[ControlRowNo, 23].Value = control.RiskAssociateWithControl;
                                        worksheet.Cells[ControlRowNo, 24].Value = control.OEID;
                                        worksheet.Cells[ControlRowNo, 25].Value = control.OEDescription;
                                        worksheet.Cells[ControlRowNo, 26].Value = control.OENature;
                                        worksheet.Cells[ControlRowNo, 27].Value = control.OETiming;
                                        worksheet.Cells[ControlRowNo, 28].Value = control.OEExtent;
                                        ApplyStylesToCellsRange(worksheet.Cells[ControlRowNo, 2, ControlRowNo, 34], excelDataStyle);
                                        ControlRowNo = ControlRowNo + 1;
                                    }
                                }
                            }

                            if (risk.APAStDetailsDtos == null || risk.APAStDetailsDtos.Count == 0)
                            {

                                ApplyStylesToCellsRange(worksheet.Cells[riskRowNo, 2, riskRowNo, 34], excelDataStyle);
                            }
                            else
                            {
                                foreach (var ST in risk.APAStDetailsDtos)
                                {
                                    int ipeRowNo = 0;
                                    if (ST.APAIPEDetailsDtos == null || ST.APAIPEDetailsDtos.Count == 0)
                                    {
                                        ApplyStylesToCellsRange(worksheet.Cells[STRowNo, 2, STRowNo, 34], excelDataStyle);
                                    }
                                    else
                                    {
                                        foreach (var ipe in ST.APAIPEDetailsDtos)
                                        {
                                            worksheet.Cells[ipeRowNo + STRowNo, 31].Value = ipe.Ipeid;
                                            worksheet.Cells[ipeRowNo + STRowNo, 32].Value = ipe.Ipedescription;
                                            worksheet.Cells[ipeRowNo + STRowNo, 33].Value = ipe.Ipesource;
                                            ApplyStylesToCellsRange(worksheet.Cells[ipeRowNo + STRowNo, 2, ipeRowNo + STRowNo, 34], excelDataStyle);
                                            ipeRowNo += 1;
                                        }

                                    }
                                    // This condition for merging St details if the ipe count is above one 
                                    if (ST.APAIPEDetailsDtos.Count > 1)
                                    {
                                        STMergeCount = STMergeCount + ST.APAIPEDetailsDtos.Count;

                                        MergeRowsAndColumns(worksheet, STRowNo, 29, STRowNo + (ST.APAIPEDetailsDtos.Count - 1), 29);
                                        worksheet.Cells[STRowNo, 29].Value = ST.STID;

                                        MergeRowsAndColumns(worksheet, STRowNo, 30, STRowNo + (ST.APAIPEDetailsDtos.Count - 1), 30);
                                        worksheet.Cells[STRowNo, 30].Value = ST.STIDDescription;

                                        MergeRowsAndColumns(worksheet, STRowNo, 34, STRowNo + (ST.APAIPEDetailsDtos.Count - 1), 34);
                                        worksheet.Cells[STRowNo, 34].Value = ST.Conclusion;

                                        STRowNo = STRowNo + ST.APAIPEDetailsDtos.Count;
                                    }
                                    else
                                    {
                                        STMergeCount = STMergeCount + 1;
                                        ApplyStylesToCellsRange(worksheet.Cells[STRowNo, 29], excelDataStyle);
                                        worksheet.Cells[STRowNo, 29].Value = ST.STID;
                                        worksheet.Cells[STRowNo, 30].Value = ST.STIDDescription;
                                        worksheet.Cells[STRowNo, 34].Value = ST.Conclusion;
                                        STRowNo += 1;
                                    }

                                }
                            }
                            if (risk.APAProcessDtos != null && risk.APAProcessDtos.Count > 1)
                            {
                                ProcessMergeCount = ProcessMergeCount + risk.APAProcessDtos.Count;

                            }
                            else
                            {
                                ProcessMergeCount = ProcessMergeCount + 1;
                            }
                            if (risk.APAProcessDtos == null || risk.APAProcessDtos.Count == 0)
                            {
                                ApplyStylesToCellsRange(worksheet.Cells[ProcrssRowNo, 2, ProcrssRowNo, 34], excelDataStyle);

                            }
                            else
                            {

                                foreach (var process in risk.APAProcessDtos)
                                {
                                    worksheet.Cells[ProcrssRowNo, 2].Value = process.ProcessId;
                                    worksheet.Cells[ProcrssRowNo, 3].Value = process.ProcessDescription;

                                    ApplyStylesToCellsRange(worksheet.Cells[ProcrssRowNo, 2, ProcrssRowNo, 34], excelDataStyle);
                                    ProcrssRowNo = ProcrssRowNo + 1;
                                }
                            }



                            // Getting maximum count from St,Control, and Process this is for merging risk details with highest count
                            var l = new List<int>() { ProcessMergeCount, ControlMergeCount, STMergeCount };
                            RiskMergeCount = l.Max();
                            if (RiskMergeCount > 1)
                            {

                                // Only if the count is above one means, we need to merge, otherwise no need to merge the cells
                                if (ProcessMergeCount == 0)
                                {
                                    MergeRowsAndColumns(worksheet, riskRowNo, 2, riskRowNo + (RiskMergeCount - 1), 2);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 3, riskRowNo + (RiskMergeCount - 1), 3);
                                }
                                if (risk.APAStDetailsDtos.Count == 0)
                                {
                                    MergeRowsAndColumns(worksheet, riskRowNo, 29, riskRowNo + (RiskMergeCount - 1), 29);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 30, riskRowNo + (RiskMergeCount - 1), 30);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 31, riskRowNo + (RiskMergeCount - 1), 31);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 32, riskRowNo + (RiskMergeCount - 1), 32);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 33, riskRowNo + (RiskMergeCount - 1), 33);
                                }
                                if (risk.APAControlDtos.Count == 0)
                                {
                                    MergeRowsAndColumns(worksheet, riskRowNo, 10, riskRowNo + (RiskMergeCount - 1), 10);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 11, riskRowNo + (RiskMergeCount - 1), 11);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 12, riskRowNo + (RiskMergeCount - 1), 12);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 13, riskRowNo + (RiskMergeCount - 1), 13);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 14, riskRowNo + (RiskMergeCount - 1), 14);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 15, riskRowNo + (RiskMergeCount - 1), 15);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 21, riskRowNo + (RiskMergeCount - 1), 21);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 22, riskRowNo + (RiskMergeCount - 1), 22);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 23, riskRowNo + (RiskMergeCount - 1), 23);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 24, riskRowNo + (RiskMergeCount - 1), 24);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 25, riskRowNo + (RiskMergeCount - 1), 25);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 26, riskRowNo + (RiskMergeCount - 1), 26);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 27, riskRowNo + (RiskMergeCount - 1), 27);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 28, riskRowNo + (RiskMergeCount - 1), 28);
                                }

                                MergeRowsAndColumns(worksheet, riskRowNo, 4, riskRowNo + (RiskMergeCount - 1), 4);
                                MergeRowsAndColumns(worksheet, riskRowNo, 5, riskRowNo + (RiskMergeCount - 1), 5);
                                MergeRowsAndColumns(worksheet, riskRowNo, 6, riskRowNo + (RiskMergeCount - 1), 6);
                                MergeRowsAndColumns(worksheet, riskRowNo, 7, riskRowNo + (RiskMergeCount - 1), 7);
                                MergeRowsAndColumns(worksheet, riskRowNo, 8, riskRowNo + (RiskMergeCount - 1), 8);
                                MergeRowsAndColumns(worksheet, riskRowNo, 9, riskRowNo + (RiskMergeCount - 1), 9);

                            }
                            // After merging the cells, removing border for adjusting the count, for ex, Overall count is 7, St is 3, control is 5 means, St having 5 empty cells, so then we need to remove the last index of st cells to maximum count.
                            if (risk.APAProcessDtos != null && risk.APAProcessDtos.Count >= 1 && risk.APAProcessDtos.Count < RiskMergeCount)
                            {
                                RemoveBorder(riskRowNo + (ProcessMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 2);
                                RemoveBorder(riskRowNo + (ProcessMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 3);
                            }
                            if (STMergeCount >= 1 && STMergeCount < RiskMergeCount)
                            {
                                RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 29);
                                RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 30);
                                RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 31);
                                RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 32);
                                RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 33);
                            }
                            if (ControlMergeCount >= 1 && ControlMergeCount < RiskMergeCount)
                            {
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 10);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 11);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 12);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 13);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 14);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 15);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 16);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 17);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 18);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 19);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 20);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 21);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 22);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 23);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 24);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 25);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 26);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 27);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 28);
                                RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 29);
                            }

                        }
                        // Remove St Id Border its mentioned because st is not related to control, so that look wise differ from control
                        RemoveBorder(7, worksheet.Dimension.End.Row, worksheet, 29);
                        RemoveBorder(7, worksheet.Dimension.End.Row, worksheet, 34);
                        worksheet.Cells.AutoFitColumns();
                        worksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                        SetColumnWidth(worksheet, columnWidths);
                        excelContent = package.GetAsByteArray();
                        var FolderPathName = FindFolderPathName(engagementDetails, ItemId, Constants.STA);
                        string FilePath = UploadExcelToSPSiteAndSavePath(engagementDetails.AuditFirmClientDetailsId, EngCode, ItemId, null, Constants.STA, FolderPathName, excelContent);

                    }

                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return excelContent;
        }

        private DocumentDetailsDto FindFolderPathName(EngagementDetail? engagementDetails, string itemId, string RiskProcess)
        {
            var response = new DocumentDetailsDto();
            try
            {
                var Afsections = _adatDBContext.EngagementAfSectionConfigs.FirstOrDefault(c => c.EngagementDetailsId == engagementDetails.Id && c.SectionCode == itemId);
                var AfSectionDetailsConfig = _adatDBContext.EngagementAfSectionDetailsConfigs.FirstOrDefault(x => x.EngagementDetailsId == engagementDetails.Id && x.SectionCode == itemId && x.DocumentType.ToLower() == Constants.Risk.ToLower() && x.RiskStep.ToLower() == RiskProcess.ToLower());
                if (AfSectionDetailsConfig != null)
                {
                    response.DocmentName = AfSectionDetailsConfig.DocumentName;
                    response.SectionName = Afsections.SectionName;
                    response.SubsectionName = AfSectionDetailsConfig.SubSectionName;
                    response.DocumentNumber = AfSectionDetailsConfig.DocumentCode;
                    response.SectionNumber = AfSectionDetailsConfig.SectionCode;
                    response.SubsectionNumber = AfSectionDetailsConfig.SubSectionCode;

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        private void UpdateSPFlgInAFSectionDetailsConfig(string Engcode, string itemId, string RiskProcess)
        {
            try
            {
                var AfSectionDetailsConfig = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(x => x.EngagementCode == Engcode && x.SectionCode == itemId && x.DocumentType.ToLower() == Constants.Risk.ToLower() && x.RiskStep.ToLower() == RiskProcess.ToLower()).OrderByDescending(c => c.DocumentCode).FirstOrDefault();
                var NewAfSectionDetailsConfig = new EngagementAfSectionDetailsConfig();
                NewAfSectionDetailsConfig = AfSectionDetailsConfig;
                if (AfSectionDetailsConfig != null)
                {
                    if (RiskProcess.ToLower() == Constants.D_I.ToLower() || RiskProcess.ToLower() == Constants.OET.ToLower())
                    {
                        AfSectionDetailsConfig.PresenceInSpflg = true;
                        _adatDBContext.EngagementAfSectionDetailsConfigs.Update(AfSectionDetailsConfig);
                        _adatDBContext.SaveChanges();
                        NewAfSectionDetailsConfig.Id = 0;
                        NewAfSectionDetailsConfig.DocumentCode = (int.Parse(NewAfSectionDetailsConfig.DocumentCode) + 1).ToString();
                        _adatDBContext.EngagementAfSectionDetailsConfigs.Add(NewAfSectionDetailsConfig);
                        _adatDBContext.SaveChanges();
                    }
                    else
                    {
                        AfSectionDetailsConfig.PresenceInSpflg = true;
                        _adatDBContext.EngagementAfSectionDetailsConfigs.Update(AfSectionDetailsConfig);
                        _adatDBContext.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public byte[] GetAPMExcel(string EngCode, string ItemCategory)
        {
            byte[] excelContent = new byte[] { };
            try
            {
                EngagementDetail engagementDetails = GetEngagementDetailsByEngCode(EngCode);
                List<APAExcelDto> aPAExcelDto = _riskRepository.GetAPMExcelDetails(engagementDetails.Id, ItemCategory, EngCode);
                if (aPAExcelDto != null && aPAExcelDto.Count > 0)
                {

                    ExcelPackage.LicenseContext = LicenseContext.Commercial;
                    ExcelDataStyle excelDataStyle = new ExcelDataStyle();
                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Audit Planning Memorandum");
                        worksheet.Protection.IsProtected = true;
                        worksheet.Protection.SetPassword(_appSettings.ExcelPassword);
                        RemoveExcelBorder(worksheet);
                        Dictionary<int, double> columnWidths = new Dictionary<int, double>()
                    {
                        {1,4 },
                        {2,15.9 },
                        {3,19.3 },
                        {4,17.4 },
                        {5,20.5 },
                        {6,23.5 },
                        {7,17.5 },
                        {8,18.9 },
                        {9,13.1 },
                        {10,18.5 },
                        {11,14.8 },
                        {12,23.8 },
                        {13, 23.4},
                        {14,18.6 },
                        {15, 18.9},
                        {16, 25.7},
                        {17, 14.1},
                        {18, 15.1},
                        {19, 13.1},
                        {20, 16.9},
                        {21,20.5 },
                        {22, 25.5},
                        {23, 23.5},
                        {24, 17.3},
                        {25, 21.7},
                        {26, 22.7},
                        {27, 20.7},
                        {28, 20.7},
                        {29, 20.7},
                        {30, 18.9},
                        {31,20.1 },
                        {32, 14.1},
                        {33, 17.1},
                        {34,13.1 }
                    };
                        worksheet.Cells[1, 2].Value = $"Engagement code: {EngCode}";
                        worksheet.Cells[2, 2].Value = "Audit for the year ended " + GetFormattedAuditYear(engagementDetails?.PeriodEnd);
                        excelDataStyle = new ExcelDataStyle { FontBold = true, CellsFontColor = "#0070C0", FontName = "Verdana", FontSize = 9 };
                        ApplyStylesToCellsRange(worksheet.Cells[1, 2, 2, 2], excelDataStyle);

                        //worksheet.Cells[4, 2].Value = $"{ItemName}";
                        //worksheet.Cells[5, 2].Value = $"Audit Plan By Account";
                        excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = "Verdana", FontSize = 9 };
                        ApplyStylesToCellsRange(worksheet.Cells[4, 2, 5, 2], excelDataStyle);


                        foreach (var Item in aPAExcelDto)
                        {
                            int RiskHeadingRowNo = worksheet.Dimension.End.Row + 1;
                            worksheet.Cells[RiskHeadingRowNo, 2].Value = "Process ID";
                            worksheet.Cells[RiskHeadingRowNo, 3].Value = "Process description";
                            worksheet.Cells[RiskHeadingRowNo, 4].Value = "Risk ID";
                            worksheet.Cells[RiskHeadingRowNo, 5].Value = "Description of risk of material misstatement";
                            worksheet.Cells[RiskHeadingRowNo, 6].Value = "FS Level assigned to (GL Description/FS Notes/FS Lines)";
                            worksheet.Cells[RiskHeadingRowNo, 7].Value = "Branch/ Division/Unit";
                            worksheet.Cells[RiskHeadingRowNo, 8].Value = "Assertions";
                            worksheet.Cells[RiskHeadingRowNo, 9].Value = "Due to Fraud";
                            // worksheet.Cells[RiskHeadingRowNo, 10].Value = "Classification of risk";
                            worksheet.Cells[RiskHeadingRowNo, 10].Value = "Control ID";
                            worksheet.Cells[RiskHeadingRowNo, 11].Value = "Description of control activity";
                            worksheet.Cells[RiskHeadingRowNo, 12].Value = "Nature of control (Manual/Review/Automated/Semi-Automated)";
                            worksheet.Cells[RiskHeadingRowNo, 13].Value = "Relevant IT System (Automated Controls)";
                            worksheet.Cells[RiskHeadingRowNo, 14].Value = "Control frequency";
                            worksheet.Cells[RiskHeadingRowNo, 15].Value = "Control performed by (Name and designation all-preparer,reviewer/approver)";
                            worksheet.Cells[RiskHeadingRowNo, 16].Value = "IUD ID";
                            worksheet.Cells[RiskHeadingRowNo, 17].Value = "Information Used In Control (IUC)";
                            worksheet.Cells[RiskHeadingRowNo, 18].Value = "Whether IUC is system generated or manual";
                            worksheet.Cells[RiskHeadingRowNo, 19].Value = "Dependent Control ID";
                            worksheet.Cells[RiskHeadingRowNo, 20].Value = "Procedure for testing Design & Implementation";
                            worksheet.Cells[RiskHeadingRowNo, 21].Value = "Conclusion on Testing Design";
                            worksheet.Cells[RiskHeadingRowNo, 22].Value = "Conclusion on Testing Implementation";
                            worksheet.Cells[RiskHeadingRowNo, 23].Value = "Risk Associated With Control";
                            worksheet.Cells[RiskHeadingRowNo, 24].Value = "Operating Procedure ID";
                            worksheet.Cells[RiskHeadingRowNo, 25].Value = "Operating effectiveness testing procedure";
                            worksheet.Cells[RiskHeadingRowNo, 26].Value = "Nature of Operating effectiveness testing procedure";
                            worksheet.Cells[RiskHeadingRowNo, 27].Value = "Timing of Operating effectiveness testing procedure";
                            worksheet.Cells[RiskHeadingRowNo, 28].Value = "Extent of Operating effectiveness testing procedure";
                            worksheet.Cells[RiskHeadingRowNo, 29].Value = "Substantive Procedure ID";
                            worksheet.Cells[RiskHeadingRowNo, 30].Value = "Substantive testing procedure";
                            worksheet.Cells[RiskHeadingRowNo, 31].Value = "IPE ID";
                            worksheet.Cells[RiskHeadingRowNo, 32].Value = "IPE";
                            worksheet.Cells[RiskHeadingRowNo, 33].Value = "Whether IPE is system generated or manual";
                            excelDataStyle = new ExcelDataStyle
                            {
                                FontBold = true,
                                FontName = "Verdana",
                                FontSize = 9,
                                ExcelFillStylePattern = ExcelFillStyle.Solid,
                                CellsBgColor = "#002C6E",
                                CellsFontColor = "#FFFFFF",
                                WrapText = true,
                                HorizontalAlignment = ExcelHorizontalAlignment.Center,
                                BorderStyle = ExcelBorderStyle.Thin,
                                BorderColor = "#000000"
                            };
                            ApplyStylesToCellsRange(worksheet.Cells[RiskHeadingRowNo, 2, RiskHeadingRowNo, 33], excelDataStyle);

                            foreach (var risk in Item.APARiskDtos)
                            {

                                var ControlMergeCount = 0;
                                var STMergeCount = 0;
                                var ProcessMergeCount = 0;
                                var RiskMergeCount = 0;

                                string Assertions = string.Empty, FSLevelAssignedTo = string.Empty, Branch = string.Empty;
                                if (risk.EngRiskAssertionsDtos != null && risk.EngRiskAssertionsDtos.Count() > 0)
                                {
                                    Assertions = string.Join(",", risk.EngRiskAssertionsDtos.Where(k => k.AssertionName != null).Select(k => k.AssertionName + "-" + k.ClassificationName).ToArray());
                                }
                                if (risk.EngBranchDtos != null && risk.EngBranchDtos.Count() > 0)
                                {
                                    Branch = string.Join(",", risk.EngBranchDtos.Where(k => k.BranchLocation != null).Select(k => k.BranchLocation).ToArray());
                                }
                                if (risk.FsLevelAssignedSectionDtos != null && risk.FsLevelAssignedSectionDtos.Count() > 0)
                                {
                                    FSLevelAssignedTo = string.Join(",", risk.FsLevelAssignedSectionDtos.Where(k => k.ItemName != null).Select(k => k.ItemName).ToArray());
                                }
                                int riskRowNo = worksheet.Dimension.End.Row + 1;
                                int ControlRowNo = riskRowNo;
                                int STRowNo = riskRowNo;
                                int ProcrssRowNo = riskRowNo;
                                worksheet.Cells[riskRowNo, 4].Value = risk.RiskId;
                                worksheet.Cells[riskRowNo, 5].Value = risk.RommDescription;
                                worksheet.Cells[riskRowNo, 6].Value = FSLevelAssignedTo;
                                worksheet.Cells[riskRowNo, 7].Value = Branch;
                                worksheet.Cells[riskRowNo, 8].Value = Assertions;
                                worksheet.Cells[riskRowNo, 9].Value = risk.IsRiskFraud == true ? "Yes" : risk.IsRiskFraud == false ? "No" : "";
                                excelDataStyle = new ExcelDataStyle
                                {
                                    FontSize = 9,
                                    FontName = "Verdana",
                                    WrapText = true,
                                    BorderStyle = ExcelBorderStyle.Thin,
                                    BorderColor = "#000000"
                                };
                                if (risk.APAControlDtos == null || risk.APAControlDtos.Count == 0)
                                {
                                    ApplyStylesToCellsRange(worksheet.Cells[riskRowNo, 2, riskRowNo, 33], excelDataStyle);
                                }
                                else
                                {

                                    foreach (var control in risk.APAControlDtos)
                                    {

                                        ApplyStylesToCellsRange(worksheet.Cells[riskRowNo, 2, riskRowNo, 33], excelDataStyle);
                                        int iucRowNo = 0;
                                        if (control.APAIUCDtos == null || control.APAIUCDtos.Count == 0)
                                        {
                                            ApplyStylesToCellsRange(worksheet.Cells[ControlRowNo, 2, ControlRowNo, 33], excelDataStyle);
                                        }
                                        else
                                        {
                                            foreach (var iuc in control.APAIUCDtos)
                                            {
                                                worksheet.Cells[iucRowNo + ControlRowNo, 16].Value = iuc.IUCId;
                                                worksheet.Cells[iucRowNo + ControlRowNo, 17].Value = iuc.IUCDescription;
                                                worksheet.Cells[iucRowNo + ControlRowNo, 18].Value = iuc.Origin;
                                                ApplyStylesToCellsRange(worksheet.Cells[iucRowNo + ControlRowNo, 2, iucRowNo + ControlRowNo, 33], excelDataStyle);
                                                iucRowNo += 1;

                                            }
                                        }
                                        // This condition for merging control details if the iuc count is above one
                                        if (control.APAIUCDtos.Count > 1)
                                        {
                                            ControlMergeCount = ControlMergeCount + control.APAIUCDtos.Count;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 10, ControlRowNo + (control.APAIUCDtos.Count - 1), 10);
                                            worksheet.Cells[ControlRowNo, 10].Value = control.ControlId;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 11, ControlRowNo + (control.APAIUCDtos.Count - 1), 11);
                                            worksheet.Cells[ControlRowNo, 11].Value = control.ControlDescription;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 12, ControlRowNo + (control.APAIUCDtos.Count - 1), 12);
                                            worksheet.Cells[ControlRowNo, 12].Value = control.NatureOfControl;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 13, ControlRowNo + (control.APAIUCDtos.Count - 1), 13);
                                            worksheet.Cells[ControlRowNo, 13].Value = control.Itsystem;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 14, ControlRowNo + (control.APAIUCDtos.Count - 1), 14);
                                            worksheet.Cells[ControlRowNo, 14].Value = control.ControlFrequency;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 15, ControlRowNo + (control.APAIUCDtos.Count - 1), 15);
                                            worksheet.Cells[ControlRowNo, 15].Value = control.ControlOwner;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 20, ControlRowNo + (control.APAIUCDtos.Count - 1), 20);
                                            worksheet.Cells[ControlRowNo, 20].Value = control.DiimplementationProcedure;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 21, ControlRowNo + (control.APAIUCDtos.Count - 1), 21);
                                            worksheet.Cells[ControlRowNo, 21].Value = control.DesignOfControlConclusion;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 22, ControlRowNo + (control.APAIUCDtos.Count - 1), 22);
                                            worksheet.Cells[ControlRowNo, 22].Value = control.ImplementationOfControlConclusion;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 23, ControlRowNo + (control.APAIUCDtos.Count - 1), 23);
                                            worksheet.Cells[ControlRowNo, 23].Value = control.RiskAssociateWithControl;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 24, ControlRowNo + (control.APAIUCDtos.Count - 1), 24);
                                            worksheet.Cells[ControlRowNo, 24].Value = control.OEID;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 25, ControlRowNo + (control.APAIUCDtos.Count - 1), 25);
                                            worksheet.Cells[ControlRowNo, 25].Value = control.OEDescription;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 26, ControlRowNo + (control.APAIUCDtos.Count - 1), 26);
                                            worksheet.Cells[ControlRowNo, 26].Value = control.OENature;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 27, ControlRowNo + (control.APAIUCDtos.Count - 1), 27);
                                            worksheet.Cells[ControlRowNo, 27].Value = control.OETiming;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 28, ControlRowNo + (control.APAIUCDtos.Count - 1), 28);
                                            worksheet.Cells[ControlRowNo, 28].Value = control.OEExtent;
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 19, ControlRowNo + (control.APAIUCDtos.Count - 1), 19);
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 20, ControlRowNo + (control.APAIUCDtos.Count - 1), 20);
                                            MergeRowsAndColumns(worksheet, ControlRowNo, 23, ControlRowNo + (control.APAIUCDtos.Count - 1), 23);
                                            ApplyStylesToCellsRange(worksheet.Cells[ControlRowNo, 2, ControlRowNo, 33], excelDataStyle);
                                            ControlRowNo = ControlRowNo + control.APAIUCDtos.Count;
                                        }
                                        else
                                        {
                                            ControlMergeCount = ControlMergeCount + 1;
                                            worksheet.Cells[ControlRowNo, 10].Value = control.ControlId;
                                            worksheet.Cells[ControlRowNo, 11].Value = control.ControlDescription;
                                            worksheet.Cells[ControlRowNo, 12].Value = control.NatureOfControl;
                                            worksheet.Cells[ControlRowNo, 13].Value = control.Itsystem;
                                            worksheet.Cells[ControlRowNo, 14].Value = control.ControlFrequency;
                                            worksheet.Cells[ControlRowNo, 15].Value = control.ControlOwner;
                                            worksheet.Cells[ControlRowNo, 20].Value = control.DiimplementationProcedure;
                                            worksheet.Cells[ControlRowNo, 21].Value = control.DesignOfControlConclusion;
                                            worksheet.Cells[ControlRowNo, 22].Value = control.ImplementationOfControlConclusion;
                                            worksheet.Cells[ControlRowNo, 23].Value = control.RiskAssociateWithControl;
                                            worksheet.Cells[ControlRowNo, 24].Value = control.OEID;
                                            worksheet.Cells[ControlRowNo, 25].Value = control.OEDescription;
                                            worksheet.Cells[ControlRowNo, 26].Value = control.OENature;
                                            worksheet.Cells[ControlRowNo, 27].Value = control.OETiming;
                                            worksheet.Cells[ControlRowNo, 28].Value = control.OEExtent;
                                            ApplyStylesToCellsRange(worksheet.Cells[ControlRowNo, 2, ControlRowNo, 33], excelDataStyle);
                                            ControlRowNo = ControlRowNo + 1;
                                        }
                                    }
                                }

                                if (risk.APAStDetailsDtos == null || risk.APAStDetailsDtos.Count == 0)
                                {

                                    ApplyStylesToCellsRange(worksheet.Cells[riskRowNo, 2, riskRowNo, 33], excelDataStyle);
                                }
                                else
                                {
                                    foreach (var ST in risk.APAStDetailsDtos)
                                    {
                                        int ipeRowNo = 0;
                                        if (ST.APAIPEDetailsDtos == null || ST.APAIPEDetailsDtos.Count == 0)
                                        {
                                            ApplyStylesToCellsRange(worksheet.Cells[STRowNo, 2, STRowNo, 33], excelDataStyle);
                                        }
                                        else
                                        {
                                            foreach (var ipe in ST.APAIPEDetailsDtos)
                                            {
                                                worksheet.Cells[ipeRowNo + STRowNo, 31].Value = ipe.Ipeid;
                                                worksheet.Cells[ipeRowNo + STRowNo, 32].Value = ipe.Ipedescription;
                                                worksheet.Cells[ipeRowNo + STRowNo, 33].Value = ipe.Ipesource;
                                                ApplyStylesToCellsRange(worksheet.Cells[ipeRowNo + STRowNo, 2, ipeRowNo + STRowNo, 33], excelDataStyle);
                                                ipeRowNo += 1;
                                            }

                                        }
                                        // This condition for merging St details if the ipe count is above one 
                                        if (ST.APAIPEDetailsDtos.Count > 1)
                                        {
                                            STMergeCount = STMergeCount + ST.APAIPEDetailsDtos.Count;
                                            MergeRowsAndColumns(worksheet, STRowNo, 29, STRowNo + (ST.APAIPEDetailsDtos.Count - 1), 29);
                                            worksheet.Cells[STRowNo, 29].Value = ST.STID;
                                            MergeRowsAndColumns(worksheet, STRowNo, 30, STRowNo + (ST.APAIPEDetailsDtos.Count - 1), 30);
                                            worksheet.Cells[STRowNo, 30].Value = ST.STIDDescription;
                                            STRowNo = STRowNo + ST.APAIPEDetailsDtos.Count;
                                        }
                                        else
                                        {
                                            STMergeCount = STMergeCount + 1;
                                            ApplyStylesToCellsRange(worksheet.Cells[STRowNo, 29], excelDataStyle);
                                            worksheet.Cells[STRowNo, 29].Value = ST.STID;
                                            worksheet.Cells[STRowNo, 30].Value = ST.STIDDescription;
                                            STRowNo += 1;
                                        }

                                    }
                                }
                                if (risk.APAProcessDtos != null && risk.APAProcessDtos.Count > 1)
                                {
                                    ProcessMergeCount = ProcessMergeCount + risk.APAProcessDtos.Count;

                                }
                                else
                                {
                                    ProcessMergeCount = ProcessMergeCount + 1;
                                }
                                if (risk.APAProcessDtos == null || risk.APAProcessDtos.Count == 0)
                                {
                                    ApplyStylesToCellsRange(worksheet.Cells[ProcrssRowNo, 2, ProcrssRowNo, 33], excelDataStyle);

                                }
                                else
                                {

                                    foreach (var process in risk.APAProcessDtos)
                                    {
                                        worksheet.Cells[ProcrssRowNo, 2].Value = process.ProcessId;
                                        worksheet.Cells[ProcrssRowNo, 3].Value = process.ProcessDescription;

                                        ApplyStylesToCellsRange(worksheet.Cells[ProcrssRowNo, 2, ProcrssRowNo, 33], excelDataStyle);
                                        ProcrssRowNo = ProcrssRowNo + 1;
                                    }
                                }



                                // Getting maximum count from St,Control, and Process this is for merging risk details with highest count
                                var l = new List<int>() { ProcessMergeCount, ControlMergeCount, STMergeCount };
                                RiskMergeCount = l.Max();
                                if (RiskMergeCount > 1)
                                {

                                    // Only if the count is above one means, we need to merge, otherwise no need to merge the cells
                                    if (ProcessMergeCount == 0)
                                    {
                                        MergeRowsAndColumns(worksheet, riskRowNo, 2, riskRowNo + (RiskMergeCount - 1), 2);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 3, riskRowNo + (RiskMergeCount - 1), 3);
                                    }
                                    if (risk.APAStDetailsDtos.Count == 0)
                                    {
                                        MergeRowsAndColumns(worksheet, riskRowNo, 29, riskRowNo + (RiskMergeCount - 1), 29);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 30, riskRowNo + (RiskMergeCount - 1), 30);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 31, riskRowNo + (RiskMergeCount - 1), 31);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 32, riskRowNo + (RiskMergeCount - 1), 32);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 33, riskRowNo + (RiskMergeCount - 1), 33);
                                    }
                                    if (risk.APAControlDtos.Count == 0)
                                    {
                                        MergeRowsAndColumns(worksheet, riskRowNo, 10, riskRowNo + (RiskMergeCount - 1), 10);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 11, riskRowNo + (RiskMergeCount - 1), 11);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 12, riskRowNo + (RiskMergeCount - 1), 12);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 13, riskRowNo + (RiskMergeCount - 1), 13);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 14, riskRowNo + (RiskMergeCount - 1), 14);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 15, riskRowNo + (RiskMergeCount - 1), 15);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 21, riskRowNo + (RiskMergeCount - 1), 21);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 22, riskRowNo + (RiskMergeCount - 1), 22);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 23, riskRowNo + (RiskMergeCount - 1), 23);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 24, riskRowNo + (RiskMergeCount - 1), 24);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 25, riskRowNo + (RiskMergeCount - 1), 25);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 26, riskRowNo + (RiskMergeCount - 1), 26);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 27, riskRowNo + (RiskMergeCount - 1), 27);
                                        MergeRowsAndColumns(worksheet, riskRowNo, 28, riskRowNo + (RiskMergeCount - 1), 28);
                                    }

                                    MergeRowsAndColumns(worksheet, riskRowNo, 4, riskRowNo + (RiskMergeCount - 1), 4);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 5, riskRowNo + (RiskMergeCount - 1), 5);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 6, riskRowNo + (RiskMergeCount - 1), 6);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 7, riskRowNo + (RiskMergeCount - 1), 7);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 8, riskRowNo + (RiskMergeCount - 1), 8);
                                    MergeRowsAndColumns(worksheet, riskRowNo, 9, riskRowNo + (RiskMergeCount - 1), 9);

                                }
                                // After merging the cells, removing border for adjusting the count, for ex, Overall count is 7, St is 3, control is 5 means, St having 5 empty cells, so then we need to remove the last index of st cells to maximum count.
                                if (risk.APAProcessDtos != null && risk.APAProcessDtos.Count >= 1 && risk.APAProcessDtos.Count < RiskMergeCount)
                                {
                                    RemoveBorder(riskRowNo + (ProcessMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 2);
                                    RemoveBorder(riskRowNo + (ProcessMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 3);
                                }
                                if (STMergeCount >= 1 && STMergeCount < RiskMergeCount)
                                {
                                    RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 29);
                                    RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 30);
                                    RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 31);
                                    RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 32);
                                    RemoveBorder(riskRowNo + (STMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 33);
                                }
                                if (ControlMergeCount >= 1 && ControlMergeCount < RiskMergeCount)
                                {
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 10);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 11);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 12);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 13);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 14);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 15);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 16);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 17);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 18);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 19);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 20);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 21);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 22);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 23);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 24);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 25);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 26);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 27);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 28);
                                    RemoveBorder(riskRowNo + (ControlMergeCount - 1), riskRowNo + (RiskMergeCount - 1), worksheet, 29);
                                }

                            }
                            // Remove St Id Border its mentioned because st is not related to control, so that look wise differ from control
                            RemoveBorder(7, worksheet.Dimension.End.Row, worksheet, 29);

                            RiskHeadingRowNo = +3;
                        }
                        worksheet.Cells.AutoFitColumns();
                        worksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                        SetColumnWidth(worksheet, columnWidths);
                        excelContent = package.GetAsByteArray();
                        //var FolderPathName = FindFolderPathName(engagementDetails, ItemId, Constants.APA);
                        //string FilePath = UploadExcelToSPSiteAndSavePath(engagementDetails.AuditFirmClientDetailsId, EngCode, ItemId, null, Constants.APA, FolderPathName, excelContent);

                    }
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return excelContent;
        }

        public byte[] GetITProcessExcel(string EngCode, string ItemId, string ItemCategory)
        {
            byte[] excelContent = new byte[] { };
            try
            {
                EngagementDetail engagementDetails = GetEngagementDetailsByEngCode(EngCode);
                var entityName = _adatDBContext.MasterEntityClassifications.Where(x => x.Id == engagementDetails.Id).Select(x => x.Value).FirstOrDefault();

                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                ExcelDataStyle excelDataStyle = new ExcelDataStyle();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Understanding IT Landscape");
                    worksheet.Protection.IsProtected = true;
                    worksheet.Protection.SetPassword(_appSettings.ExcelPassword);
                    RemoveExcelBorder(worksheet);
                    Dictionary<int, double> columnWidths = new Dictionary<int, double>()
            {
                {1,4 },
                {2,29.7 },
                {3,22.3 },
                {4,34.4 },
                {5,24.9 },
                {6,18.9 },
                {7,22.7 },
                {8,20.4 },
                {9,19.7 },
                {10,18.9 }
            };

                    worksheet.Cells[2, 2].Value = $"Name of Entity : {entityName}";
                    worksheet.Cells[3, 2].Value = "Audit for the year ended " + GetFormattedAuditYear(engagementDetails?.PeriodEnd);

                    worksheet.Cells[6, 2].Value = $"Understanding Information Technology (IT) Landscape";
                    worksheet.Cells[8, 2].Value = $"Information Technology General Controls";

                    excelDataStyle = new ExcelDataStyle { FontBold = true, CellsFontColor = "#000000", FontName = "Verdana", FontSize = 9 };
                    ApplyStylesToCellsRange(worksheet.Cells[2, 2, 8, 2], excelDataStyle);


                    excelDataStyle = new ExcelDataStyle
                    {
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#D9D9D9",
                        FontName = "Verdana",
                        FontSize = 9,
                        WrapText = true,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"
                    };

                    worksheet.Cells[10, 2, 10, 9].Merge = true;
                    worksheet.Cells[10, 2].Value = "SA 315 (Revised) requires auditors to take into account the increasing use and complexity of Information Technology (IT) while assessing the risk of material misstatements during the audits. The extent of the auditor’s understanding of the IT processes, including the extent to which the Entity has general IT controls in place, will vary with the nature and circumstances of the Entity and its IT environment, as well as based on the nature and extent of the controls identified by the auditor. As the Entity’s IT environment and IT systems become more complex, the work performed will likely involve team members with specialized IT skills. \r\nThe extent of the auditor’s understanding of the IT processes, including the extent to which the entity has general IT controls in place, will vary with the nature and circumstances of the Entity, its IT environment and the nature and extent of the controls identified by the auditor.\r\n\r\nFollowing aspects of IT are required to be understood for the purposes of understanding the information system: \r\n(a) The IT environment relevant to the information system and \r\n(b) The Entity’s use of IT (i.e., IT applications relevant to the flows of transactions and processing of information in the information system). \r\n\r\nThe auditor is only required to identify the IT applications and other aspects of the IT environment that are subject to risks arising from the use of IT for the identified controls in the control activities component. These identified controls are focused on information processing controls that directly address the integrity of information (i.e., the completeness, accuracy and validity of transactions and other information). From this, the auditor is then required to identify the related risks arising from the use of IT and the entity’s general IT controls that address such risks. D&I is required for these ‘identified’ IT general controls.\r\n\r\nInformation Technology General Controls (ITGCs): IT General Controls are the controls over the entity’s IT processes that support the continued proper operation of the IT environment, including the continued effective functioning of information processing controls and the integrity of information (i.e., the completeness, accuracy and validity of information) in the entity’s information system. \r\n\r\nIT General Controls are policies and procedures that relate to many applications and support the effective functioning of application controls. They apply to mainframe, miniframe, and end-user environments. IT General controls that maintain the integrity of information and security of data commonly include controls over the following domains: \r\n• Data centre and network operations. \r\n• Program change. \r\n• Access security. \r\n• Program Developments\r\n\r\nThe below template can be modified by the auditor to add any additional questions relating to understanding the IT environment or modify the response given for each of the understanding below based on the facts and circumstances applicable to the audit engagement.";

                    worksheet.Row(10).Height = 322.4;

                    ApplyStylesToCellsRange(worksheet.Cells[10, 2, 10, 9], excelDataStyle);
                    worksheet.Cells.AutoFitColumns();
                    worksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    SetColumnWidth(worksheet, columnWidths);

                    // worksheet - UAU

                    var worksheet1 = package.Workbook.Worksheets.Add("Application universe");
                    worksheet.Protection.IsProtected = true;
                    worksheet.Protection.SetPassword(_appSettings.ExcelPassword);
                    RemoveExcelBorder(worksheet1);

                    // Set header
                    worksheet1.Cells[2, 2].Value = "Understanding Application universe";
                    var headerStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        CellsFontColor = "#000000",
                        FontName = "Verdana",
                        FontSize = 9
                    };
                    ApplyStylesToCellsRange(worksheet1.Cells[2, 2], headerStyle);
                    worksheet1.Cells[2, 2, 2, 5].Merge = true;

                    // Define table headers
                    int ITRiskHeadingRowNo = worksheet1.Dimension.End.Row + 2;
                    worksheet1.Cells[ITRiskHeadingRowNo, 2].Value = "Sl No.";
                    worksheet1.Cells[ITRiskHeadingRowNo, 2, 5, 2].Merge = true;
                    worksheet1.Cells[ITRiskHeadingRowNo, 3].Value = "Application Name";
                    worksheet1.Cells[ITRiskHeadingRowNo, 3, 5, 3].Merge = true;
                    worksheet1.Cells[ITRiskHeadingRowNo, 4].Value = "Application Description";
                    worksheet1.Cells[ITRiskHeadingRowNo, 4, 5, 4].Merge = true;
                    worksheet1.Cells[ITRiskHeadingRowNo, 5].Value = "Underlying Infrastructure";
                    worksheet1.Cells[ITRiskHeadingRowNo, 5, ITRiskHeadingRowNo, 6].Merge = true;
                    worksheet1.Cells[ITRiskHeadingRowNo, 5, ITRiskHeadingRowNo, 6].Style.WrapText = true;
                    worksheet1.Cells[ITRiskHeadingRowNo + 1, 5].Value = "Database (version details)\r\n";
                    worksheet1.Cells[ITRiskHeadingRowNo + 1, 6].Value = "Operating System (version details)\r\n";
                    worksheet1.Cells[ITRiskHeadingRowNo, 7].Value = "Authentication Mechanism";
                    worksheet1.Cells[ITRiskHeadingRowNo, 7, 5, 7].Merge = true;
                    worksheet1.Cells[ITRiskHeadingRowNo, 8].Value = "Interfaces, if any";
                    worksheet1.Cells[ITRiskHeadingRowNo, 8, 5, 8].Merge = true;
                    worksheet1.Cells[ITRiskHeadingRowNo, 9].Value = "In-house developed / Off-the-shelf / Procured and highly customized";
                    worksheet1.Cells[ITRiskHeadingRowNo, 9, 5, 9].Merge = true;
                    worksheet1.Cells[ITRiskHeadingRowNo, 10].Value = "Hosted on cloud / On Premise";
                    worksheet1.Cells[ITRiskHeadingRowNo, 10, 5, 10].Merge = true;
                    worksheet1.Cells[ITRiskHeadingRowNo, 11].Value = "Cloud Vendor details";
                    worksheet1.Cells[ITRiskHeadingRowNo, 11, 5, 11].Merge = true;
                    worksheet1.Cells[ITRiskHeadingRowNo, 12].Value = "Is Systems and Organisation Controls (SOC) 1 Type 2 report available for the audit period? (Yes / No)";
                    worksheet1.Cells[ITRiskHeadingRowNo, 12, 5, 12].Merge = true;
                    worksheet1.Cells[ITRiskHeadingRowNo, 13].Value = "Data Centre Location";
                    worksheet1.Cells[ITRiskHeadingRowNo, 13, 5, 13].Merge = true;


                    excelDataStyle = new ExcelDataStyle
                    {

                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Center,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = "#000000"


                    };
                    ApplyStylesToCellsRange(worksheet1.Cells[ITRiskHeadingRowNo, 2, ITRiskHeadingRowNo + 1, 13], excelDataStyle);

                    // Adjust row height for the header row
                    worksheet1.Row(ITRiskHeadingRowNo).Height = 32;
                    worksheet1.Row(ITRiskHeadingRowNo + 1).Height = 25;

                    // Define column widths
                    Dictionary<int, double> columnWidths1 = new Dictionary<int, double>()
                    {

                     {2, 15},
                     {3, 30},
                     {4, 30},
                     {5, 30},
                     {6, 30},
                     {7, 30},
                     {8, 30},
                     {9, 30},
                     {10, 30},
                     {11, 40},
                     {12, 40},
                     {13,20 }
                    };


                    foreach (var pair in columnWidths1)
                    {
                        worksheet1.Column(pair.Key).Width = pair.Value;
                    }
                    SetColumnWidth(worksheet1, columnWidths1);

                    worksheet1.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                    var UAUdetails = _adatDBContext.EngagementRiskUaus.Where(x => x.EngCode == EngCode).ToList();
                    int currentRow = worksheet1.Dimension.End.Row + 1;
                    var slNo = 1;

                    // Iterate through each item in UAUdetails
                    foreach (var items in UAUdetails)
                    {
                        worksheet1.Cells[currentRow, 2].Value = slNo++;

                        // Populate the data in the corresponding cells
                        worksheet1.Cells[currentRow, 3].Value = items.AppDb;
                        worksheet1.Cells[currentRow, 4].Value = items.AppDbdescription;
                        worksheet1.Cells[currentRow, 5].Value = items.Dbdetail;
                        worksheet1.Cells[currentRow, 6].Value = items.Osdetail;
                        worksheet1.Cells[currentRow, 7].Value = items.AuthMechanism;
                        worksheet1.Cells[currentRow, 8].Value = items.AppInterfaceDetails;
                        worksheet1.Cells[currentRow, 9].Value = items.IsNewDeployment;
                        worksheet1.Cells[currentRow, 10].Value = items.HostingDetail;
                        worksheet1.Cells[currentRow, 11].Value = items.Cloudvendor;
                        worksheet1.Cells[currentRow, 12].Value = items.IsReportAvailable;
                        worksheet1.Cells[currentRow, 13].Value = items.Dclocation;

                        excelDataStyle = new ExcelDataStyle
                        {

                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000",
                            HorizontalAlignment = ExcelHorizontalAlignment.Justify,


                        };
                        ApplyStylesToCellsRange(worksheet1.Cells[currentRow, 2, currentRow, 13], excelDataStyle);


                        currentRow++;
                    }



                    //worksheet 2  -KFA

                    var worksheet2 = package.Workbook.Worksheets.Add("Key Financial Applications");
                    worksheet2.Protection.IsProtected = true;
                    worksheet2.Protection.SetPassword(_appSettings.ExcelPassword);

                    // Remove Excel borders if necessary
                    RemoveExcelBorder(worksheet2);
                    // Set header
                    worksheet2.Cells[2, 2].Value = "Considerations for identifying Key Financial Applications (KFA) - List each applications / tools";
                    headerStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        CellsFontColor = "#000000",
                        FontName = "Verdana",
                        FontSize = 9
                    };
                    ApplyStylesToCellsRange(worksheet2.Cells[2, 2], headerStyle);
                    worksheet2.Cells[2, 2, 2, 15].Merge = true;

                    // Define table headers
                    int rowNo = worksheet2.Dimension.End.Row + 2;
                    worksheet2.Cells[rowNo, 2].Value = "Sl. No.";
                    worksheet2.Cells[rowNo, 2, 5, 2].Merge = true;
                    worksheet2.Cells[rowNo, 3].Value = "Application / Tool Name";
                    worksheet2.Cells[rowNo, 3, 5, 3].Merge = true;
                    worksheet2.Cells[rowNo, 4].Value = "Application / Tool Description";
                    worksheet2.Cells[rowNo, 4, 5, 4].Merge = true;
                    worksheet2.Cells[rowNo, 5].Value = "Mapping to the relevant Business Processes";
                    worksheet2.Cells[rowNo, 5, 5, 5].Merge = true;
                    worksheet2.Cells[rowNo, 6].Value = "Impacted Account Balances";
                    worksheet2.Cells[rowNo, 6, 5, 6].Merge = true;

                    // Merge the cells for "Application Scoping considerations" across both rows
                    worksheet2.Cells[rowNo, 7].Value = "Application Scoping considerations";
                    worksheet2.Cells[rowNo, 7, rowNo, 11].Merge = true;
                    worksheet2.Cells[rowNo, 7, rowNo, 11].Style.WrapText = true;

                    // Apply green background color to the "Application Scoping considerations" merged cell
                    worksheet2.Cells[4, 7, 4, 10].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet2.Cells[4, 7, 4, 10].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#00FF00")); // Green color

                    worksheet2.Cells[rowNo + 1, 7].Value = "Automated Controls including automated elements of semi-automated controls";
                    worksheet2.Cells[rowNo + 1, 8].Value = "Automated Calculation and Accounting Procedures";
                    worksheet2.Cells[rowNo + 1, 9].Value = "System Generated Reports [Information Used in Controls (IUCs) and Information Produced by Entity (IPEs)]";
                    worksheet2.Cells[rowNo + 1, 10].Value = "System Interfaces";
                    worksheet2.Cells[rowNo + 1, 11].Value = "Access Security (Sensitive Access and / or Segregation of Duties)";

                    worksheet2.Cells[rowNo, 12].Value = "Complex / highly automated business process?";
                    worksheet2.Cells[rowNo, 12, 5, 12].Merge = true;
                    worksheet2.Cells[rowNo, 13].Value = "Relevance to the audit";
                    worksheet2.Cells[rowNo, 13, 5, 13].Merge = true;
                    worksheet2.Cells[rowNo, 14].Value = "Considered for ITGC scoping? (Yes / No)";
                    worksheet2.Cells[rowNo, 14, 5, 14].Merge = true;
                    worksheet2.Cells[rowNo, 15].Value = "Auditor's justification for scoping inclusions and exclusions";
                    worksheet2.Cells[rowNo, 15, 5, 15].Merge = true;

                    // Apply styles to headers
                    excelDataStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Center,



                    };
                    ApplyStylesToCellsRange(worksheet2.Cells[rowNo, 2, rowNo + 1, 15], excelDataStyle);
                    worksheet2.Cells[4, 7, 4, 10].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet2.Cells[4, 7, 4, 10].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#2299617")); // Green color

                    // Adjust row height for the header rows
                    worksheet2.Row(rowNo).Height = 20;
                    worksheet2.Row(rowNo + 1).Height = 60;

                    // Define column widths
                    Dictionary<int, double> columnWidths2 = new Dictionary<int, double>()
        {
            {2, 10},
            {3, 25},
            {4, 30},
            {5, 30},
            {6, 20},
            {7, 20},
            {8, 20},
            {9, 30},
            {10, 20},
            {11, 30},
            {12, 20},
            {13, 20},
            {14, 20},
            {15, 30}
        };

                    SetColumnWidth(worksheet2, columnWidths2);

                    // Set vertical alignment for the entire worksheet
                    worksheet2.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                    //var UAUdetails = _adatDBContext.EngagementRiskUaus.Where(x => x.EngCode == EngCode).ToList();

                    var IKFADetails = _adatDBContext.EngagementIkfas.Where(x => x.EngCode == EngCode).ToList();
                    var serno = 1;

                    int currentRowKFA = rowNo + 2;

                    foreach (var items in IKFADetails)
                    {
                        worksheet2.Cells[currentRowKFA, 2].Value = serno++;


                        worksheet2.Cells[currentRowKFA, 3].Value = UAUdetails.Where(x => x.Id == items.UauappId).Select(x => x.AppDb).FirstOrDefault();
                        worksheet2.Cells[currentRowKFA, 4].Value = UAUdetails.Where(x => x.Id == items.UauappId).Select(x => x.AppDbdescription).FirstOrDefault();

                        // Populate the data in the corresponding cells

                        worksheet2.Cells[currentRowKFA, 5].Value = items.IsRelevence;
                        worksheet2.Cells[currentRowKFA, 6].Value = items.AccountBalance;
                        worksheet2.Cells[currentRowKFA, 7].Value = items.IsAutomatedControl;
                        worksheet2.Cells[currentRowKFA, 8].Value = items.AutoCalc;
                        worksheet2.Cells[currentRowKFA, 9].Value = items.SysGenRep;
                        worksheet2.Cells[currentRowKFA, 10].Value = UAUdetails.Where(x => x.Id == items.UauappId).Select(x => x.AppInterfaceDetails).FirstOrDefault();
                        worksheet2.Cells[currentRowKFA, 11].Value = items.IsAccessSecurity;
                        worksheet2.Cells[currentRowKFA, 12].Value = items.IsComplex;
                        worksheet2.Cells[currentRowKFA, 13].Value = items.IsRelevence;
                        worksheet2.Cells[currentRowKFA, 14].Value = items.Itgscope;
                        worksheet2.Cells[currentRowKFA, 15].Value = items.Justification;

                        excelDataStyle = new ExcelDataStyle
                        {

                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000",
                            HorizontalAlignment = ExcelHorizontalAlignment.Justify,


                        };
                        ApplyStylesToCellsRange(worksheet2.Cells[currentRowKFA, 2, currentRowKFA, 15], excelDataStyle);


                        currentRowKFA++;
                    }

                    //worksheet 3 - RAIT

                    var worksheet3 = package.Workbook.Worksheets.Add("RAIT");
                    worksheet3.Protection.IsProtected = true;
                    worksheet3.Protection.SetPassword(_appSettings.ExcelPassword);

                    // Remove Excel borders if necessary
                    RemoveExcelBorder(worksheet3);
                    // Set header
                    worksheet3.Cells[2, 2].Value = "Risk arising from the use of IT (RAIT)";
                    headerStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        CellsFontColor = "#000000",
                        FontName = "Verdana",
                        FontSize = 9,
                        Underline = true
                    };
                    ApplyStylesToCellsRange(worksheet3.Cells[2, 2], headerStyle);
                    worksheet3.Cells[2, 2, 2, 4].Merge = true;

                    int rowNos = worksheet3.Dimension.End.Row + 3;
                    worksheet3.Cells[rowNos, 7].Value = "RAIT Risk Considerations – Relevancy to Financial Reporting";
                    worksheet3.Cells[rowNos, 7, rowNos, 14].Merge = true;

                    worksheet3.Cells[rowNos, 15].Value = "RAIT Risk Considerations – Technology Platform";
                    worksheet3.Cells[rowNos, 15, rowNos, 22].Merge = true;

                    worksheet3.Cells[rowNos, 23].Value = "RAIT Risk Considerations – Others";
                    worksheet3.Cells[rowNos, 23, rowNos, 25].Merge = true;

                    worksheet3.Cells[rowNos, 26].Value = "IT Risk Assessment";

                    worksheet3.Cells[rowNos, 26, rowNos, 27].Merge = true;

                    // Adjust row height for the header row
                    worksheet3.Row(rowNos).Height = 30;

                    // Apply styles to headers
                    headerStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#2299617",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Center
                    };
                    ApplyStylesToCellsRange(worksheet3.Cells[rowNos, 7, rowNos, 27], headerStyle);
                    worksheet3.Row(rowNos).Height = 20;

                    // Define column widths
                    Dictionary<int, double> columnWidths3 = new Dictionary<int, double>()
{
    {2, 10},
    {3, 25},
    {4, 40},
    {5, 40},
    {6, 20},
    {7, 40},
    {8, 20},
    {9, 20},
    {10, 30},
    {11, 30},
    {12, 40},
    {13, 40},
    {14, 40},
    {15, 30},
    {16, 20},
    {17, 30},
    {18, 40},
    {19, 40},
    {20, 20},
    {21, 30},
    {22, 30},
    {23, 30},
    {24, 40},
    {25, 40},
    {26, 40},
    {27, 40}
};
                    int rowNos1 = worksheet3.Dimension.End.Row + 1;
                    worksheet3.Cells[rowNos1, 2].Value = "Sl. No";
                    worksheet3.Cells[rowNos1, 3].Value = "Application Name";
                    worksheet3.Cells[rowNos1, 4].Value = "Application Description";
                    worksheet3.Cells[rowNos1, 5].Value = "Applicable Module catering to multiple business processes";
                    worksheet3.Cells[rowNos1, 6].Value = "Scoping Decision? (Yes / No)";
                    worksheet3.Cells[rowNos1, 7].Value = "Pervasiveness to the business and financial reporting";
                    worksheet3.Cells[rowNos1, 8].Value = "Volume of transactions";
                    worksheet3.Cells[rowNos1, 9].Value = "Automated Controls";
                    worksheet3.Cells[rowNos1, 10].Value = "Automated Report Logic";
                    worksheet3.Cells[rowNos1, 11].Value = "System Interfaces";
                    worksheet3.Cells[rowNos1, 12].Value = "Access Security (Sensitive Access and Segregation of Duties)";
                    worksheet3.Cells[rowNos1, 13].Value = "Complexity of the business processes / Highly automated processes? (Yes / No)";
                    worksheet3.Cells[rowNos1, 14].Value = "History of errors relating to IT affecting financial reporting";
                    worksheet3.Cells[rowNos1, 15].Value = "Status of IT Environment and Governance";
                    worksheet3.Cells[rowNos1, 16].Value = "No. of Users in the application";
                    worksheet3.Cells[rowNos1, 17].Value = "Complexity of security";
                    worksheet3.Cells[rowNos1, 18].Value = "Number and nature of modifications to the application";
                    worksheet3.Cells[rowNos1, 19].Value = "Data migration(if applicable)";
                    worksheet3.Cells[rowNos1, 20].Value = "Usage of systematic jobs";
                    worksheet3.Cells[rowNos1, 21].Value = "Web-facing application?(Yes / No)";
                    worksheet3.Cells[rowNos1, 22].Value = "Audit Trail is enabled?(Yes / No)";
                    worksheet3.Cells[rowNos1, 23].Value = "Whether the application is in-house developed or Procured ?";
                    worksheet3.Cells[rowNos1, 24].Value = "Highly customised / Off-the-shelf";
                    worksheet3.Cells[rowNos1, 25].Value = "Source Code resides with the management / Third Party Vendor?";
                    worksheet3.Cells[rowNos1, 26].Value = "RAIT Classification\r\n (Higher / Not Higher)";
                    worksheet3.Cells[rowNos1, 27].Value = "Factors Considered When Assessing Risk Associated with the System";

                    excelDataStyle = new ExcelDataStyle
                    {
                        FontBold = true,
                        FontName = "Verdana",
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = "#002C6E",
                        CellsFontColor = "#FFFFFF",
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Center,
                    };
                    ApplyStylesToCellsRange(worksheet3.Cells[rowNos1, 2, rowNos1, 27], excelDataStyle);
                    worksheet3.Row(rowNos1).Height = 60;

                    //worksheet2.Cells[6, 2, 6, 25].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    //worksheet2.Cells[6, 2, 6, 25].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#002C6E"));

                    var RAITdetails = _adatDBContext.EngagementRaits.Where(x => x.EngCode == EngCode).ToList();

                    var sno = 1;
                    // Assuming you have a list of data called 'raitData'
                    int currentRowrait = rowNos1 + 1; // Start from the next row after the headers

                    var mappingBusiness = _adatDBContext.EngagementRiskMappedApplicationToBusinesses.ToList();
                    foreach (var item in RAITdetails)
                    {
                        worksheet3.Cells[currentRowrait, 2].Value = sno++;

                        // worksheet3.Cells[currentRowrait, 2].Value = item.SlNo;
                        worksheet3.Cells[currentRowrait, 3].Value = UAUdetails.Where(x => x.Id == item.UauappId).Select(x => x.AppDb).FirstOrDefault();
                        worksheet3.Cells[currentRowrait, 4].Value = UAUdetails.Where(x => x.Id == item.UauappId).Select(x => x.AppDbdescription).FirstOrDefault();
                        var ikfaids = IKFADetails.Where(x => x.EngCode == EngCode && x.UauappId == item.UauappId).Select(x => x.Id).ToList();
                        var mappedapplicationtobusiness = mappingBusiness.Where(x => ikfaids.Contains(x.Ikfaid)).Select(x => x.ApplicationtoBusinessName).ToList();
                        worksheet3.Cells[currentRowrait, 5].Value = string.Join(",", mappedapplicationtobusiness);
                        worksheet3.Cells[currentRowrait, 6].Value = IKFADetails.Where(x => x.UauappId == item.UauappId).Select(x => x.Itgscope).FirstOrDefault();
                        worksheet3.Cells[currentRowrait, 7].Value = item.Pervasivness;
                        worksheet3.Cells[currentRowrait, 8].Value = item.VolumeTrans;
                        worksheet3.Cells[currentRowrait, 9].Value = item.AutoControls;
                        worksheet3.Cells[currentRowrait, 10].Value = item.AutoReports;
                        worksheet3.Cells[currentRowrait, 11].Value = UAUdetails.Where(x => x.Id == item.UauappId).Select(x => x.AppInterfaceDetails).FirstOrDefault();
                        worksheet3.Cells[currentRowrait, 12].Value = IKFADetails.Where(x => x.UauappId == item.UauappId).Select(x => x.IsAccessSecurity).FirstOrDefault();
                        worksheet3.Cells[currentRowrait, 13].Value = item.Complexity;
                        worksheet3.Cells[currentRowrait, 14].Value = item.HistoryOfErrors;
                        worksheet3.Cells[currentRowrait, 15].Value = item.Itstatus;
                        worksheet3.Cells[currentRowrait, 16].Value = item.NoOfUsers;
                        worksheet3.Cells[currentRowrait, 17].Value = item.Complexity;
                        worksheet3.Cells[currentRowrait, 18].Value = item.Modification;
                        worksheet3.Cells[currentRowrait, 19].Value = item.DataMig;
                        worksheet3.Cells[currentRowrait, 20].Value = item.SisJobs;
                        worksheet3.Cells[currentRowrait, 21].Value = item.IsWebFacing;
                        worksheet3.Cells[currentRowrait, 22].Value = item.IsAuditTrial;
                        //   worksheet3.Cells[currentRowrait, 23].Value = item.ApplicationDevelopment;
                        //  worksheet3.Cells[currentRowrait, 24].Value = item.CustomizedOffTheShelf;
                        worksheet3.Cells[currentRowrait, 25].Value = UAUdetails.Where(x => x.Id == item.UauappId).Select(x => x.SourceCode).FirstOrDefault();
                        worksheet3.Cells[currentRowrait, 26].Value = item.Raitclassification;
                        worksheet3.Cells[currentRowrait, 27].Value = item.Factors;

                        excelDataStyle = new ExcelDataStyle
                        {

                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = "#000000",
                            HorizontalAlignment = ExcelHorizontalAlignment.Justify


                        };
                        ApplyStylesToCellsRange(worksheet3.Cells[currentRowrait, 2, currentRowrait, 27], excelDataStyle);



                        currentRowrait++; // Move to the next row for the next item
                    }


                    SetColumnWidth(worksheet3, columnWidths3);

                    excelContent = package.GetAsByteArray();
                    var FolderPathName = FindFolderPathName(engagementDetails, ItemId, Constants.ITPR);
                    string FilePath = UploadExcelToSPSiteAndSavePath(engagementDetails.AuditFirmClientDetailsId, EngCode, ItemId, null, Constants.ITPR, FolderPathName, excelContent);

                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return excelContent;
        }

        public byte[] GetBulkExcelValidation(List<BulkValidationDto> bulkValidation)
        {
            byte[] excelContent = new byte[] { };
            try
            {

                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                ExcelDataStyle excelDataStyle = new ExcelDataStyle();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Bulk validation");

                    worksheet.Cells[1, 1].Value = ExcelBulkValidation.RowNo;
                    worksheet.Cells[1, 2].Value = ExcelBulkValidation.FieldName;
                    worksheet.Cells[1, 3].Value = ExcelBulkValidation.FieldValue;
                    worksheet.Cells[1, 4].Value = ExcelBulkValidation.Discrepancy;
                    excelDataStyle = new ExcelDataStyle
                    {

                        FontBold = true,
                        FontName = ExcelColorDesign.FontName,
                        FontSize = 9,
                        ExcelFillStylePattern = ExcelFillStyle.Solid,
                        CellsBgColor = ExcelColorDesign.CellsBgColor,
                        CellsFontColor = ExcelColorDesign.CellsFontColor,
                        WrapText = true,
                        HorizontalAlignment = ExcelHorizontalAlignment.Center,
                        BorderStyle = ExcelBorderStyle.Thin,
                        BorderColor = ExcelColorDesign.BorderColor


                    };
                    ApplyStylesToCellsRange(worksheet.Cells[1, 1, 1, 4], excelDataStyle);
                    int rowNo = worksheet.Dimension.End.Row + 1;
                    foreach (var items in bulkValidation)
                    {
                        worksheet.Cells[rowNo, 1].Value = items.RowNo;
                        worksheet.Cells[rowNo, 2].Value = items.FieldName;
                        worksheet.Cells[rowNo, 3].Value = items.FieldValue;
                        worksheet.Cells[rowNo, 4].Value = items.Discrepancy;


                        excelDataStyle = new ExcelDataStyle
                        {

                            BorderStyle = ExcelBorderStyle.Thin,
                            BorderColor = ExcelColorDesign.BorderColor,
                            HorizontalAlignment = ExcelHorizontalAlignment.Justify,


                        };
                        ApplyStylesToCellsRange(worksheet.Cells[rowNo, 1, rowNo, 4], excelDataStyle);
                        rowNo++;
                    }
                    excelContent = package.GetAsByteArray();
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return excelContent;
        }

        public byte[] ASMWorkpaperDetails(string Engcode, string ItemCategory)
        {
            byte[] excelContent = new byte[] { };
            try
            {
                EngagementDetail engagementDetails = GetEngagementDetailsByEngCode(Engcode);
                ASMWorkpaperDto asmControls = _riskRepository.ASMExcelDetails(Engcode, ItemCategory);
                if (asmControls.DiAndOEControlsDetails != null && asmControls.DiAndOEControlsDetails.Any())
                {
                    ExcelPackage.LicenseContext = LicenseContext.Commercial;
                    using (var package = new ExcelPackage())
                    {
                        var controlWorksheet = package.Workbook.Worksheets.Add(ASMExcelConstants.ASMControls);
                        var misstatementWorksheet = package.Workbook.Worksheets.Add(ASMExcelConstants.ASMMisstatements);
                        var misstatementWorksheetWithTCWG = package.Workbook.Worksheets.Add(ASMExcelConstants.ASMTCWGCommunication);
                        var misstatementWorksheetWithEoM = package.Workbook.Worksheets.Add(ASMExcelConstants.ASMEmphasisofMatter);
                        for (int i = 0; i < 4; i++)
                        {
                            package.Workbook.Worksheets[i].Protection.IsProtected = true;
                            package.Workbook.Worksheets[i].Protection.SetPassword(_appSettings.ExcelPassword);
                        }

                        RemoveExcelBorder(controlWorksheet);
                        RemoveExcelBorder(misstatementWorksheet);
                        RemoveExcelBorder(misstatementWorksheetWithTCWG);
                        RemoveExcelBorder(misstatementWorksheetWithEoM);
                        setControlWorksheetData(controlWorksheet,asmControls.DiAndOEControlsDetails);
                        setStWorksheetData(misstatementWorksheet,asmControls.stMisstatementsDetails,ASMExcelConstants.StMisstated);
                        setStWorksheetData(misstatementWorksheetWithTCWG, asmControls.st_TCWGCommunicateDetails, ASMExcelConstants.StTCWG);
                        setStWorksheetData(misstatementWorksheetWithEoM, asmControls.stEmphasisOfMattersDetails, ASMExcelConstants.StEOP);
                        excelContent = package.GetAsByteArray();
                        var FolderPathName = FindFolderPathName(engagementDetails, string.Empty, Constants.ASM);
                        string FilePath = UploadExcelToSPSiteAndSavePath(engagementDetails.AuditFirmClientDetailsId, Engcode, null, null, Constants.ASM, FolderPathName, excelContent);

                    }
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return excelContent;
        }

        private void setStWorksheetData(ExcelWorksheet misstatementWorksheet, List<SubstensiveTestingDetails> stmisstatements,int type)
        {
            ExcelDataStyle excelDataStyle = new ExcelDataStyle();
            Dictionary<int, double> columnWidths = new Dictionary<int, double>()
                        {
                             {1,4 },
                             {2,15.9 },
                             {3,44.89 },
                             {4,18.22 },
                             {5,17.22 },
                             {6,11.89 },
                             {7,20 },
                             {8,18.9 },
                             {9,40 },
                             {10,18.5 },
                             {11,14.8 },
                             {12,23.8 },
                             {13, 23.4},
                             {14,18.6 },
                             {15, 18.9},
                             {16, 25.7},
                             {17, 14.1},
                            {18,34 },
                            {19,30 },
                            {20,30 }
                        };
            misstatementWorksheet.Cells[4, 2].Value = headlineBasedType(type);
            excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = ASMExcelConstants.FontName, FontSize = 10 };
            excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = ASMExcelConstants.FontName, FontSize = 9 };
            ApplyStylesToCellsRange(misstatementWorksheet.Cells[4, 2, 5, 2], excelDataStyle);
            int riskHeadingRowNo = misstatementWorksheet.Dimension.End.Row + 1;
            setHeaderNames(misstatementWorksheet, riskHeadingRowNo, type);
            excelDataStyle = headerStyle();
            ApplyStylesToCellsRange(misstatementWorksheet.Cells[riskHeadingRowNo, 2, riskHeadingRowNo, 20], excelDataStyle);
            foreach (var risk in stmisstatements)
            {
                excelDataStyle = viewStyle();
                int riskRowNo = misstatementWorksheet.Dimension.End.Row + 1;
                ApplyStylesToCellsRange(misstatementWorksheet.Cells[riskRowNo, 2, riskRowNo, 20], excelDataStyle);

                var ControlMergeCount = 0;
                var STMergeCount = 0;
                var RiskMergeCount = 0;
                int ControlRowNo = riskRowNo;
                int STRowNo = riskRowNo;
                misstatementWorksheet.Cells[riskRowNo, 2].Value = risk.riskId;
                misstatementWorksheet.Cells[riskRowNo, 3].Value = risk.rommDescription;
                misstatementWorksheet.Cells[riskRowNo, 4].Value = risk.fsLevelAssignedSectionDtos;
                misstatementWorksheet.Cells[riskRowNo, 5].Value = risk.engRiskAssertionsDtos;
                misstatementWorksheet.Cells[riskRowNo, 6].Value = risk.isRiskFraud;
                misstatementWorksheet.Cells[riskRowNo, 7].Value = risk.upWorkpaperPath;
                excelDataStyle = new ExcelDataStyle
                {
                    FontSize = 9,
                    FontName = ASMExcelConstants.FontName,
                    WrapText = true,
                    BorderStyle = ExcelBorderStyle.Thin,
                    BorderColor = ASMExcelConstants.HeaderCellBorderColor
                };
                if (risk.controlDetails == null || risk.controlDetails.Count == 0)
                    ApplyStylesToCellsRange(misstatementWorksheet.Cells[riskRowNo, 2, riskRowNo, 20], excelDataStyle);
                else
                {
                    foreach (var control in risk.controlDetails)
                    {

                        ApplyStylesToCellsRange(misstatementWorksheet.Cells[riskRowNo, 2, riskRowNo, 20], excelDataStyle);
                        ControlMergeCount = ControlMergeCount + 1;
                        misstatementWorksheet.Cells[ControlRowNo, 8].Value = control.controlId;
                        misstatementWorksheet.Cells[ControlRowNo, 9].Value = control.controlDescription;
                        misstatementWorksheet.Cells[ControlRowNo, 10].Value = control.controlOwner;
                        misstatementWorksheet.Cells[ControlRowNo, 11].Value = control.isAutomated;
                        misstatementWorksheet.Cells[ControlRowNo, 12].Value = control.frequency;
                        misstatementWorksheet.Cells[ControlRowNo, 13].Value = control.riskAssociated;
                        misstatementWorksheet.Cells[ControlRowNo, 14].Value = control.diConclusion;
                        misstatementWorksheet.Cells[ControlRowNo, 15].Value = control.diWorkpaperPath;
                        misstatementWorksheet.Cells[ControlRowNo, 16].Value = control.oeConclusion;
                        misstatementWorksheet.Cells[ControlRowNo, 17].Value = control.oeWorkpaperPath;
                        ApplyStylesToCellsRange(misstatementWorksheet.Cells[ControlRowNo, 2, ControlRowNo, 20], excelDataStyle);
                        ControlRowNo = ControlRowNo + 1;
                    }
                }
                if (risk.stDetails == null || risk.stDetails.Count == 0)
                    ApplyStylesToCellsRange(misstatementWorksheet.Cells[riskRowNo, 2, riskRowNo, 20], excelDataStyle);

                else
                {
                    foreach (var ST in risk.stDetails)
                    {
                        STMergeCount = STMergeCount + 1;
                        ApplyStylesToCellsRange(misstatementWorksheet.Cells[STRowNo, 20], excelDataStyle);
                        misstatementWorksheet.Cells[STRowNo, 18].Value = ST.procedure;
                        misstatementWorksheet.Cells[STRowNo, 19].Value = ST.stConclusion;
                        misstatementWorksheet.Cells[STRowNo, 20].Value = ST.stWorkpaperPath;
                        STRowNo += 1;

                    }
                }

                // Getting maximum count from St,Control, and Process this is for merging risk details with highest count
                var l = new List<int>() { ControlMergeCount, STMergeCount };
                RiskMergeCount = l.Max();
                if (RiskMergeCount > 1)
                {
                    if (risk.stDetails?.Count == 0)
                        MergeCommonCells(misstatementWorksheet, riskRowNo, RiskMergeCount, new List<int> { 18, 19, 20 });
                    if (risk.controlDetails.Count == 0)
                        MergeCommonCells(misstatementWorksheet, riskRowNo, RiskMergeCount, new List<int> { 8, 9, 10, 11, 12, 13, 14, 15, 16, 17 });

                    var columnsToMerge = new List<int> { 2, 3, 4, 5, 6, 7 };
                    MergeCommonCells(misstatementWorksheet, riskRowNo, RiskMergeCount, columnsToMerge);
                }

            }
            misstatementWorksheet.Cells.AutoFitColumns();
            misstatementWorksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
            SetColumnWidth(misstatementWorksheet, columnWidths);
        }

        private string headlineBasedType(int type)
        {
            var result = string.Empty;
            switch (type)
            {
                case 1:
                    result = ASMExcelConstants.ASMHeading2;
                    break;
                case 2:
                    result = ASMExcelConstants.ASMHeading3;
                    break;
                case 3:
                    result = ASMExcelConstants.ASMHeading4;
                    break;
            }
            return result;
        }

        private void setHeaderNames(ExcelWorksheet misstatementWorksheet, int riskHeadingRowNo, int type)
        {
            misstatementWorksheet.Cells[riskHeadingRowNo, 2].Value = ASMExcelConstants.Title;
            misstatementWorksheet.Cells[riskHeadingRowNo, 3].Value = ASMExcelConstants.RiskDescription;
            misstatementWorksheet.Cells[riskHeadingRowNo, 4].Value = ASMExcelConstants.AccountBalance;
            misstatementWorksheet.Cells[riskHeadingRowNo, 5].Value = ASMExcelConstants.Assertions;
            misstatementWorksheet.Cells[riskHeadingRowNo, 6].Value = ASMExcelConstants.Fraud;
            misstatementWorksheet.Cells[riskHeadingRowNo, 7].Value = ASMExcelConstants.UpWorkpaper;
            misstatementWorksheet.Cells[riskHeadingRowNo, 8].Value = ASMExcelConstants.ControlName;
            misstatementWorksheet.Cells[riskHeadingRowNo, 9].Value = ASMExcelConstants.ControlDescription;
            misstatementWorksheet.Cells[riskHeadingRowNo, 10].Value = ASMExcelConstants.ControlOwner;
            misstatementWorksheet.Cells[riskHeadingRowNo, 11].Value = ASMExcelConstants.Automated;
            misstatementWorksheet.Cells[riskHeadingRowNo, 12].Value = ASMExcelConstants.Frequency;
            misstatementWorksheet.Cells[riskHeadingRowNo, 13].Value = ASMExcelConstants.RiskAssociated;
            misstatementWorksheet.Cells[riskHeadingRowNo, 14].Value = ASMExcelConstants.DiConclusion;
            misstatementWorksheet.Cells[riskHeadingRowNo, 15].Value = ASMExcelConstants.DiWorkpaper;
            misstatementWorksheet.Cells[riskHeadingRowNo, 16].Value = ASMExcelConstants.OEConclusion;
            misstatementWorksheet.Cells[riskHeadingRowNo, 17].Value = ASMExcelConstants.OEWorkpaper;
            misstatementWorksheet.Cells[riskHeadingRowNo, 18].Value = ASMExcelConstants.STDescription;
            misstatementWorksheet.Cells[riskHeadingRowNo, 19].Value = ASMExcelConstants.STConclusion;
            misstatementWorksheet.Cells[riskHeadingRowNo, 20].Value = ASMExcelConstants.STWorkpaper;
        }

        private ExcelDataStyle viewStyle()
        {
            return new ExcelDataStyle
            {
                FontSize = 9,
                FontName = ASMExcelConstants.FontName,
                ExcelFillStylePattern = ExcelFillStyle.Solid,
                BorderStyle = ExcelBorderStyle.Thin,
                BorderColor = ASMExcelConstants.HeaderCellBorderColor,
                CellsBgColor = ASMExcelConstants.CellBgColor,
                WrapText = true,
                HorizontalAlignment = ExcelHorizontalAlignment.Center
            };
        }

        private ExcelDataStyle headerStyle()
        {
            return new ExcelDataStyle
            {
                FontBold = true,
                FontName = ASMExcelConstants.FontName,
                FontSize = 9,
                ExcelFillStylePattern = ExcelFillStyle.Solid,
                CellsBgColor = ASMExcelConstants.HeaderCellBgColor,
                CellsFontColor = ASMExcelConstants.HeaderCellFontColor,
                WrapText = true,
                HorizontalAlignment = ExcelHorizontalAlignment.Center,
                BorderStyle = ExcelBorderStyle.Thin,
                BorderColor = ASMExcelConstants.HeaderCellBorderColor
            };
        }

        private void setControlWorksheetData(ExcelWorksheet controlWorksheet, List<DesignAndOperativeTestingDetails> diControls)
        {
            ExcelDataStyle excelDataStyle = new ExcelDataStyle();
            Dictionary<int, double> columnWidths = new Dictionary<int, double>()
                        {
                             {1,4 },
                             {2,15.9 },
                             {3,44.89 },
                             {4,18.22 },
                             {5,17.22 },
                             {6,11.89 },
                             {7,20 },
                             {8,18.9 },
                             {9,40 },
                             {10,18.5 },
                             {11,14.8 },
                             {12,23.8 },
                             {13, 23.4},
                             {14,18.6 },
                             {15, 18.9},
                             {16, 25.7},
                             {17, 14.1},
                        };
            controlWorksheet.Cells[4, 2].Value = ASMExcelConstants.ASMHeading1;
            excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = ASMExcelConstants.FontName, FontSize = 10 };
            ApplyStylesToCellsRange(controlWorksheet.Cells[4, 2, 5, 2], excelDataStyle);
            excelDataStyle = new ExcelDataStyle { FontBold = true, FontName = ASMExcelConstants.FontName, FontSize = 9 };
            ApplyStylesToCellsRange(controlWorksheet.Cells[4, 2, 5, 2], excelDataStyle);
            int riskHeadingRowNo = controlWorksheet.Dimension.End.Row + 1;
            controlWorksheet.Cells[riskHeadingRowNo, 2].Value = ASMExcelConstants.Title;
            controlWorksheet.Cells[riskHeadingRowNo, 3].Value = ASMExcelConstants.RiskDescription;
            controlWorksheet.Cells[riskHeadingRowNo, 4].Value = ASMExcelConstants.AccountBalance;
            controlWorksheet.Cells[riskHeadingRowNo, 5].Value = ASMExcelConstants.Assertions;
            controlWorksheet.Cells[riskHeadingRowNo, 6].Value = ASMExcelConstants.Fraud;
            controlWorksheet.Cells[riskHeadingRowNo, 7].Value = ASMExcelConstants.UpWorkpaper;
            controlWorksheet.Cells[riskHeadingRowNo, 8].Value = ASMExcelConstants.ControlName;
            controlWorksheet.Cells[riskHeadingRowNo, 9].Value = ASMExcelConstants.ControlDescription;
            controlWorksheet.Cells[riskHeadingRowNo, 10].Value = ASMExcelConstants.ControlOwner;
            controlWorksheet.Cells[riskHeadingRowNo, 11].Value = ASMExcelConstants.Automated;
            controlWorksheet.Cells[riskHeadingRowNo, 12].Value = ASMExcelConstants.Frequency;
            controlWorksheet.Cells[riskHeadingRowNo, 13].Value = ASMExcelConstants.RiskAssociated;
            controlWorksheet.Cells[riskHeadingRowNo, 14].Value = ASMExcelConstants.DiConclusion;
            controlWorksheet.Cells[riskHeadingRowNo, 15].Value = ASMExcelConstants.DiWorkpaper;
            controlWorksheet.Cells[riskHeadingRowNo, 16].Value = ASMExcelConstants.OEConclusion;
            controlWorksheet.Cells[riskHeadingRowNo, 17].Value = ASMExcelConstants.OEWorkpaper;
            excelDataStyle = headerStyle();
            ApplyStylesToCellsRange(controlWorksheet.Cells[riskHeadingRowNo, 2, riskHeadingRowNo, 17], excelDataStyle);
            foreach (var item in diControls)
            {
                excelDataStyle = viewStyle();
                int riskRowNo = controlWorksheet.Dimension.End.Row + 1;
                ApplyStylesToCellsRange(controlWorksheet.Cells[riskRowNo, 2, riskRowNo, 17], excelDataStyle);
                var ControlMergeCount = 0;
                int ControlRowNo = riskRowNo;

                controlWorksheet.Cells[riskRowNo, 2].Value = item.riskId;
                controlWorksheet.Cells[riskRowNo, 3].Value = item.riskDescription;
                controlWorksheet.Cells[riskRowNo, 4].Value = item.fsLevelAssignedSectionDtos;
                controlWorksheet.Cells[riskRowNo, 5].Value = item.engRiskAssertionsDtos;
                controlWorksheet.Cells[riskRowNo, 6].Value = item.isRiskFraud;
                controlWorksheet.Cells[riskRowNo, 7].Value = item.upWorkpaperPath;
                if (item.controlDetails == null || item.controlDetails.Count == 0)
                    ApplyStylesToCellsRange(controlWorksheet.Cells[riskRowNo, 2, riskRowNo, 17], excelDataStyle);
                else
                {
                    foreach (var control in item.controlDetails)
                    {
                        ApplyStylesToCellsRange(controlWorksheet.Cells[riskRowNo, 2, riskRowNo, 17], excelDataStyle);
                        ControlMergeCount = ControlMergeCount + 1;
                        controlWorksheet.Cells[ControlRowNo, 8].Value = control.controlId;
                        controlWorksheet.Cells[ControlRowNo, 9].Value = control.controlDescription;
                        controlWorksheet.Cells[ControlRowNo, 10].Value = control.controlOwner;
                        controlWorksheet.Cells[ControlRowNo, 11].Value = control.isAutomated;
                        controlWorksheet.Cells[ControlRowNo, 12].Value = control.frequency;
                        controlWorksheet.Cells[ControlRowNo, 13].Value = control.riskAssociated;
                        controlWorksheet.Cells[ControlRowNo, 14].Value = control.diConclusion;
                        controlWorksheet.Cells[ControlRowNo, 15].Value = control.diWorkpaperPath;
                        controlWorksheet.Cells[ControlRowNo, 16].Value = control.oeConclusion;
                        controlWorksheet.Cells[ControlRowNo, 17].Value = control.oeWorkpaperPath;
                        ApplyStylesToCellsRange(controlWorksheet.Cells[ControlRowNo, 2, ControlRowNo, 17], excelDataStyle);
                        ControlRowNo = ControlRowNo + 1;
                    }
                    
                }
                var columnsToMerge = new List<int> { 2, 3, 4, 5, 6, 7 };
                MergeCommonCells(controlWorksheet, riskRowNo, ControlMergeCount, columnsToMerge);
            }

            controlWorksheet.Cells.AutoFitColumns();
            controlWorksheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
            SetColumnWidth(controlWorksheet, columnWidths);
        }

        private void MergeCommonCells(ExcelWorksheet worksheet, int rowNo, int mergeCount, List<int> columnsToMerge)
        {
            columnsToMerge.ForEach(col => MergeRowsAndColumns(worksheet, rowNo, col, rowNo + mergeCount - 1, col));
        }
    }
}

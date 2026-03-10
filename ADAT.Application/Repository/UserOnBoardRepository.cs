using ADATAuditProcessApp.Mapper;
using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Repository.Definitions;
using System.Linq;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helpers;
using Newtonsoft.Json;
using OfficeOpenXml;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using SampleProjectAPI.Models;
using System;
using Microsoft.SharePoint.News.DataModel;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Collections.Generic;
using System.IO;
using Microsoft.IdentityModel.Tokens;
using Azure.Core;
using ExcelDataReader;
using ADATAuditProcessApp.Helper.Interface;

using PnP.Core.Services;

using Azure;
using AngleSharp.Io;
using ADAT.Domain.DBModels;
using ADAT.Application.APIModels;
using Microsoft.Extensions.Options;
using ADAT.Application.Helper;
using Microsoft.SharePoint.Internal;
using static ADAT.Application.Helper.ToastMessagesConstants;
using ADAT.Application.APIModels.UserOnboarding;
using Spire.Xls;
using ADAT.Application.Helper.Interface;
using Microsoft.AspNetCore.Http;
using DocumentFormat.OpenXml.Packaging;


namespace ADATAuditProcessApp.Repository
{
    public class UserOnBoardRepository : IUserOnBoardRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly ICommonService _commonService;
        private readonly AppSettings _appSettings;
        public SharePointHelper sharePointHelper;
        private readonly ICommonRepository _commonRepository;
        private readonly IExcelHelper _excelHelper;

        public UserOnBoardRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, ICommonService commonService, IOptions<AppSettings> appSettings, ICommonRepository commonRepository , IExcelHelper excelHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _commonService = commonService;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            _commonService = commonService;
            _appSettings = appSettings.Value;
            sharePointHelper = new SharePointHelper(_aPIErrorHelper, _appSettings);
            _commonRepository = commonRepository;
            _excelHelper = excelHelper;
        }

        #region User Onboarding - Get
        public APIResponseDTO<List<UserPrivilege>> GetApprovalPartnersForClient(int auditFirmDetailsId)
        {
            var response = new APIResponseDTO<List<UserPrivilege>>();

            try
            {

                if (auditFirmDetailsId <= 0)
                    return _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, MessageConstant.InvalidAuditFirmDetailsId);


                var usersFromUserPrivilege = _adatDBContext.UserPrivileges.Where(x => x.RequestId == auditFirmDetailsId
                                             && (x.PrivilegeId == CreateUserRequestApprovalBulkConstants.FirmAdmin || x.PrivilegeId == AdminIdConstants.ClientEngagementAdmin)
                                             // && x.RequestType.ToLower() == CreateUserRequestApprovalBulkConstants.AF.ToLower()
                                             //  && (x.DesignationId == Designation.Partner || x.DesignationId == Designation.Managing_partner)
                                             && x.UserStatusId == User_status.Active).ToList();

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = usersFromUserPrivilege;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<UserDetailDto>> GetUserDetails()
        {
            var response = new APIResponseDTO<List<UserDetailDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = AutoMapping.Mapper.Map<List<UserDetailDto>>(_adatDBContext.UserDetails.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public UserPrivilegesDto GetUserDetailsByUserMailId(string userMailId, int FirmDetailsId)
        {
            try
            {
                UserPrivilegesDto userDetails = new UserPrivilegesDto();

                if (!string.IsNullOrEmpty(userMailId))
                {
                    var userPriviliegeDetail = _adatDBContext.UserPrivileges.FirstOrDefault(p => p.RequestId == FirmDetailsId && p.UserId == userMailId);
                    userDetails = AutoMapping.Mapper.Map<UserPrivilegesDto>(userPriviliegeDetail);
                }
                return userDetails;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public APIResponseDTO<SentAndReceivedUserDeatilsDto> GetRequestSentAndReceivedUserDetails(string userMailId)
        {
            var response = new APIResponseDTO<SentAndReceivedUserDeatilsDto>();
            try
            {
                SentAndReceivedUserDeatilsDto sentAndReceivedUserDeatilsDto = new SentAndReceivedUserDeatilsDto();
                sentAndReceivedUserDeatilsDto.RequestSentUserDetails = new List<UserDetailDto>();
                sentAndReceivedUserDeatilsDto.RequestReceivedUserDetails = new List<UserDetailDto>();
                var firmUserReq = _adatDBContext.FirmUserRequests.Where(x => x.CreatedUserId == userMailId).ToList();
                List<UserDetail> userDetails = new List<UserDetail>();
                foreach (var user in firmUserReq)
                    userDetails.Add(_adatDBContext.UserDetails.Where(x => x.UserMailId == user.UserMailId).FirstOrDefault());

                sentAndReceivedUserDeatilsDto.RequestSentUserDetails.AddRange(AutoMapping.Mapper.Map<List<UserDetailDto>>(userDetails));
                var firmUserReqApprover = _adatDBContext.FirmUserRequests.Where(x => x.LastApprovalUserId == userMailId).ToList();
                List<UserDetail> ApproveruserDetails = new List<UserDetail>();
                foreach (var user in firmUserReqApprover)
                    ApproveruserDetails.Add(_adatDBContext.UserDetails.Where(x => x.UserMailId == user.UserMailId).FirstOrDefault());

                sentAndReceivedUserDeatilsDto.RequestReceivedUserDetails.AddRange(AutoMapping.Mapper.Map<List<UserDetailDto>>(ApproveruserDetails));
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = sentAndReceivedUserDeatilsDto;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;
        }

        public APIResponseDTO<List<ApproverDetails>> GetUserApproverDetails(int firmId)
        {
            var response = new APIResponseDTO<List<ApproverDetails>>();
            try
            {
                // Fetch user approver details based on privileges and firmId
                var userPrivileges = _adatDBContext.UserPrivileges.Where(x => x.RequestId == firmId && x.UserStatusId == User_status.Active
                              && (x.PrivilegeId == CreateUserRequestApprovalBulkConstants.FirmAdmin || x.PrivilegeId == AdminIdConstants.ClientEngagementAdmin ||
                              x.PrivilegeId == AdminIdConstants.AuditFirmUserAdmin)).ToList();

                List<ApproverDetails> userApproverDetails = new List<ApproverDetails>();

                if (userPrivileges.Any())
                {
                    userApproverDetails = userPrivileges.Select(x => new ApproverDetails
                    {
                        Id = x.Id,
                        UserId = x.UserId, 
                        UserName = x.UserName, 
                    }).ToList();

                }

                
                // Frame success response
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = userApproverDetails;
            }
            catch (Exception ex)
            {
                // Log error and frame error response
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public List<UserPersonaMenuMappingBaseDto> GetUserPersonaMenuMappingDto(string EmailId)
        {
            int privilegeIndex = 0, menuIndex = 0, subMenuIndex = 0;

            List<UserPersonaMenuMappingBaseDto> userPersonaMenuMappingBaseDtos = new List<UserPersonaMenuMappingBaseDto>();

            try
            {

                var userDetails = _adatDBContext.UserPrivileges.Where(p => p.UserId.ToLower() == EmailId.ToLower()).ToList().FirstOrDefault();

                if (userDetails != null)
                {

                    var userMenus = _adatDBContext.UserPersonaMenuMappings.Where(p => p.PrivilegeId == Convert.ToInt32(userDetails.PrivilegeId)).ToList();

                    foreach (UserPersonaMenuMapping userPersonaMenuMapping in userMenus)
                    {
                        if (userPersonaMenuMappingBaseDtos.Count() > 0)
                        {
                            if (userPersonaMenuMappingBaseDtos.Where(p => p.PrivilegeId == userPersonaMenuMapping.PrivilegeId).ToList().Count() > 0)
                            {

                                privilegeIndex = userPersonaMenuMappingBaseDtos.FindLastIndex(p => p.PrivilegeId == userPersonaMenuMapping.PrivilegeId);


                                if (userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto != null)
                                {
                                    if (userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto.Where(p => p.Id == userPersonaMenuMapping.TopNavigationMenuId).ToList().Count() > 0)
                                    {
                                        menuIndex = userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto.FindLastIndex(p => p.Id == userPersonaMenuMapping.TopNavigationMenuId);

                                        if (userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto[menuIndex].TopNavigationSubMenuItemDtos != null)
                                        {
                                            if ((!(userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto[menuIndex].TopNavigationSubMenuItemDtos.Where(p => p.Id == userPersonaMenuMapping.TopNavigationSubMenuId).ToList().Count() > 0)))
                                            {
                                                userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto[menuIndex].TopNavigationSubMenuItemDtos.Add(AutoMapping.Mapper.Map<TopNavigationSubMenuItemDto>(_adatDBContext.TopNavigationSubMenuItems.Where(p => p.Id == userPersonaMenuMapping.TopNavigationSubMenuId).ToList().FirstOrDefault()));

                                            }

                                        }
                                        else
                                        {
                                            userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto[menuIndex].TopNavigationSubMenuItemDtos = new List<TopNavigationSubMenuItemDto>();
                                            userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto[menuIndex].TopNavigationSubMenuItemDtos.Add(AutoMapping.Mapper.Map<TopNavigationSubMenuItemDto>(_adatDBContext.TopNavigationSubMenuItems.Where(p => p.Id == userPersonaMenuMapping.TopNavigationSubMenuId).ToList().FirstOrDefault()));

                                        }
                                    }
                                    else
                                    {
                                        userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto.Add(AutoMapping.Mapper.Map<TopNavigationMenuItemDto>(_adatDBContext.TopNavigationMenuItems.Where(p => p.Id == userPersonaMenuMapping.TopNavigationMenuId).ToList().FirstOrDefault()));

                                    }
                                }
                                else
                                {
                                    userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto = new List<TopNavigationMenuItemDto>();
                                    userPersonaMenuMappingBaseDtos[privilegeIndex].TopNavigationMenuDto.Add(AutoMapping.Mapper.Map<TopNavigationMenuItemDto>(_adatDBContext.TopNavigationMenuItems.Where(p => p.Id == userPersonaMenuMapping.TopNavigationMenuId).ToList().FirstOrDefault()));
                                }
                            }
                        }
                        else
                        {
                            UserPersonaMenuMappingBaseDto userPersonaMenuMappingBaseDto = new UserPersonaMenuMappingBaseDto();
                            userPersonaMenuMappingBaseDto.PrivilegeId = userPersonaMenuMapping.PrivilegeId;
                            userPersonaMenuMappingBaseDto.TopNavigationMenuDto = new List<TopNavigationMenuItemDto>();
                            userPersonaMenuMappingBaseDto.TopNavigationMenuDto.Add(AutoMapping.Mapper.Map<TopNavigationMenuItemDto>(_adatDBContext.TopNavigationMenuItems.Where(p => p.Id == userPersonaMenuMapping.TopNavigationMenuId).ToList().FirstOrDefault()));
                            userPersonaMenuMappingBaseDto.TopNavigationMenuDto[0].TopNavigationSubMenuItemDtos = new List<TopNavigationSubMenuItemDto>();
                            userPersonaMenuMappingBaseDto.TopNavigationMenuDto[0].TopNavigationSubMenuItemDtos.Add(AutoMapping.Mapper.Map<TopNavigationSubMenuItemDto>(_adatDBContext.TopNavigationSubMenuItems.Where(p => p.Id == userPersonaMenuMapping.TopNavigationSubMenuId).ToList().FirstOrDefault()));
                            userPersonaMenuMappingBaseDtos.Add(userPersonaMenuMappingBaseDto);
                        }
                        
                    }

                }

                return userPersonaMenuMappingBaseDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        public APIResponseDTO<List<AdatdesignationPrivilege>> GetPrivilegesFromDesignation(int designationId)
        {
            var response = new APIResponseDTO<List<AdatdesignationPrivilege>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = _adatDBContext.AdatdesignationPrivileges.Where(x => x.DesignationId == designationId).ToList();
                var privileges = _adatDBContext.AdatdesignationPrivileges.Where(x => x.DesignationId == designationId).ToList();
                foreach (var privilege in privileges)
                {
                    privilege.Privilege = _adatDBContext.MasterPrivileges.FirstOrDefault(x => x.Id == privilege.PrivilegeId);
                    privilege.Designation = _adatDBContext.MasterDesignations.FirstOrDefault(x => x.Id == privilege.DesignationId);
                }
                response.Result = privileges;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<List<UserPrivilegesDto>> GetUserDetailsByAuditFirmDetailsId(int AuditFirmDetailsId)
        {
            var response = new APIResponseDTO<List<UserPrivilegesDto>>();
            try
            {
                List<UserPrivilegesDto> userDetailDtos = new List<UserPrivilegesDto>();
                if (AuditFirmDetailsId != 0)
                {
                    var userPriviligeDetails = _adatDBContext.UserPrivileges.Where(x => x.RequestId == AuditFirmDetailsId 
                                               && x.UserStatusId !=User_status.Offboarded && x.UserStatusId != User_status.Inactive)
                                              .ToList();

                    if(userPriviligeDetails != null)
                    userDetailDtos = AutoMapping.Mapper.Map<List<UserPrivilegesDto>>(userPriviligeDetails);

                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = userDetailDtos;

                }
                else
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, MessageConstant.InvalidAuditFirmDetailsId);
                    return response;
                }
              
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;
        }


        public APIResponseDTO<List<UserPrivilegesDto>> GetUserDetailsByAuditFirmDetailsIdandPackDetails(int AuditFirmDetailsId, int PackId)
        {
            var response = new APIResponseDTO<List<UserPrivilegesDto>>();
            try
            {
                List<UserPrivilegesDto> userDetailDtos = new List<UserPrivilegesDto>();
                List<int> planA = new List<int>() { 16, 17, 18, 19, 20, 21, 22, 23 };
                if (AuditFirmDetailsId != 0)
                {
                    if (planA.Contains(PackId))
                        userDetailDtos = AutoMapping.Mapper.Map<List<UserPrivilegesDto>>(_adatDBContext.UserPrivileges.ToList().Where(p => p.RequestId != null && p.RequestId == AuditFirmDetailsId && p.UserStatusId == User_status.Active && p.ServiceId == 1));

                    else
                        userDetailDtos = AutoMapping.Mapper.Map<List<UserPrivilegesDto>>(_adatDBContext.UserPrivileges.ToList().Where(p => p.RequestId != null && p.RequestId == AuditFirmDetailsId && p.UserStatusId == User_status.Active));
                }

                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = userDetailDtos;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        #endregion

        #region User Onboarding - Validation
        
        public APIResponseDTO<IsValidUserRequest> IsvalidExcelForCreateUserRequestBulk(IFormFile file, int firmId)
        {
            var response = new APIResponseDTO<IsValidUserRequest>();
            try
            {
                response = ExcelValidationForCreateUserRequestBulk(file, firmId);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }

            return response;
        }


        
        APIResponseDTO<IsValidUserRequest> ExcelValidationForCreateUserRequestBulk(IFormFile file, int firmId)
        {
            var response = new APIResponseDTO<IsValidUserRequest>();
            List<ErrorDetail> allErrors = new List<ErrorDetail>();
            List<UserRequestExcel> userRequestExcels = new List<UserRequestExcel>();
            try
            {
                IsValidUserRequest isValidUserRequest = new();
                ExcelPackage package = null;
                ExcelWorksheet worksheet = null;
                int row = 0;

                if (_excelHelper.IsExcelEmptyifNotGetSpreadSheet(file, out row))
                {
                    // Scenario A: Check if the worksheet exists (empty work sheet)
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, MessageConstant.MissingWorksheet);
                    return response;
                }               
                if (row <= 1)  //Scenario B:Validate if the worksheet has data(only has headers)
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, MessageConstant.ExcelFileEmptyOrNoData);
                    return response;
                }


                // Validate headers Format
                string[] expectedHeaders = { "Username", "User Mail Id", "PhoneNo", "UserType", "Designation", "Privilege", "Initials", "Service" };
                allErrors = _excelHelper.IsExcelHeaderCorrectFormat(file, expectedHeaders);

                if (allErrors.Any()) //headers not in correct Format show InvalidHeaderFormat
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, MessageConstant.InvalidHeaderFormat);
                    response.ErrorMessages = allErrors;
                    return response;
                }

                _excelHelper.ExcelColumnValidation(file, allErrors, userRequestExcels);
                if (userRequestExcels.Count == 0)
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, MessageConstant.NoDataInExcelMessage);
                    return response;
                }

                int limit = GetConsumptionlimit(firmId, userRequestExcels);

                if (limit == Consumptionlimit.NoServiceLimitFound)
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, MessageConstant.NoServiceLimitFoundForFirmId);
                else if (limit == Consumptionlimit.limitexceeded)
                {
                    // Consumption limit exceeded for the ADAT plan
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.IsvalidExcelForCreateUserRequestBulk.UOB_IsUserReq_Conlim_exc_Fail, null);
                    response.ResponseHeaderMessage = response.ResponseHeaderMessage.Replace(EngagementPlaceHolders.ExceedPlan, PlansConstants.ADAT);
                    return response;
                }
                else // Consumption limits are within bounds for ADAT plan
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.IsvalidExcelForCreateUserRequestBulk.UserReqBulkExcel_Suc, null);

                #region Excel Column Duplicate Validation

                // Fetch email , initial and phone data from the database
                var previlagesData = _adatDBContext.UserPrivileges.Where(x => x.RequestId == firmId && (x.UserStatusId == User_status.Active || x.UserStatusId == User_status.Mark_for_Changes || x.UserStatusId == User_status.Mark_for_Offboarding))
                    .Select(x => new { x.UserId, x.PhoneNo, x.UserInitials }).ToList();

                var userRequestsData = _adatDBContext.UserRequests.Where(x => x.FirmDetailsId == firmId && (x.ApprovalStatusId == Constants.Pending || x.ApprovalStatusId == Approval_Status.SentBack))
                    .Select(x => new { x.UserMailId, x.PhoneNo, x.UserInitials }).ToList();

                var previlagesEmailSet = new HashSet<string>(previlagesData.Select(x => x.UserId));
                var userRequestEmailSet = new HashSet<string>(userRequestsData.Select(x => x.UserMailId));
                EmailColumValidationExcelAndDB(file, allErrors, previlagesEmailSet, userRequestEmailSet);

                var previlagesPhoneSet = new HashSet<string>(previlagesData.Select(x => x.PhoneNo));
                var userRequestPhoneSet = new HashSet<string>(userRequestsData.Select(x => x.PhoneNo));
                PhoneColumValidationExcelAndDB(file, allErrors, previlagesPhoneSet, userRequestPhoneSet);

                var previlagesInitialsSet = new HashSet<string>(previlagesData.Select(x => x.UserInitials));
                var userRequestInitialsSet = new HashSet<string>(userRequestsData.Select(x => x.UserInitials));
                InitialColumValidationExcelAndDB(file, allErrors, previlagesInitialsSet, userRequestInitialsSet);
                #endregion


                isValidUserRequest.UserRequestExcel = userRequestExcels;
                response.Result = isValidUserRequest;
                response.ErrorMessages = allErrors;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        private void EmailColumValidationExcelAndDB(IFormFile file, List<ErrorDetail> _errorDetails, HashSet<string> previlagesEmailSet , HashSet<string> userRequestEmailSet) 
        {
            bool IsExistsDuplicateEmailInExcel = false;
            
            try
            {
                // Check Duplicate Values for Email
                
                var Emailduplicates = _excelHelper.ExcelColumnDuplicateValidation(file, "B");
                if (Emailduplicates.ExcelDuplicateColumn != null && Emailduplicates.ExcelDuplicateColumn.Count() > 0)
                {
                    IsExistsDuplicateEmailInExcel = true;
                    foreach (var cell in Emailduplicates.ExcelDuplicateColumn)
                    {
                        _errorDetails.Add(new ErrorDetail
                        {
                            RowNo = cell.RowNo,
                            CellAddress = cell.CellAddress,
                            FieldName = ExcelConstants.EmailFieldName,
                            FieldValue = cell.FieldValue,
                            Discrepancy = ExcelDiscrepancy.DuplicateEmailinExcel
                        });
                    }
                }

                //// Check duplicate emails in DB
                var previlageduplicateEmail = Emailduplicates.ExcelFields.Where(x => previlagesEmailSet.Contains(x.FieldValue)).ToList();
                var userrequestduplicateEmail = Emailduplicates.ExcelFields.Where(x => userRequestEmailSet.Contains(x.FieldValue)).ToList();

                // Add errors for duplicate emails
                if (previlageduplicateEmail.Any())
                {
                    _errorDetails.AddRange(previlageduplicateEmail.Select(cell => new ErrorDetail
                    {
                        RowNo = cell.RowNo,
                        CellAddress = cell.CellAddress,
                        FieldName = ExcelConstants.EmailFieldName,
                        FieldValue = cell.FieldValue,
                        Discrepancy = ExcelDiscrepancy.DuplicateEmailinDB
                    }));
                }

                if (userrequestduplicateEmail.Any())
                {
                    _errorDetails.AddRange(userrequestduplicateEmail.Select(cell => new ErrorDetail
                    {
                        RowNo = cell.RowNo,
                        CellAddress = cell.CellAddress,
                        FieldName = ExcelConstants.EmailFieldName,
                        FieldValue = cell.FieldValue,
                        Discrepancy = ExcelDiscrepancy.DuplicateEmailinUserreq
                    }));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
           
        }

        private void PhoneColumValidationExcelAndDB(IFormFile file, List<ErrorDetail> _errorDetails ,  HashSet<string> previlagesPhoneSet, HashSet<string> userRequestPhoneSet)
        {

           
            bool IsExistsDuplicatephoneInExcel = false;
            try
            {
                // Check duplicate  phone numbers excel
              
                var phoneDuplicates = _excelHelper.ExcelColumnDuplicateValidation(file, "C");
                if (phoneDuplicates.ExcelDuplicateColumn.Any())
                {
                    IsExistsDuplicatephoneInExcel = true;
                    _errorDetails.AddRange(phoneDuplicates.ExcelDuplicateColumn.Select(cell => new ErrorDetail
                    {
                        RowNo = cell.RowNo,
                        CellAddress = cell.CellAddress,
                        FieldName = ExcelConstants.PhoneFieldName,
                        FieldValue = cell.FieldValue,
                        Discrepancy = ExcelDiscrepancy.DuplicatePhoneinExcel
                    }));
                }

                // Check duplicate phone numbers in the database
                var previlageduplicatePhone = phoneDuplicates.ExcelFields.Where(x => previlagesPhoneSet.Contains(x.FieldValue)).ToList();
                var userrequestduplicatePhone = phoneDuplicates.ExcelFields.Where(x => userRequestPhoneSet.Contains(x.FieldValue)).ToList();

                // Add errors for duplicate phone numbers
                if (previlageduplicatePhone.Any())
                {
                    _errorDetails.AddRange(previlageduplicatePhone.Select(cell => new ErrorDetail
                    {
                        RowNo = cell.RowNo,
                        CellAddress = cell.CellAddress,
                        FieldName = ExcelConstants.PhoneFieldName,
                        FieldValue = cell.FieldValue,
                        Discrepancy = ExcelDiscrepancy.DuplicatePhoneinDB
                    }));
                }
                if (userrequestduplicatePhone.Any())
                {
                    _errorDetails.AddRange(userrequestduplicatePhone.Select(cell => new ErrorDetail
                    {
                        RowNo = cell.RowNo,
                        CellAddress = cell.CellAddress,
                        FieldName = ExcelConstants.PhoneFieldName,
                        FieldValue = cell.FieldValue,
                       Discrepancy = ExcelDiscrepancy.DuplicatePhoneinUserreq
                    }));
                }

            }
            catch (Exception ex)
            {
                throw;
            }
           
        }

        private void InitialColumValidationExcelAndDB(IFormFile file, List<ErrorDetail> _errorDetails, HashSet<string> previlagesInitialsSet, HashSet<string> userRequestInitialsSet)
        {

            try
            {
                // Check Duplicate Values for initials
                var initialsduplicates = _excelHelper.ExcelColumnDuplicateValidation(file, "G");
                if (initialsduplicates.ExcelDuplicateColumn.Any())
                {
                    _errorDetails.AddRange(initialsduplicates.ExcelDuplicateColumn.Select(cell => new ErrorDetail
                    {
                        RowNo = cell.RowNo,
                        CellAddress = cell.CellAddress,
                        FieldName = ExcelConstants.InitialFieldName,
                        FieldValue = cell.FieldValue,
                        Discrepancy = ExcelDiscrepancy.DuplicateInitialinExcel
                    }));
                }

                // Check duplicate initials in the database
                var previlageduplicateInitial = initialsduplicates.ExcelFields.Where(x => previlagesInitialsSet.Contains(x.FieldValue)).ToList();
                var userrequestduplicateInitial = initialsduplicates.ExcelFields.Where(x => userRequestInitialsSet.Contains(x.FieldValue)).ToList();

                // Add errors for duplicate initials
                if (previlageduplicateInitial.Any())
                {
                    _errorDetails.AddRange(previlageduplicateInitial.Select(cell => new ErrorDetail
                    {
                        RowNo = cell.RowNo,
                        CellAddress = cell.CellAddress,
                        FieldName = ExcelConstants.InitialFieldName,
                        FieldValue = cell.FieldValue,
                        Discrepancy = ExcelDiscrepancy.DuplicateInitialinDB
                    }));
                }
                if (userrequestduplicateInitial.Any())
                {
                    _errorDetails.AddRange(userrequestduplicateInitial.Select(cell => new ErrorDetail
                    {
                        RowNo = cell.RowNo,
                        CellAddress = cell.CellAddress,
                        FieldName = ExcelConstants.InitialFieldName,
                        FieldValue = cell.FieldValue,
                        Discrepancy = ExcelDiscrepancy.DuplicateInitialinUserreq
                    }));
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private int GetConsumptionlimit(int firmId , List<UserRequestExcel> userRequestExcels)
        {
            try
            {
                var serviceLimits = _adatDBContext.AuditFirmServices.FirstOrDefault
                                   (x => x.AuditFirmDetailsId == firmId && x.MasterServiceId == FirmMasterService.ADAT);

                if (serviceLimits != null)
                {
                    int subscriptionLimit = serviceLimits.UserSubscriptionLimit.HasValue ? serviceLimits.UserSubscriptionLimit.Value : 0;
                    int consumedLimit = serviceLimits.ConsumedLimit.HasValue ? serviceLimits.ConsumedLimit.Value : 0;
                    int blockedLimit = serviceLimits.BlockedLimit.HasValue ? serviceLimits.BlockedLimit.Value : 0;

                    int remainingLimit = subscriptionLimit - (consumedLimit + blockedLimit);

                    if (remainingLimit <= 0 || remainingLimit < userRequestExcels.Count)
                    {
                        // Consumption limit exceeded for the ADAT plan
                        return Consumptionlimit.limitexceeded;
                    }
                    else
                        // Consumption limits are within bounds for ADAT plan
                        return Consumptionlimit.limitswithinbounds;
                }
                else
                    return Consumptionlimit.NoServiceLimitFound;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public dynamic GetSlicedSegmentsByCount(List<dynamic> item, int count)
        {
            try
            {
                var subArrays = Enumerable.Range(0, item.Count() / count)
                              .Select(i => item.Skip(i * count).Take(count).ToArray());
                return subArrays;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<List<AdminUsers>> GetApproverForUserOnboarding(int FirmID)
        {
            var response = new APIResponseDTO<List<AdminUsers>>();
            try
            {
                List<AdminUsers> adminUsers = new List<AdminUsers>();
 
                var usersWithAdminPrivilege = _adatDBContext.UserPrivileges.Where(p => p.RequestId == FirmID && 
                                               (p.PrivilegeId == AdminIdConstants.FirmAdminId
                                               || p.PrivilegeId == AdminIdConstants.AuditFirmUserAdmin 
                                               || p.PrivilegeId == AdminIdConstants.ClientEngagementAdmin) 
                                               && p.UserStatusId == User_status.Active)
                                               .ToList();
                if (usersWithAdminPrivilege != null && usersWithAdminPrivilege.Count > 0)
                {
                    foreach (var user in usersWithAdminPrivilege)
                    {
                        AdminUsers adminUser = new AdminUsers();
                        adminUser.UserId = user.UserId;
                        adminUser.UserName = user.UserName;
                        adminUsers.Add(adminUser);
                    }
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = adminUsers;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<UserRequestWorkListDto>> GetUserRequestWorklistByRequestId(string RequestId)
        {
            var response = new APIResponseDTO<List<UserRequestWorkListDto>>();
            try
            {
                if (!string.IsNullOrEmpty(RequestId))
                {
                    List<UserRequestWorkListDto> userRequestWorkListDtos = AutoMapping.Mapper.Map<List<UserRequestWorkListDto>>(_adatDBContext.UserRequestWorkLists.ToList().Where(prop => prop.RequestId.ToLower() == RequestId.ToLower()).ToList());
                    if (userRequestWorkListDtos != null && userRequestWorkListDtos.Count() > 0)
                    {
                        userRequestWorkListDtos.ForEach(prop =>
                        {
                            prop.userRequests = new List<UserRequestDto>();
                            prop.userRequests = AutoMapping.Mapper.Map<List<UserRequestDto>>(_adatDBContext.UserRequests.Where(p => p.ParentRequestId.ToLower() == prop.RequestId.ToLower()).ToList());
                            if (prop.userRequests != null)
                            {
                                var MasterServiceInfo = _adatDBContext.MasterServices.ToList();
                                var MasterPrivilegeInfo = _adatDBContext.MasterPrivileges.ToList();
                                var MasterDesignationInfo = _adatDBContext.MasterDesignations.ToList();
                                var MasterUserType = _adatDBContext.MasterUserTypes.ToList();
                                prop.userRequests.ForEach(p =>
                                {
                                    List<MasterPrivilege> masterPrivileges = MasterPrivilegeInfo.Where(o => o.Id == p.PrivilegeId).ToList();
                                    List<MasterDesignation> masterDesignations = MasterDesignationInfo.Where(o => o.Id == p.DesignationId).ToList();
                                    List<MasterUserType> masterUserTypes = MasterUserType.Where(o => o.Id == p.UserTypeId).ToList();
                                    p.PrivilegeName = masterPrivileges != null ? masterPrivileges.FirstOrDefault().Adatprivileges : string.Empty;
                                    p.DesignationName = masterDesignations != null ? masterDesignations.FirstOrDefault().Designation : string.Empty;
                                    p.UserTypeName = masterUserTypes != null ? masterUserTypes.FirstOrDefault().Type : string.Empty;
                                    p.serviceName = MasterServiceInfo.Where(x => x.Id == p.serviceId).Select(x => x.ServiceName).FirstOrDefault();
                                });
                            }
                            if (prop.userRequests != null && prop.userRequests.Count() > 0)
                            {
                                prop.userRequests.ForEach(o =>
                                {
                                    o.UserRequestApprovals = new List<UserRequestApprovalDto>();
                                    o.UserRequestApprovals = AutoMapping.Mapper.Map<List<UserRequestApprovalDto>>(_adatDBContext.UserRequestApprovals.ToList().Where(q => q.ChildRequestId.ToLower() == o.ChildRequestId.ToLower()).ToList());
                                if (o.UserRequestApprovals != null)
                                    {
                                        //Map CreatedByUserId or ApproverUserId based on status id for the comments
                                        o.UserRequestApprovals.ForEach(approval =>
                                        {
                                            if (approval.StatusId == Approval_Status.Pending)
                                            {
                                                approval.ApprovalUserId = o.CreatedUserId;
                                                approval.ApprovalUserName = GetUserNameByEmail(o.CreatedUserId,o.FirmDetailsId);
                                            }
                                            else if (approval.StatusId == Approval_Status.SentBack)
                                            {
                                                approval.ApprovalUserId = o.ApproverId;
                                                approval.ApprovalUserName = GetUserNameByEmail(o.ApproverId, o.FirmDetailsId);
                                            }
                                        });
                                    }
                                });
                            }
                        });
                    }
                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = userRequestWorkListDtos;
                }
                else
                    return null;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        private string GetUserNameByEmail(string userId, int? firmDetailsId)
        {
            var userPriviligeDetail = _adatDBContext.UserPrivileges.FirstOrDefault(x => x.UserId == userId && x.RequestId == firmDetailsId);
            return userPriviligeDetail?.UserName ?? string.Empty;
        }
        #endregion


        #region User Onboarding - Create
        public APIResponseDTO<ContentResult> CreateUserDetails(List<UserDetailDto> userDetailDtos)
        {
            var response = new APIResponseDTO<ContentResult>();
            try
            {
                if (userDetailDtos != null && userDetailDtos.Count > 0)
                {
                    foreach (UserDetailDto userDetailDto in userDetailDtos)
                    {
                        userDetailDto.CreatedTimeStamp = DateTime.UtcNow;
                        var userDetail = AutoMapping.Mapper.Map<UserDetail>(userDetailDto);

                        var userDetails = _adatDBContext.UserDetails.Where(o => o.UserMailId == userDetailDto.UserMailId).ToList();

                        if (userDetails == null && userDetails!.Count == 0)
                        {
                            _adatDBContext.UserDetails.Add(userDetail);
                            _adatDBContext.SaveChanges();
                        }
                        else
                        {
                            response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateUserDetails.User_Create_Mail_Exist_Fail, null);   
                        }
                        userDetailDto.UserPrivileges.ForEach(p =>
                        {
                            p.UserMailId = userDetail.Id.ToString();
                        });


                        var privileges = AutoMapping.Mapper.Map<List<UserPrivilege>>(userDetailDto.UserPrivileges);
                        _adatDBContext.UserPrivileges.AddRange(privileges);


                    }
                    
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateUserDetails.User_Create_Suc, null);

                }
                else
                    
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateUserDetails.User_Create_Info_Fail, null);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);       
            }
            return response;
        }

        public APIResponseDTO<List<string>> CreateUserRequestBulk(CreateUserRequestBulkWithEmailNotification userRequestBulkWithEmailNotification)
        {
            var response = new APIResponseDTO<List<string>>();
            List<string> responseList = new();
            try
            {
                string base64 = string.Empty;

                UserRequestWorkList? userWorkList = new UserRequestWorkList();

                string requestID = string.Empty;

                bool isInValid = false;

                var services = _adatDBContext.MasterServices.ToList();

                foreach (CreateUserRequestDto userReq in userRequestBulkWithEmailNotification.CreateUserRequest)
                {
                    if (userReq != null)
                    {

                        //if (!string.IsNullOrWhiteSpace(userReq.base64String) && userReq.RequestType?.ToLower() == CreateUserRequestApprovalBulkConstants.Bulk.ToLower())
                        //{
                        //    // Convert the base64 string to a JSON object and assign it to userRequests
                        //   var validationResponse = IsvalidExcelForCreateUserRequestBulk(new base64Dto { base64String = userReq.base64String }, userReq.FirmDetailId);

                        //    if (validationResponse != null && validationResponse.Result != null)
                        //    {
                        //        userReq.userRequests = validationResponse.Result.UserRequestExcel;
                        //    }
                        //}

                        var currFirmService = _adatDBContext.AuditFirmServices.Where(x => x.AuditFirmDetailsId == userReq.FirmDetailId).ToList();

                        var requestedServices = userReq.userRequests.GroupBy(x => x.serviceId).ToList();

                        string exceedingService = "";

                        // Fetch ADAT service for the current firm
                        var adatService = _adatDBContext.AuditFirmServices
                            .FirstOrDefault(x => x.AuditFirmDetailsId == userReq.FirmDetailId && x.MasterServiceId == FirmMasterService.ADAT);

                        if (adatService != null && userReq.userRequests.Count > 0)
                        {
                            string serviceName = services.FirstOrDefault(x => x.Id == FirmMasterService.ADAT)?.ServiceName;

                            var blockedcount = adatService.BlockedLimit ?? 0;

                            if (userReq.userRequests.Count() > (adatService.UserSubscriptionLimit - (adatService.ConsumedLimit + blockedcount)))
                            {
                                isInValid = true;
                                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateUserDetails.User_Create_Info_Fail, null);
                                responseList.Add($"User cannot be OnBoarded as the limit exceeded for service - {serviceName}");
                                response.Result = responseList;
                                return response;

                            }
                        }

                        var userPrivilege = IsDataExistingInDB(userReq);


                        if (userPrivilege)
                        {
                            UserRequestWorkList _userReqWorkList = new();

                            //USER REQUEST WORKLIST
                            userWorkList = _adatDBContext.UserRequestWorkLists.ToList().OrderBy(p => p.RequestId).LastOrDefault();

                            if (userWorkList == null)
                                _userReqWorkList.RequestId = UserOnBoardIdentifiers.UserRequestId;

                            else
                            {
                                string userRequestUniqueId = Convert.ToString(Convert.ToInt32(userWorkList.RequestId.Substring(2)) + 1);
                                _userReqWorkList.RequestId = userWorkList.RequestId.Substring(0, 2) + userRequestUniqueId;
                            }

                            requestID = _userReqWorkList.RequestId;
                            _userReqWorkList.CreateUserId = userReq.CreatedUserId;
                            _userReqWorkList.RequestAssignedTo = userReq.RequestAssignedTo;
                            _userReqWorkList.RequestType = userReq.RequestType;
                            _userReqWorkList.TotalEntries = userReq.TotalEntries;
                            _userReqWorkList.CreatedTimeStamp = DateTime.UtcNow;
                            _userReqWorkList.LastApprovalTimeStamp = DateTime.UtcNow;
                            _userReqWorkList.LastApprovalUserId = userReq.CreatedUserId;
                            _userReqWorkList.RequestAssignedToNames = userReq.RequestAssignedToNames;
                            _userReqWorkList.CreatedUserName = userReq.CreatedUserName;
                            _userReqWorkList.ApprovalStatusId = Approval_Status.Pending;
                            _adatDBContext.UserRequestWorkLists.Add(_userReqWorkList);
                            _adatDBContext.SaveChanges();

                            if (userReq.userRequests != null && userReq.userRequests.Count() > 0)
                            {
                                int key = 0;
                                List<string> assignedTo = userReq.RequestAssignedTo != null ? userReq.RequestAssignedTo.Split(",").ToList() : new List<string>();

                                List<string> assignedToNames = userReq.RequestAssignedToNames != null ? userReq.RequestAssignedToNames.Split(",").ToList() : new List<string>();

                                if (key == assignedTo.Count())
                                {
                                    key = 0;
                                }
                                int requestCount = 1;
                                List<UserRequest> userRequests = new List<UserRequest>();
                                List<UserRequestApproval> userRequestApprovals = new List<UserRequestApproval>();


                                foreach (var reqByServ in requestedServices)
                                {
                                    foreach (var prop in reqByServ)
                                    {

                                        bool isReset = false;
                                        UserRequest _userReq = new UserRequest();
                                        _userReq = AutoMapping.Mapper.Map<UserRequest>(prop);
                                        _userReq.ParentRequestId = _userReqWorkList.RequestId;
                                        _userReq.ChildRequestId = _userReqWorkList.RequestId + "-" + (requestCount);

                                        if (userReq != null && !string.IsNullOrEmpty(userReq.RequestType) && userReq.RequestType.ToLower() == CreateUserRequestApprovalBulkConstants.Bulk.ToLower())
                                        {
                                            _userReq.ApproverId = assignedTo[key];
                                            _userReq.ApproverName = assignedToNames[key];
                                        }
                                        else
                                        {
                                            _userReq.ApproverId = prop.approverId;
                                            _userReq.ApproverName = prop.approverName;
                                        }
                                        _userReq.CreatedUserId = userReq.CreatedUserId;
                                        _userReq.LastModifieduserId = userReq.CreatedUserId;
                                        _userReq.LastApprovalUserId = string.Empty;
                                        _userReq.CreatedTimeStamp = DateTime.UtcNow;
                                        _userReq.LastModifiedTimeStamp = DateTime.UtcNow;
                                        _userReq.LastApprovalTimeStamp = DateTime.UtcNow;
                                        _userReq.FirmRegistrationNumber = "";
                                        _userReq.FirmDetailsId = userReq.FirmDetailId;
                                        _userReq.UserStatusId = User_status.Active;
                                        _userReq.ApprovalStatusId = Approval_Status.Pending;
                                        _userReq.UserInitials = prop.userinitials;

                                        userRequests.Add(_userReq);

                                        UserRequestApproval _userReqApproval = new UserRequestApproval();
                                        _userReqApproval = AutoMapping.Mapper.Map<UserRequestApproval>(_userReq);
                                        _userReqApproval.Id = 0;
                                        _userReqApproval.ChildRequestId = _userReqWorkList.RequestId + "-" + (requestCount);
                                        _userReqApproval.ApprovalTimeStamp = DateTime.UtcNow;
                                        _userReqApproval.Versions = 1;
                                        _userReqApproval.Comment = null;
                                        _userReqApproval.StatusId = 1;
                                        if (userReq != null && !string.IsNullOrEmpty(userReq.RequestType) && userReq.RequestType.ToLower() == CreateUserRequestApprovalBulkConstants.Bulk.ToLower())
                                            _userReqApproval.ApprovalUserId = assignedTo[key];
                                        else
                                            _userReqApproval.ApprovalUserId = prop.approverId;

                                        userRequestApprovals.Add(_userReqApproval);
                                        requestCount++;

                                        if (assignedTo.Count() == 1 && key == assignedTo.Count() - 1)
                                        {
                                            key = 0;
                                            isReset = true;
                                        }
                                        if (assignedTo.Count() > 1 && key == assignedTo.Count() - 1)
                                        {
                                            key = 0;
                                            isReset = true;
                                        }
                                        if (!isReset && key < assignedTo.Count() - 1)
                                        {
                                            key++;
                                        }

                                    }
                                    foreach (var service in currFirmService)
                                    {
                                        //Need to update all the master services for current Audit Firm Services
                                        // If BlockedLimit is null, use 0 as the default value
                                        service.BlockedLimit = (service.BlockedLimit ?? 0) + reqByServ.Count();
                                        _adatDBContext.AuditFirmServices.Update(service);
                                    }
                                    _adatDBContext.SaveChanges();
                                }

                                _adatDBContext.UserRequests.AddRange(userRequests);
                                _adatDBContext.SaveChanges();
                                _adatDBContext.UserRequestApprovals.AddRange(userRequestApprovals);
                                _adatDBContext.SaveChanges();
                            }
                            response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                            responseList.Add($"User Onboarding Request {_userReqWorkList.RequestId} Submitted");
                            response.Result = responseList;
                        }
                        else
                        {
                            response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, null);
                            responseList.Add(MessageConstant.UsersAlreadyExist);
                            response.Result = responseList;
                            return response;
                        }
                    }

                    else
                    {
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null,null);
                        responseList.Add(MessageConstant.RequestIdOrCreatedUserIdEmpty);
                        response.Result = responseList;
                        return response;
                    }
                }
                if (userRequestBulkWithEmailNotification.EmailNotificationDto != null)
                {

                    if (userWorkList != null && !string.IsNullOrEmpty(userWorkList.RequestId))
                        userRequestBulkWithEmailNotification.EmailNotificationDto.MailBody = userRequestBulkWithEmailNotification.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, requestID);
                    else
                        userRequestBulkWithEmailNotification.EmailNotificationDto.MailBody = userRequestBulkWithEmailNotification.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, "");

                    _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(userRequestBulkWithEmailNotification.EmailNotificationDto));
                    _adatDBContext.SaveChanges();
                }
                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private bool IsDataExistingInDB(CreateUserRequestDto userReq)
        {
            var userMailIds = userReq.userRequests.Select(ur => ur.userMailId);

            var phoneNo = userReq.userRequests.Select(ph => ph.phoneNo);

            var isExitInUserPrivilege = _adatDBContext.UserPrivileges
                                        .Any(x => (userMailIds.Contains(x.UserId) || phoneNo.Contains(x.PhoneNo))
                                        && x.RequestId == userReq.FirmDetailId
                                        && (x.UserStatusId == User_status.Active || x.UserStatusId == User_status.Mark_for_Changes
                                        || x.UserStatusId == User_status.Mark_for_Offboarding));

            var isExitInUserRequest = _adatDBContext.UserRequests.Any(x => (userMailIds.Contains(x.UserMailId) || phoneNo.Contains(x.PhoneNo))
                                      && x.FirmDetailsId == userReq.FirmDetailId
                                      && (x.ApprovalStatusId == Approval_Status.Pending || x.ApprovalStatusId == Approval_Status.SentBack));

            // Return false if data exists in either UserPrivileges or UserRequests
            // Return true if the data not exist in both UserPrivileges and UserRequests
            return isExitInUserPrivilege || isExitInUserRequest ? false : true;
            
        }

        public APIResponseDTO<string> CreateUserRequestApprovalBulk(CreateUserRequestApprovalBulkWithEmailNotification userRequestApprovalBulkWithEmailNotification)
        {
            var apiresponse = new APIResponseDTO<string>();
            string response = string.Empty;
            MasterApprovalStatus approvalStatus = new();
            List<UserRequestWorkList> userRequestWorkLists = new List<UserRequestWorkList>();
            UserRequestWorkList? userRequestWorkList = new UserRequestWorkList();
            List<AuditFirmService> auditFirmServicesToUpdate = new List<AuditFirmService>();
            var auditFirmServices = _adatDBContext.AuditFirmServices.ToList();
            string parentID = string.Empty;
            try
            {
                foreach (UserRequestApprovalDto userReqApprovalDtls in userRequestApprovalBulkWithEmailNotification.UserRequestApprovalDtos)
                {
                    int Version = 1;
                    var topVersionUserApprovalDtls = _adatDBContext.UserRequestApprovals.OrderByDescending(x => x.Versions).FirstOrDefault(u => u.ChildRequestId.ToLower() == userReqApprovalDtls.ChildRequestId.ToLower());
                    if (topVersionUserApprovalDtls != null && topVersionUserApprovalDtls.Versions.HasValue)
                        Version = topVersionUserApprovalDtls.Versions.Value + 1;

                    approvalStatus = _adatDBContext.MasterApprovalStatuses.Where(o => o.Id.Equals(userReqApprovalDtls.StatusId)).First();

                    UserRequestApproval userRequestApproval = new UserRequestApproval();
                    userRequestApproval.ChildRequestId = userReqApprovalDtls.ChildRequestId;
                    userRequestApproval.ApprovalUserId = userReqApprovalDtls.ApprovalUserId;
                    userRequestApproval.ApprovalTimeStamp = DateTime.UtcNow;
                    userRequestApproval.Versions = Version;
                    userRequestApproval.Comment = userReqApprovalDtls.Comments;
                    userRequestApproval.StatusId = userReqApprovalDtls.StatusId;
                    _adatDBContext.UserRequestApprovals.Add(userRequestApproval);
                    _adatDBContext.SaveChanges();

                    var userReqDtls = _adatDBContext.UserRequests.Where(k => k.ChildRequestId.ToLower() == userReqApprovalDtls.ChildRequestId.ToLower()).First();
                    if (userReqDtls != null)
                    {
                        userReqDtls.LastApprovalTimeStamp = DateTime.UtcNow;
                        userReqDtls.LastApprovalUserId = userReqApprovalDtls.ApprovalUserId;
                        userReqDtls.ApprovalStatusId = userReqApprovalDtls.StatusId;
                        _adatDBContext.UserRequests.Update(userReqDtls).Property(p => p.Id).IsModified = false;
                        _adatDBContext.SaveChanges();
                        if (userReqApprovalDtls.StatusId == Constants.Approved)
                        {
                            if (_adatDBContext.UserDetails.Where(o => o.UserMailId.ToLower() == userReqDtls.UserMailId.ToLower()).FirstOrDefault() == null)
                            {
                                UserDetail userDetail1 = AutoMapping.Mapper.Map<UserDetail>(userReqDtls);//TOCHECKZZ if service id has to be done like privilege entry below
                                userDetail1.Id = 0;
                                _adatDBContext.UserDetails.Add(AutoMapping.Mapper.Map<UserDetail>(userDetail1));
                                _adatDBContext.SaveChanges();
                            }

                            if (_adatDBContext.UserPrivileges.Where(o => o.UserId == userReqDtls.UserMailId && o.PrivilegeId == userReqDtls.PrivilegeId && o.RequestId == userReqDtls.FirmDetailsId).FirstOrDefault() == null)
                            {
                                UserPrivilege userPrivilege = new UserPrivilege();
                                userPrivilege.PrivilegeId = userReqDtls.PrivilegeId;
                                userPrivilege.UserId = userReqDtls.UserMailId;
                                userPrivilege.RequestId = userReqDtls.FirmDetailsId;
                                userPrivilege.ServiceId = userReqDtls.ServiceId;
                                userPrivilege.DesignationId = userReqDtls.DesignationId;
                                userPrivilege.UserTypeId = userReqDtls.UserTypeId;
                                userPrivilege.ApproverId = userReqDtls.ApproverId;
                                userPrivilege.ApproverStatusId = userReqDtls.ApprovalStatusId;
                                userPrivilege.UserName = userReqDtls.UserName;
                                userPrivilege.PhoneNo = userReqDtls.PhoneNo;
                                userPrivilege.UserStatusId = userReqDtls.UserStatusId;
                                userPrivilege.UserInitials = userReqDtls.UserInitials;
                                userPrivilege.CreatedUserId = userReqDtls.CreatedUserId;
                                userPrivilege.CreatedTimeStamp = userReqDtls.CreatedTimeStamp;
                                userPrivilege.LastApprovalUserId = userReqDtls.LastApprovalUserId;
                                userPrivilege.LastApprovalTimeStamp = userReqDtls.LastApprovalTimeStamp;
                                userPrivilege.RequestType = CreateUserRequestApprovalBulkConstants.AF;
                                userPrivilege.OnBoardedDate = DateTime.UtcNow;
                                _adatDBContext.UserPrivileges.Add(userPrivilege);
                                _adatDBContext.SaveChanges();
                            }

                            var servicesToUpdate = auditFirmServices.Where(k => k.AuditFirmDetailsId == userReqDtls.FirmDetailsId).ToList();

                            if (servicesToUpdate.Any())
                            {
                                // Update limits for all related master services
                                foreach (var limtsToUpdate in servicesToUpdate)
                                {
                                    limtsToUpdate.ConsumedLimit += 1;
                                    limtsToUpdate.BlockedLimit -= 1;
                                    auditFirmServicesToUpdate.Add(limtsToUpdate);
                                }
                            }

                            var AuditFirmCode = _adatDBContext.AuditFirmDetails.Where(x => x.Id == userReqDtls.FirmDetailsId).Select(x => x.FirmCode).FirstOrDefault();

                            ExternalUserAzureAdcreation externalUserAzureAdcreation = new ExternalUserAzureAdcreation();
                            externalUserAzureAdcreation.RequestType = CreateUserRequestApprovalBulkConstants.User;
                            externalUserAzureAdcreation.UserName = userReqDtls.UserName;
                            externalUserAzureAdcreation.UserMailId = userReqDtls.UserMailId;
                            externalUserAzureAdcreation.Url = _appSettings.SPBaseUrl + "/sites/" + AuditFirmCode;
                            _adatDBContext.ExternalUserAzureAdcreations.Add(externalUserAzureAdcreation);
                            _adatDBContext.SaveChanges();
                        }
                        else if (userReqApprovalDtls.StatusId == Constants.Cancelled)
                        {

                            var servicesToUpdate = auditFirmServices.Where(k => k.AuditFirmDetailsId == userReqDtls.FirmDetailsId).ToList();

                            if (servicesToUpdate.Any())
                            {
                                // Update limits for all related master services
                                foreach (var limtsToUpdate in servicesToUpdate)
                                {
                                    limtsToUpdate.BlockedLimit -= 1;
                                    auditFirmServicesToUpdate.Add(limtsToUpdate);
                                }
                            }

                        }
                    }
                    parentID = userReqApprovalDtls.ChildRequestId.Split('-')[0];
                }
                if (!string.IsNullOrEmpty(parentID))
                {
                   
                    // Fetch all relevant user requests for the given parentID(Child Request)
                    var userRequests = _adatDBContext.UserRequests
                        .Where(p => !string.IsNullOrEmpty(p.ParentRequestId) && p.ParentRequestId.ToLower() == parentID.ToLower()).ToList();

                    if (userRequests.Any())
                    {
                        // Fetch the corresponding UserRequestWorkList entry(Parent Request)
                        userRequestWorkList = _adatDBContext.UserRequestWorkLists
                                             .FirstOrDefault(p => p.RequestId.ToLower() == parentID);
                        if (userRequestWorkList != null)
                        {
                            // Determine the highest priority status among the child requests (Pending -> SentBack -> Approved -> Canceled)
                            if (userRequests.Any(p => p.ApprovalStatusId == Approval_Status.Pending))
                            {
                                userRequestWorkList.ApprovalStatusId = Approval_Status.Pending;
                            }
                            else if (userRequests.Any(p => p.ApprovalStatusId == Approval_Status.SentBack))
                            {
                                userRequestWorkList.ApprovalStatusId = Approval_Status.SentBack;
                            }
                            else if (userRequests.Any(p => p.ApprovalStatusId == Approval_Status.Approved))
                            {
                                userRequestWorkList.ApprovalStatusId = Approval_Status.Approved;
                            }
                            else if (userRequests.All(p => p.ApprovalStatusId == Approval_Status.Cancelled))
                            {
                                userRequestWorkList.ApprovalStatusId = Approval_Status.Cancelled;
                            }

                            _adatDBContext.UserRequestWorkLists.Update(userRequestWorkList).Property(p => p.Id).IsModified = false;
                            _adatDBContext.SaveChanges();
                        }

                    }
                }

                if (auditFirmServicesToUpdate.Any())
                {
                    _adatDBContext.AuditFirmServices.UpdateRange(auditFirmServicesToUpdate);
                    _adatDBContext.SaveChanges();
                }

                if (userRequestApprovalBulkWithEmailNotification.EmailNotificationDto != null)
                {
                    if (userRequestWorkList != null && !string.IsNullOrEmpty(userRequestWorkList.RequestId))
                        userRequestApprovalBulkWithEmailNotification.EmailNotificationDto.MailBody = userRequestApprovalBulkWithEmailNotification.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, userRequestWorkList.RequestId);
                    else
                        userRequestApprovalBulkWithEmailNotification.EmailNotificationDto.MailBody = userRequestApprovalBulkWithEmailNotification.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, "");

                    _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(userRequestApprovalBulkWithEmailNotification.EmailNotificationDto));
                    _adatDBContext.SaveChanges();
                }
                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, Constants.UserReq_Create_Req_Suc, null);
                apiresponse.ResponseMessage = apiresponse.ResponseMessage.Replace(EngagementPlaceHolders.App_Status, approvalStatus.StatusName.ToString());
                apiresponse.Result = response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiresponse;
        }

        public APIResponseDTO<bool> ValidateUserInitials(string inputInitial, int firmId)
        {
            var response = new APIResponseDTO<bool>();
            try
            {
                bool isInitialInUserReq = false;
                bool isInitialInUserDetail = false;
                var userInitials = _adatDBContext.UserRequests.Where(p => p.UserInitials == inputInitial && p.FirmDetailsId == firmId && (p.ApprovalStatusId == Approval_Status.Pending || p.ApprovalStatusId == Approval_Status.SentBack)).ToList();
                if (userInitials.Count > 0)
                    isInitialInUserReq = true;
                var userIntialsInDetails = _adatDBContext.UserPrivileges.Where(p => p.UserInitials == inputInitial && p.RequestId == firmId && (p.UserStatusId == User_status.Active || p.UserStatusId == User_status.Mark_for_Changes || p.UserStatusId == User_status.Mark_for_Offboarding)).ToList(); 
                if (userIntialsInDetails.Count > 0)
                    isInitialInUserDetail = true;
                if (isInitialInUserReq || isInitialInUserDetail)
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = false;
                }

                else
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = true;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<IsUserReqListValidResponse> CreateOrUpdatePlanChangeRequest(PlanChangeRequestDto planChangeRequestDto)
        {
            var response = new APIResponseDTO<IsUserReqListValidResponse>();
            var IsResult = new IsUserReqListValidResponse();
            try
            {
                if (planChangeRequestDto.Type.ToLower() == CreateOrUpdatePlanChangeRequestApprovalConstants.Planchangerequest.ToLower())
                {
                    response.Result = isUserReqListValid(planChangeRequestDto.UserChangeReqlistDto, out int reqPlanACount, out int reqPlanBCount);
                    IsResult.IsUserReqListValid = response.Result.IsUserReqListValid;
                    IsResult.Messages = response.Result.Messages;
                    if (!IsResult.IsUserReqListValid)
                    {

                        response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, IsResult.Messages, null);
                        response.Result = IsResult;
                        return response;
                    }
                    else
                    {

                        var planChangeRequest = new PlanChangeRequest();
                        if (planChangeRequestDto.Id != 0 && planChangeRequestDto.Id != null)
                        {
                            planChangeRequest = _adatDBContext.PlanChangeRequests.FirstOrDefault(k => k.Id == planChangeRequestDto.Id);
                            planChangeRequest.ModifiedBy = planChangeRequestDto.CreatedBy;
                            planChangeRequest.ApprovedBy = planChangeRequestDto.ApprovedBy;
                            planChangeRequest.ModifiedDateTime = DateTime.Now;
                        }
                        else
                        {
                            planChangeRequest.CreatedBy = planChangeRequestDto.CreatedBy;
                            planChangeRequest.ApprovedBy = planChangeRequestDto.ApprovedBy;
                            planChangeRequest.CreatedDateTime = DateTime.Now;
                        }
                        planChangeRequest.FirmId = planChangeRequestDto.FirmId;
                        planChangeRequest.Status = planChangeRequestDto.Status;
                        planChangeRequest.Type = planChangeRequestDto.Type;
                        planChangeRequest.Code = planChangeRequestDto.Code;
                        planChangeRequest.Reason = planChangeRequestDto.Reason;

                        if (planChangeRequestDto.Id != 0)
                        {
                            _adatDBContext.PlanChangeRequests.Update(planChangeRequest);
                            _adatDBContext.SaveChanges();

                        }
                        else
                        {

                            

                            var latestCode = _adatDBContext.PlanChangeRequests.Where(x => x.FirmId == planChangeRequestDto.FirmId && x.Type.ToLower() == CreateOrUpdatePlanChangeRequestApprovalConstants.Planchangerequest.ToLower())
                                          .OrderByDescending(x => x.Code)
                                          .Select(x => x.Code)
                                          .FirstOrDefault();

                            int newCodeNumber = 1;

                            if (!string.IsNullOrEmpty(latestCode) && latestCode.Length > 5 && latestCode.StartsWith("OFFBU"))
                            {
                                if (int.TryParse(latestCode.Substring(5), out int parsedNumber))
                                    newCodeNumber = parsedNumber + 1;
                            }


                            planChangeRequest.Code = $"PLN-CHG-{newCodeNumber:D7}";


                            _adatDBContext.PlanChangeRequests.Add(planChangeRequest);
                            _adatDBContext.SaveChanges();
                        }
                        planChangeRequestDto.Id = planChangeRequest.Id;

                        foreach (var userReqDetails in planChangeRequestDto.UserChangeReqlistDto.UserReqDetils)
                        {
                            var newUserPlanChangeList = new UserPlanChangeList
                            {
                                PlanChangeReqId = planChangeRequestDto.Id,
                                UserId = userReqDetails.UserId,
                                FromPlan = userReqDetails.FromPlan,
                                ToPlan = userReqDetails.ToPlan,
                                CreatedDateTime = DateTime.Now,
                                Status = User_status.Mark_for_Changes

                            };
                            _adatDBContext.UserPlanChangeLists.Add(newUserPlanChangeList);
                            _adatDBContext.SaveChanges();

                            var userPrivilege = _adatDBContext.UserPrivileges.Where(p => p.UserId == userReqDetails.UserId && p.RequestId == planChangeRequestDto.FirmId).FirstOrDefault();
                            userPrivilege.UserStatusId = User_status.Mark_for_Changes;

                            _adatDBContext.UserPrivileges.Update(userPrivilege);
                            _adatDBContext.SaveChanges();

                        }

                    }



                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateOrUpdatePlanChangeRequestApproval.UOB_Plan_Succ, IsResult.Messages);
                    response.Result = IsResult;
                }
                else
                {

                    var planChangeRequest = new PlanChangeRequest();
                    if (planChangeRequestDto.Id != 0 && planChangeRequestDto.Id != null)
                    {
                        planChangeRequest = _adatDBContext.PlanChangeRequests.FirstOrDefault(k => k.Id == planChangeRequestDto.Id);
                        planChangeRequest.ModifiedBy = planChangeRequestDto.CreatedBy;
                        planChangeRequest.ApprovedBy = planChangeRequestDto.ApprovedBy;
                        planChangeRequest.ModifiedDateTime = DateTime.Now;
                    }
                    else
                    {
                        planChangeRequest.CreatedBy = planChangeRequestDto.CreatedBy;
                        planChangeRequest.CreatedDateTime = DateTime.Now;
                        planChangeRequest.ApprovedBy = planChangeRequestDto.ApprovedBy;
                    }
                    planChangeRequest.FirmId = planChangeRequestDto.FirmId;
                    planChangeRequest.Status = planChangeRequestDto.Status;
                    planChangeRequest.Type = planChangeRequestDto.Type;
                    // planChangeRequest.Code = planChangeRequestDto.Code;
                    planChangeRequest.Reason = planChangeRequestDto.Reason;

                    if (planChangeRequestDto.Id != 0)
                    {
                        if (planChangeRequest.Code.StartsWith("PLN-CHG"))

                        {
                            var latestCode = _adatDBContext.PlanChangeRequests.Where(x => x.FirmId == planChangeRequestDto.FirmId && x.Type.ToLower() == CreateOrUpdatePlanChangeRequestApprovalConstants.OffBoard.ToLower())
                                             .OrderByDescending(x => x.Code)
                                             .Select(x => x.Code)
                                             .FirstOrDefault();

                            int newCodeNumber = 1;

                            if (!string.IsNullOrEmpty(latestCode) && latestCode.Length > 5 && latestCode.StartsWith("OFFBU"))
                            {
                                if (int.TryParse(latestCode.Substring(5), out int parsedNumber))
                                    newCodeNumber = parsedNumber + 1;
                            }

                            planChangeRequest.Code = $"OFFBU{newCodeNumber:D7}";
                            _adatDBContext.PlanChangeRequests.Update(planChangeRequest);
                            _adatDBContext.SaveChanges();
                        }
                        else
                        {
                            planChangeRequest.Code = planChangeRequestDto.Code;
                            _adatDBContext.PlanChangeRequests.Update(planChangeRequest);
                            _adatDBContext.SaveChanges();
                        }


                    }
                    else
                    {
                        var latestCode = _adatDBContext.PlanChangeRequests.Where(x => x.FirmId == planChangeRequestDto.FirmId && x.Type.ToLower() == CreateOrUpdatePlanChangeRequestApprovalConstants.OffBoard.ToLower())
                                         .OrderByDescending(x => x.Code)
                                         .Select(x => x.Code)
                                         .FirstOrDefault();

                        int newCodeNumber = 1;

                        if (!string.IsNullOrEmpty(latestCode) && latestCode.Length > 5 && latestCode.StartsWith("OFFBU"))
                        {
                            if (int.TryParse(latestCode.Substring(5), out int parsedNumber))
                                newCodeNumber = parsedNumber + 1;
                        }

                        planChangeRequest.Code = $"OFFBU{newCodeNumber:D7}";

                        _adatDBContext.PlanChangeRequests.Add(planChangeRequest);
                        _adatDBContext.SaveChanges();
                    }
                    planChangeRequestDto.Id = planChangeRequest.Id;

                    foreach (var userReqDetails in planChangeRequestDto.UserChangeReqlistDto.UserReqDetils)
                    {
                        var exitingUserPlanChangeList = _adatDBContext.UserPlanChangeLists.FirstOrDefault(x => x.PlanChangeReqId == planChangeRequestDto.Id && x.UserId == userReqDetails.UserId);

                        if(exitingUserPlanChangeList == null)
                        {
                            var newUserPlanChangeList = new UserPlanChangeList
                            {
                                PlanChangeReqId = planChangeRequestDto.Id,
                                UserId = userReqDetails.UserId,
                                CreatedDateTime = DateTime.UtcNow,
                                Status = User_status.Mark_for_Offboarding

                            };
                            _adatDBContext.UserPlanChangeLists.Add(newUserPlanChangeList);
                            _adatDBContext.SaveChanges();
                        }

                       
                        var userPrivilege = _adatDBContext.UserPrivileges.FirstOrDefault(p => p.UserId == userReqDetails.UserId && p.RequestId == planChangeRequestDto.FirmId);

                        if(userPrivilege != null)
                        {
                            userPrivilege.UserStatusId = User_status.Mark_for_Offboarding;
                            _adatDBContext.UserPrivileges.Update(userPrivilege);
                            _adatDBContext.SaveChanges();
                        }

                    }

                    // Resubmit flow - capture the details of the comments and other details in the  Planchangerequest approval table
                    AddOffBoardRequestApprovalForResubmit(planChangeRequestDto);

                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateOrUpdatePlanChangeRequestApproval.UOB_Off_Succ, IsResult.Messages);
                    response.Result = IsResult;
                }

                if (planChangeRequestDto.EmailNotification != null && planChangeRequestDto.EmailNotification.MailTo != null)
                {

                    _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(planChangeRequestDto.EmailNotification));
                    _adatDBContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        private void AddOffBoardRequestApprovalForResubmit(PlanChangeRequestDto planChangeRequestDto)
        {
            try
            {
                var userPrivilegeDetails = _commonRepository.GetAllUserPrivilegeDetailsByFirmDetailId(planChangeRequestDto.FirmId);

                var approvarName = userPrivilegeDetails.FirstOrDefault(x => x.UserId == planChangeRequestDto.ApprovedBy)?.UserName;

                int version = 1;

                var topVersionDetails = _adatDBContext.PlanchangeRequestApprovals.OrderByDescending(x => x.Versions)
                                        .FirstOrDefault(x => x.PlanchangeRequestId == planChangeRequestDto.Id);

                if (topVersionDetails != null)
                    version = Convert.ToInt32(topVersionDetails.Versions) + 1;

                var offBoardRequestApproval = new PlanchangeRequestApproval
                {
                    PlanchangeRequestId = planChangeRequestDto.Id,
                    ApprovalUserId = planChangeRequestDto.ApprovedBy,
                    ApprovalTimeStamp = DateTime.UtcNow,
                    Versions = version,
                    Comments = planChangeRequestDto.Reason,
                    StatusId = User_status.Pending,
                    ApprovalUserName = approvarName,
                };

                _adatDBContext.PlanchangeRequestApprovals.Add(offBoardRequestApproval);
                _adatDBContext.SaveChanges();

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<APIResponseDTO<string>> CreateOrUpdatePlanChangeRequestApprovalAsync(PlanChangeApprovalDto planChangeApprovalDto)
        {
            var response = new APIResponseDTO<string>();

            try
            {
                var planChangeRequest = await _adatDBContext.PlanChangeRequests
                    .FirstOrDefaultAsync(x => x.Id == planChangeApprovalDto.Id);

                if (planChangeRequest == null)
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, MessageConstant.PlanChangeRequesNotFound);
                    return response;
                }

                // Update plan change request
                planChangeRequest.ApprovedBy = planChangeApprovalDto.ApprovedBy;
                planChangeRequest.Status = planChangeApprovalDto.Status;
                _adatDBContext.PlanChangeRequests.Update(planChangeRequest);
                await _adatDBContext.SaveChangesAsync();

                if (planChangeApprovalDto.Type.ToLower() == CreateOrUpdatePlanChangeRequestApprovalConstants.ChangeRequest.ToLower())
                    await HandleChangeRequestApprovalAsync(planChangeApprovalDto);
                else if (planChangeApprovalDto.Type.ToLower() == CreateOrUpdatePlanChangeRequestApprovalConstants.OffBoard.ToLower())
                    await HandleOffBoardApprovalAsync(planChangeApprovalDto);

                var status = await _adatDBContext.MasterApprovalStatuses
                    .Where(x => x.Id == planChangeApprovalDto.Status)
                    .Select(x => x.StatusName)
                    .FirstOrDefaultAsync();

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateOrUpdatePlanChangeRequestApproval.UOB_Planchan_Req_Suc, null);
                response.ResponseMessage = response.ResponseMessage.Replace(EngagementPlaceHolders.Status, status);
                response.ResponseHeaderMessage = response.ResponseHeaderMessage.Replace(EngagementPlaceHolders.RequestId, planChangeRequest.Code.ToString());

                // Add records in the PlanchangeRequestApprovals worklist for each status 
                await AddPlanChangeRequestApprovalAsync(planChangeApprovalDto);

                // Notifications send for each status
                if (planChangeApprovalDto.EmailNotification != null && planChangeApprovalDto.EmailNotification.MailTo != null)
                {
                    var emailNotification = new EmailNotification
                    {
                        MailTo = planChangeApprovalDto.EmailNotification.MailTo,
                        MailCc = planChangeApprovalDto.EmailNotification.MailCc,
                        MailBcc = planChangeApprovalDto.EmailNotification.MailBcc,
                        MailSubject = planChangeApprovalDto.EmailNotification.MailSubject,
                        MailBody = planChangeApprovalDto.EmailNotification.MailBody,
                        CreatedTimeStamp = DateTime.UtcNow,
                        IsEmailSent = true
                    };
                    
                    _adatDBContext.EmailNotifications.Add(emailNotification);
                    _adatDBContext.SaveChanges();
                    
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }

            return response;
        }

        private async Task HandleChangeRequestApprovalAsync(PlanChangeApprovalDto planChangeApprovalDto)
        {
            var userList = await _adatDBContext.UserChangeRequests
                .Where(x => x.Planchangereq == planChangeApprovalDto.Id).ToListAsync();

            if (planChangeApprovalDto.Status == Constants.Approved)
            {
                foreach (var user in userList)
                {
                    var userPrivilege = await _adatDBContext.UserPrivileges
                        .FirstOrDefaultAsync(x => x.UserId == user.UserId && x.RequestId == planChangeApprovalDto.FirmId);

                    if (userPrivilege != null)
                    {
                        UpdateUserPrivilege(userPrivilege, user);
                        _adatDBContext.UserPrivileges.Update(userPrivilege);
                        await _adatDBContext.SaveChangesAsync();
                    }
                    //Update the status active in the UserChangeRequest table
                    await UpdateUserChangeRequestStatusAsync(user.UserId, planChangeApprovalDto.FirmId, planChangeApprovalDto.Id, User_status.Active);

                }
            }
            else if (planChangeApprovalDto.Status == Approval_Status.Cancelled)
            {
                foreach (var user in userList)
                {
                    var userPrivilege = await _adatDBContext.UserPrivileges
                        .FirstOrDefaultAsync(x => x.UserId == user.UserId && x.RequestId == planChangeApprovalDto.FirmId);

                    if (userPrivilege != null)
                    {
                        userPrivilege.UserStatusId = User_status.Active;
                        _adatDBContext.UserPrivileges.Update(userPrivilege);
                        await _adatDBContext.SaveChangesAsync();
                    }
                    //Update the status active in the UserChangeRequest table
                    await UpdateUserChangeRequestStatusAsync(user.UserId, planChangeApprovalDto.FirmId, planChangeApprovalDto.Id, User_status.Active);

                }
            }
        }

        private async Task HandleOffBoardApprovalAsync(PlanChangeApprovalDto planChangeApprovalDto)
        {
            var userList = await _adatDBContext.UserPlanChangeLists
                .Where(x => x.PlanChangeReqId == planChangeApprovalDto.Id).ToListAsync();

            if (planChangeApprovalDto.Status == Constants.Approved)
            {
                foreach (var user in userList)
                {
                    var userPrivilege = await _adatDBContext.UserPrivileges
                        .FirstOrDefaultAsync(x => x.UserId == user.UserId && x.RequestId == planChangeApprovalDto.FirmId);

                    if (userPrivilege != null)
                    {
                        userPrivilege.UserStatusId = User_status.Offboarded;
                        userPrivilege.OffBoardedDate = DateTime.UtcNow;
                        _adatDBContext.UserPrivileges.Update(userPrivilege);
                        await _adatDBContext.SaveChangesAsync();

                        var auditFirmService = await _adatDBContext.AuditFirmServices.AsNoTracking()
                                .FirstOrDefaultAsync(s => s.AuditFirmDetailsId == planChangeApprovalDto.FirmId && s.MasterServiceId == userPrivilege.ServiceId);

                        if (auditFirmService != null)
                        {
                            // Fetch the existing tracked entity and detach it
                            var trackedEntity = _adatDBContext.AuditFirmServices.Local
                                .FirstOrDefault(e => e.Id == auditFirmService.Id);

                            if (trackedEntity != null)
                                _adatDBContext.Entry(trackedEntity).State = EntityState.Detached;

                            // Update the entity
                            auditFirmService.ConsumedLimit -= 1;
                            _adatDBContext.AuditFirmServices.Update(auditFirmService);
                            await _adatDBContext.SaveChangesAsync();
                        }
                    }
                }

                await NotifyEngagementTeamAsync(planChangeApprovalDto, userList);
            }
            else if (planChangeApprovalDto.Status == Approval_Status.Cancelled)
            {
                foreach (var user in userList)
                {
                    var userPrivilege = await _adatDBContext.UserPrivileges
                        .FirstOrDefaultAsync(x => x.UserId == user.UserId && x.RequestId == planChangeApprovalDto.FirmId);

                    if (userPrivilege != null)
                    {
                        userPrivilege.UserStatusId = User_status.Active;
                        userPrivilege.OffBoardedDate = DateTime.UtcNow;
                        _adatDBContext.UserPrivileges.Update(userPrivilege);
                        await _adatDBContext.SaveChangesAsync();
                    }
                }
            }
        }
        private async Task NotifyEngagementTeamAsync(PlanChangeApprovalDto dto, List<UserPlanChangeList> userList)
        {
            // Retrieve the OffBoard request ID from the database
            var offBoardId = await _adatDBContext.PlanChangeRequests
                            .FirstOrDefaultAsync(x => x.Type == CreateOrUpdatePlanChangeRequestApprovalConstants.OffBoard
                            && x.Id == dto.Id);

            if (offBoardId != null)
            {
                // Extract UserIds from the list of off-boarded users
                var userIds = userList.Select(x => x.UserId).ToList();

                var payloadList = new List<UserplanChangeReq>();

                // Query to get the necessary data for the users who are off-boarded
                var offBoardUsers = (from engTeam in _adatDBContext.EngagementTeamDetails
                                      join engDetails in _adatDBContext.EngagementDetails
                                      on engTeam.EngagementCode equals engDetails.EngagementCode
                                      join engAudClient in _adatDBContext.AuditFirmClientDetails
                                      on engDetails.AuditFirmClientDetailsId equals engAudClient.Id
                                      join audFirm in _adatDBContext.AuditFirmDetails
                                      on engAudClient.FirmDetailsId equals audFirm.Id
                                      where userIds.Contains(engTeam.UserId)
                                      select new
                                      {
                                          userID = engTeam.UserId,
                                          EngCode = engDetails.EngagementCode,
                                          auditFirm = audFirm.FirmCode
                                      }).ToList();

                // Group by EngagementCode and create a distinct list of Users
                payloadList = (from data in offBoardUsers
                               group data by new
                               {
                                   data.EngCode
                               } into g
                               select new UserplanChangeReq
                               {
                                   SitUrl = $"{_appSettings.SPBaseUrl}/sites/{g.Select(x => x.auditFirm).FirstOrDefault()}",
                                   EngCode = g.Key.EngCode,
                                   Users = string.Join(",", g.Select(x => x.userID).Distinct().ToList()) // Use Distinct() to remove duplicates
                               }).ToList();

                // Serialize the payload list to JSON
                var jsonPayload = JsonConvert.SerializeObject(payloadList);
                var resp = sharePointHelper.CreateUserSiteURL(jsonPayload, SharePointConstants.UserplanchangeURL);
            }
        }

        private async Task AddPlanChangeRequestApprovalAsync(PlanChangeApprovalDto dto)
        {
            int version = 1;
            var topVersionUserApprovalDtls = await _adatDBContext.PlanchangeRequestApprovals
                .OrderByDescending(x => x.Versions)
                .FirstOrDefaultAsync(u => u.PlanchangeRequestId == dto.planchangerequestapproval.PlanchangeRequestId);

            if (topVersionUserApprovalDtls != null)
                version = Convert.ToInt32(topVersionUserApprovalDtls.Versions) + 1;

            var planchangeRequestApproval = new PlanchangeRequestApproval
            {
                PlanchangeRequestId = dto.planchangerequestapproval.PlanchangeRequestId,
                ApprovalUserId = dto.planchangerequestapproval.ApprovalUserId,
                ApprovalTimeStamp = DateTime.UtcNow,
                Versions = version,
                Comments = dto.planchangerequestapproval.Comments,
                StatusId = dto.planchangerequestapproval.StatusId,
                ApprovalUserName = dto.planchangerequestapproval.ApprovalUserName
            };

            _adatDBContext.PlanchangeRequestApprovals.Add(planchangeRequestApproval);
            await _adatDBContext.SaveChangesAsync();
        }

        private void UpdateUserPrivilege(UserPrivilege userPrivilege, UserChangeRequest userChangeRequest)
        {
            userPrivilege.UserId = userChangeRequest.UserId;
            userPrivilege.PrivilegeId = userChangeRequest.PrivilegeId;
            userPrivilege.RequestId = userChangeRequest.RequestId;
            userPrivilege.OffBoardingReason = userChangeRequest.OffBoardingReason;
            userPrivilege.ServiceId = userChangeRequest.ServiceId;
            userPrivilege.DesignationId = userChangeRequest.DesignationId;
            userPrivilege.UserTypeId = userChangeRequest.UserTypeId;
            userPrivilege.ApproverId = userChangeRequest.ApproverId;
            userPrivilege.ApproverStatusId = userChangeRequest.ApproverStatusId;
            userPrivilege.UserName = userChangeRequest.UserName;
            userPrivilege.PhoneNo = userChangeRequest.PhoneNo;
            userPrivilege.UserStatusId = userChangeRequest.UserStatusId;
            userPrivilege.UserInitials = userChangeRequest.UserInitials;
            userPrivilege.CreatedUserId = userChangeRequest.CreatedUserId;
            userPrivilege.CreatedTimeStamp = userChangeRequest.CreatedTimeStamp;
            userPrivilege.LastApprovalUserId = userChangeRequest.LastApprovalUserId;
            userPrivilege.LastApprovalTimeStamp = userChangeRequest.LastApprovalTimeStamp;
            userPrivilege.RequestType = userChangeRequest.RequestType;
            userPrivilege.OnBoardedDate = userChangeRequest.OffBoardedDate; 
            userPrivilege.UserStatusId = User_status.Active;
        }

        private async Task UpdateUserChangeRequestStatusAsync(string userId, int firmId, int? planChangeRequestId, int statusId)
        {
            var userChangeRequest = await _adatDBContext.UserChangeRequests
                .FirstOrDefaultAsync(x => x.UserId == userId && x.RequestId == firmId && x.Planchangereq == planChangeRequestId);

            if (userChangeRequest != null)
            {
                userChangeRequest.UserStatusId = statusId;
                _adatDBContext.Update(userChangeRequest);
                await _adatDBContext.SaveChangesAsync();
            }
        }


        public APIResponseDTO<List<PlanchangerequestApprovalDto>> GetAllPlanchangeRequestApprovals()
        {
            var response = new APIResponseDTO<List<PlanchangerequestApprovalDto>>();
            try
            {
                var planchangereqapproval = AutoMapping.Mapper.Map<List<PlanchangerequestApprovalDto>>(_adatDBContext.PlanchangeRequestApprovals.ToList());
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = planchangereqapproval;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }



        #endregion

        #region User Onboarding - Update
        public APIResponseDTO<string> UpdateUserRequestBulk(UpdateUserRequestWithEmailNotification userRequestWithEmailNotification)
        {
            var apiResponse = new APIResponseDTO<string>();
            string response = string.Empty;
            MasterUserApprovalStatus approvalStatus = new();
            try
            {
                //ReSumbit flow
                UserRequest? userRequestDb = new UserRequest();
                foreach (UpdateUserRequestBulkDto userReq in userRequestWithEmailNotification.updateUserRequestBulkDtos)
                {
                    int? version = 0;
                    //UPDATE USER REQUEST
                    UserRequestApproval requestApproval = new();
                    UpdateUserRequestBulkDto _userRequests = new UpdateUserRequestBulkDto();
                    userRequestDb = _adatDBContext.UserRequests.FirstOrDefault(o => o.ChildRequestId == userReq.ChildRequestId);
                    userRequestDb!.UserName = userReq!.UserName;
                    userRequestDb.UserMailId = userReq!.UserMailId;
                    userRequestDb.PhoneNo = userReq.PhoneNo;
                    userRequestDb.UserTypeId = userReq.UserTypeId;
                    userRequestDb.PrivilegeId = userReq.PrivilegeId;
                    userRequestDb.DesignationId = userReq.DesignationId;
                    userRequestDb.LastModifieduserId = userReq.LastModifiedUserId;
                    userRequestDb.ApprovalStatusId = Approval_Status.Pending;
                    userRequestDb.FirmRegistrationNumber = userReq!.FirmRegistrationNumber;
                    userRequestDb.FirmDetailsId = userReq?.FirmDetailsId;
                    _adatDBContext.UserRequests.Update(userRequestDb).Property(p => p.Id).IsModified = false;

                    //UPDATE USER REQUEST WORKLIST 
                    UserRequestWorkList? userRequesWorkList = new UserRequestWorkList();
                    userRequesWorkList = _adatDBContext.UserRequestWorkLists.FirstOrDefault(o => o.RequestId == userRequestDb.ParentRequestId);
                    userRequesWorkList.ApprovalStatusId = Approval_Status.Pending;
                    _adatDBContext.UserRequestWorkLists.Update(userRequesWorkList).Property(p => p.Id).IsModified = false;


                    //ADD USERREQUEST APPROVAL
                    UserRequestApproval? userRequestApproval = _adatDBContext.UserRequestApprovals.OrderByDescending(e => e.Versions).FirstOrDefault();
                    version = userRequestApproval!.Versions;
                    requestApproval.Versions = version + 1;
                    requestApproval.ApprovalUserId = userRequestDb!.ApproverId;
                    requestApproval.ChildRequestId = userRequestDb.ChildRequestId;
                    requestApproval.ApprovalTimeStamp = DateTime.UtcNow;
                    requestApproval.StatusId = User_status.Pending;
                    requestApproval.Comment = userReq?.Comment;
                    
                    _adatDBContext.UserRequestApprovals.Add(requestApproval);
                    _adatDBContext.SaveChanges();
                }

                if (userRequestWithEmailNotification.EmailNotificationDto != null)
                {
                    if (userRequestDb != null && !string.IsNullOrEmpty(userRequestDb.ParentRequestId))
                        userRequestWithEmailNotification.EmailNotificationDto.MailBody = userRequestWithEmailNotification.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, userRequestDb.ParentRequestId);
                    else
                        userRequestWithEmailNotification.EmailNotificationDto.MailBody = userRequestWithEmailNotification.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, "");

                    _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(userRequestWithEmailNotification.EmailNotificationDto));
                    _adatDBContext.SaveChanges();
                }
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, Constants.UserReq_Update_Req_Suc, null);
                apiResponse.Result = response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiResponse;
        }
        public APIResponseDTO<string> UpdateUserDetails(UserDetailDto userDetailDto)
        {
            var response = new APIResponseDTO<string>();

            try
            {
                if (userDetailDto != null)
                {
                    userDetailDto.LastModifiedTimeStamp = DateTime.UtcNow;
                    _adatDBContext.UserDetails.Update(AutoMapping.Mapper.Map<UserDetail>(userDetailDto)).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();

                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.UpdateUserDetails.UOB_Upd_UserDet_Succ, null);
                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.UpdateUserDetails.UOB_Upd_UserDet_Fail, null);

                
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<GetUsersByFirmResponseDto> GetUsersByFirmId(int FirmID)
        {
            var ApiResponse = new APIResponseDTO<GetUsersByFirmResponseDto>();
            GetUsersByFirmResponseDto resp = new GetUsersByFirmResponseDto();
            try
            {
                var response = _adatDBContext.UserPrivileges.Where(o => o.RequestId == FirmID).ToList();

                ApiResponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.SuccessCode, null, null);
                resp.userPrivileges = AutoMapping.Mapper.Map<List<UserPrivilegesDto>>(response);
                ApiResponse.Result = resp;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                ApiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return ApiResponse;
        }

        public APIResponseDTO<GetUsersByFirmResponseDto> GetActiveUsersDetailsByFirmId(int FirmID)
        {
            var ApiResponse = new APIResponseDTO<GetUsersByFirmResponseDto>();
            GetUsersByFirmResponseDto resp = new GetUsersByFirmResponseDto();
            try
            {
                var MasterPrivileages = _adatDBContext.MasterPrivileges.ToList();
                var MasterDesignation = _adatDBContext.MasterDesignations.ToList();
                var MasterUserTypes = _adatDBContext.MasterUserTypes.ToList();
                var MasterService = _adatDBContext.MasterServices.ToList();
                var response = _adatDBContext.UserPrivileges.Where(o => o.RequestId == FirmID && o.UserStatusId == User_status.Active).ToList();

                ApiResponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.SuccessCode, null, null);
                resp.userPrivileges = AutoMapping.Mapper.Map<List<UserPrivilegesDto>>(response);
                foreach (var item in resp.userPrivileges)
                {
                    item.Privilege = MasterPrivileages.Where(x => x.Id == item.PrivilegeId).FirstOrDefault().Adatprivileges;
                    item.Designation = MasterDesignation.Where(x => x.Id == item.DesignationId).FirstOrDefault().Designation;
                    item.UserTypeName = MasterUserTypes.Where(x => x.Id == item.UserTypeId).FirstOrDefault().Type;
                    item.SubscriptionCategory = MasterService.Where(x => x.Id == item.ServiceId).FirstOrDefault().ServiceName;
                }
                ApiResponse.Result = resp;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                ApiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return ApiResponse;
        }

        public APIResponseDTO<GetUsersByFirmResponseDto> GetAllUsersDetailsByFirmId(int FirmID)
        {
            var ApiResponse = new APIResponseDTO<GetUsersByFirmResponseDto>();
            GetUsersByFirmResponseDto resp = new GetUsersByFirmResponseDto();
            try
            {

                var isplanchnagedetails = _adatDBContext.AuditFirmServices.Where(x => x.AuditFirmDetailsId == FirmID && (x.ServiceStatusId == Approval_Status.Pending || x.ServiceStatusId == Approval_Status.Cancelled)).Select(x => x.MasterServiceId).ToList();

                var service = _adatDBContext.AuditFirmServices.Where(x => x.AuditFirmDetailsId == FirmID).ToList();

                var MasterPrivileages = _adatDBContext.MasterPrivileges.ToList();
                var MasterDesignation = _adatDBContext.MasterDesignations.ToList();
                var MasterUserTypes = _adatDBContext.MasterUserTypes.ToList();
                var MasterService = _adatDBContext.MasterServices.ToList();

                var response = _adatDBContext.UserPrivileges.Where(o => o.RequestId == FirmID).ToList();

                resp.userPrivileges = AutoMapping.Mapper.Map<List<UserPrivilegesDto>>(response);
                if (resp.userPrivileges != null)
                {
                    ApiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.SuccessCode, ToastMessagesConstants.GetAllUsersDetailsByFirmId.UOB_UserDet_Suc, null);

                    foreach (var item in resp.userPrivileges)
                    {
                        item.Privilege = MasterPrivileages.Where(x => x.Id == item.PrivilegeId).FirstOrDefault().Adatprivileges;
                        item.Designation = MasterDesignation.Where(x => x.Id == item.DesignationId).FirstOrDefault().Designation;
                        item.UserTypeName = MasterUserTypes.Where(x => x.Id == item.UserTypeId).FirstOrDefault().Type;
                        item.SubscriptionCategory = MasterService.Where(x => x.Id == item.ServiceId).FirstOrDefault()?.ServiceName;
                    }
                    if (isplanchnagedetails.Count <= 1)
                    {
                        resp.IsPlanChange = false;
                    }
                    else
                    {
                        resp.IsPlanChange = true;
                    }

                    if (service != null)
                    {
                        var masterServiceIds = service.Select(a => a.MasterServiceId).Distinct().ToList();

                        var serviceNames = _adatDBContext.MasterServices
                            .Where(x => masterServiceIds.Contains(x.Id))
                            .Select(x => new { x.Id, x.ServiceName })
                            .ToList();
                        resp.serviceDtos = service.Select(service => new ServiceDto
                        {
                            serviceId = service.MasterServiceId,
                            serviceName = serviceNames.FirstOrDefault(x => x.Id == service.MasterServiceId)?.ServiceName,
                            subscriptionLimit = service.UserSubscriptionLimit,
                            consumptionLimit = service.ConsumedLimit,
                            blockedLimit = service.BlockedLimit

                        }).ToList();
                    }


                }

                else
                {
                    ApiResponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.BadRequestCode, ToastMessagesConstants.GetAllUsersDetailsByFirmId.UOB_UserDet_NotFound_Fail, null);
                }
                ApiResponse.Result = resp;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                ApiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return ApiResponse;
        }


        #endregion
        public APIResponseDTO<IsUserReqListValidResponse> isUserReqListValidorNot(UserChangeReqlistDto userChangeReqlist, out int reqPlanACount, out int reqPlanBCount)
        {
            var response = new APIResponseDTO<IsUserReqListValidResponse>();
            var IsResult = new IsUserReqListValidResponse();
            try
            {


                
                response.Result = isUserReqListValid(userChangeReqlist, out reqPlanACount, out reqPlanBCount);
                IsResult.IsUserReqListValid = response.Result.IsUserReqListValid;
                IsResult.Messages = response.Result.Messages;
                if (!IsResult.IsUserReqListValid)
                {

                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, IsResult.Messages, null);
                    response.Result = IsResult;
                }
                else
                {
                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, IsResult.Messages, null);
                    response.Result = IsResult;

                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
                reqPlanACount = 0;
                reqPlanBCount = 0;
            }
            return response;
        }
        public IsUserReqListValidResponse isUserReqListValid(UserChangeReqlistDto userChangeReqlist, out int reqPlanACount, out int reqPlanBCount)
        {
            var IsUserreqList = new IsUserReqListValidResponse();
            var isUserReqListValid = true;

            var userlimit = _adatDBContext.AuditFirmServices.Where(x => x.AuditFirmDetailsId == userChangeReqlist.FirmId).ToList();

            var userlimit_A = userlimit.Where(x => x.MasterServiceId == ServiceIdConstants.PlanAServiceId).FirstOrDefault();

            var userlimit_B = userlimit.Where(x => x.MasterServiceId == ServiceIdConstants.PlanBServiceId).FirstOrDefault();


            reqPlanACount = userChangeReqlist.UserReqDetils.Count(x => x.ToPlan == ServiceIdConstants.PlanAServiceId);

            reqPlanBCount = userChangeReqlist.UserReqDetils.Count(x => x.ToPlan == ServiceIdConstants.PlanBServiceId);

            var Totalconsume_A = userlimit_A?.ConsumedLimit ?? 0;
            var Totalconsume_B = userlimit_B?.ConsumedLimit ?? 0;

            var Totallimit_A = userlimit_A?.UserSubscriptionLimit ?? 0;
            var Totallimit_B = userlimit_B?.UserSubscriptionLimit ?? 0;

            var pendingPlanA = _adatDBContext.PlanChangeRequests.Where(x => x.FirmId == userChangeReqlist.FirmId && x.Status == Constants.Pending && x.Type == CreateOrUpdatePlanChangeRequestApprovalConstants.Planchangerequest).ToList();

            var pendingplanAlist = _adatDBContext.UserPlanChangeLists.Where(x => pendingPlanA.Contains(x.PlanChangeReq) && x.Status == Constants.Pending && x.ToPlan == ServiceIdConstants.PlanAServiceId).ToList();

            var pendingPlanB = _adatDBContext.PlanChangeRequests.Where(x => x.FirmId == userChangeReqlist.FirmId && x.Status == Constants.Pending && x.Type == CreateOrUpdatePlanChangeRequestApprovalConstants.Planchangerequest).ToList();

            var pendingplanBlist = _adatDBContext.UserPlanChangeLists.Where(x => pendingPlanB.Contains(x.PlanChangeReq) && x.Status == Constants.Pending && x.ToPlan == ServiceIdConstants.PlanBServiceId).ToList();

            var pendingPlanACount = pendingPlanA.Count();
            var pendingPlanBCount = pendingPlanB.Count();


            isUserReqListValid = ((Totalconsume_A - reqPlanBCount) + reqPlanACount + pendingPlanACount <= Totallimit_A) && ((Totalconsume_B - reqPlanACount) + reqPlanBCount + pendingPlanBCount <= Totallimit_B);
            if (!isUserReqListValid)
            {
                IsUserreqList = new IsUserReqListValidResponse
                {
                    IsUserReqListValid = false,
                    Messages = ToastMessagesConstants.IsUserReqListValid.UOB_IsUserReq_Invalid
                };

            }
            else if (!((Totalconsume_A - reqPlanBCount) + reqPlanACount + pendingPlanACount <= Totallimit_A))
            {
                IsUserreqList = new IsUserReqListValidResponse
                {
                    IsUserReqListValid = false,
                    Messages = ToastMessagesConstants.IsUserReqListValid.UOB_IsUserReq_AInvalid
                };
            }
            else if (!((Totalconsume_B - reqPlanACount) + reqPlanBCount + pendingPlanBCount <= Totallimit_B))
            {
                IsUserreqList = new IsUserReqListValidResponse
                {
                    IsUserReqListValid = false,
                    Messages = ToastMessagesConstants.IsUserReqListValid.UOB_IsUserReq_BInvalid
                };
            }
            else
            {
                IsUserreqList = new IsUserReqListValidResponse
                {
                    IsUserReqListValid = true,
                    Messages = ToastMessagesConstants.IsUserReqListValid.UOB_IsUserreq_Valid
                };

            }


            if (IsUserreqList.IsUserReqListValid)
            {
                foreach (var ser in userlimit)
                {
                    if (ser.MasterServiceId == ServiceIdConstants.PlanAServiceId)
                        ser.BlockedLimit = reqPlanACount;
                    else if (ser.MasterServiceId == ServiceIdConstants.PlanBServiceId)
                        ser.BlockedLimit = reqPlanBCount;
                }
                _adatDBContext.AuditFirmServices.UpdateRange(userlimit);
                _adatDBContext.SaveChanges();
            }

            return IsUserreqList;

        }



        public APIResponseDTO<GetUsersByFirmResponseDto> GetActiveUsersDetailsAndMarkforChangesByFirmId(int FirmID)
        {
            var ApiResponse = new APIResponseDTO<GetUsersByFirmResponseDto>();
            GetUsersByFirmResponseDto resp = new GetUsersByFirmResponseDto();
            try
            {
                var MasterPrivileages = _adatDBContext.MasterPrivileges.ToList();
                var MasterDesignation = _adatDBContext.MasterDesignations.ToList();
                var MasterUserTypes = _adatDBContext.MasterUserTypes.ToList();
                var MasterService = _adatDBContext.MasterServices.ToList();
                var response = _adatDBContext.UserPrivileges.Where(o => o.RequestId == FirmID && (o.UserStatusId == User_status.Active || o.UserStatusId == User_status.Mark_for_Changes)).ToList();

                ApiResponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.SuccessCode, null, null);
                resp.userPrivileges = AutoMapping.Mapper.Map<List<UserPrivilegesDto>>(response);
                foreach (var item in resp.userPrivileges)
                {
                    item.Privilege = MasterPrivileages.Where(x => x.Id == item.PrivilegeId).FirstOrDefault().Adatprivileges;
                    item.Designation = MasterDesignation.Where(x => x.Id == item.DesignationId).FirstOrDefault().Designation;
                    item.UserTypeName = MasterUserTypes.Where(x => x.Id == item.UserTypeId).FirstOrDefault().Type;
                    item.SubscriptionCategory = MasterService.Where(x => x.Id == item.ServiceId).FirstOrDefault().ServiceName;
                }
                ApiResponse.Result = resp;
                
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                ApiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.InternalServerErrorCode, null, ex.Message);

              
            }
            return ApiResponse;
        }


        public APIResponseDTO<UpdateUserRequestDto> UpdateUserRequestbyId(UpdateUserRequestDto updateUserRequestDto)
        {
            var Apiresponse = new APIResponseDTO<UpdateUserRequestDto>();
            try
            {
                if (updateUserRequestDto != null)
                {
                    var userdetails = _adatDBContext.UserPrivileges.Where(x => x.Id == updateUserRequestDto.Id).FirstOrDefault();

                    var userserviceid = _adatDBContext.UserDetails.Where(x => x.UserMailId == updateUserRequestDto.userMailId).FirstOrDefault();
                    if (userdetails != null)
                    {
                        updateUserRequestDto.LastModifiedTimeStamp = DateTime.UtcNow;
                        userdetails.CreatedUserId = updateUserRequestDto.createdUserId;
                        userdetails.UserName = updateUserRequestDto.userName;
                        userdetails.PhoneNo = updateUserRequestDto.PhoneNo;
                        userdetails.UserTypeId = updateUserRequestDto.userTypeId;
                        userdetails.PrivilegeId = updateUserRequestDto.privilegeId;
                        userdetails.DesignationId = updateUserRequestDto.designationId;
                        userdetails.UserInitials = updateUserRequestDto.UserInitials;
                        userdetails.ServiceId = updateUserRequestDto.serviceId;
                        userdetails.ApproverId = updateUserRequestDto.approverId;
                        userdetails.RequestId = updateUserRequestDto.firmDetailId;
                        userdetails.LastModifiedUserId = updateUserRequestDto.LastModifiedUserid;

                        _adatDBContext.UserPrivileges.Update(userdetails).Property(p => p.Id).IsModified = false;
                        _adatDBContext.SaveChanges();

                        userserviceid.ServiceId = updateUserRequestDto.serviceId;

                        _adatDBContext.UserDetails.Update(userserviceid).Property(p => p.Id).IsModified = false;
                        _adatDBContext.SaveChanges();


                        Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, ToastMessagesConstants.UpdateUserDetails.UOB_Upd_UserDet_Succ, null);
                        
                    }
                    else
                        Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.BadRequestCode, ToastMessagesConstants.UpdateUserDetails.UOB_Upd_UserDet_Fail, null);
                }

            }
            catch (Exception ex)
            {

                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return Apiresponse;
        }

        public APIResponseDTO<bool> ValidateUserEmailID(string emailId, int firmId)
        {
            var response = new APIResponseDTO<bool>();
            try
            {
                // Check if the email exists in UserPrivileges, excluding the current record if applicable
                var isEmailInUserPrivileges = _adatDBContext.UserPrivileges
                                                .Any(x => x.RequestId == firmId
                                                && x.UserId == emailId
                                                && (x.UserStatusId == User_status.Active ||
                                                x.UserStatusId == User_status.Mark_for_Changes ||
                                                x.UserStatusId == User_status.Mark_for_Offboarding));

                // Check if the email exists in UserRequests
                var isEmailInUserRequests = _adatDBContext.UserRequests
                    .Any(x => x.FirmDetailsId == firmId && x.UserMailId  == emailId && (x.ApprovalStatusId == Approval_Status.Pending ||
                                                x.ApprovalStatusId == Approval_Status.SentBack));

                // Return false if the  email exists in either UserPrivileges or UserRequests
                if (isEmailInUserPrivileges || isEmailInUserRequests)
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = false;
                }
                else
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = true;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<bool> ValidateUserPhone(string phoneno, int firmId, int id)
        {
            var response = new APIResponseDTO<bool>();
            try
            {
                // Check if the phone number exists in UserPrivileges, excluding the current record if applicable
                var isPhoneInUserPrivileges = _adatDBContext.UserPrivileges
                    .Any(x => x.RequestId == firmId && x.Id != id
                              && x.PhoneNo == phoneno
                              && (x.UserStatusId == User_status.Active ||
                                  x.UserStatusId == User_status.Mark_for_Changes ||
                                  x.UserStatusId == User_status.Mark_for_Offboarding));

                // Check if the phone number exists in UserRequests
                var isPhoneInUserRequests = _adatDBContext.UserRequests
                    .Any(x => x.FirmDetailsId == firmId && x.PhoneNo == phoneno &&(x.ApprovalStatusId == Approval_Status.Pending ||
                                  x.ApprovalStatusId == Approval_Status.SentBack));

                // Return false if the phone number exists in either UserPrivileges or UserRequests
                if (isPhoneInUserPrivileges || isPhoneInUserRequests)
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = false;
                }
                else
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = true;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }


        public APIResponseDTO<string> CreateOrUpdateBulkUserChangeRequest(BulkUserChangeRequestDto bulkUser)
        {
            var response = new APIResponseDTO<string>();
            try
            {

                if (bulkUser.Id == 0)
                {

                    var exitingPlanChangeCode = _adatDBContext.PlanChangeRequests
                                       .Where(x => x.FirmId == bulkUser.FirmId && x.Code.StartsWith("CHNG_"))
                                       .OrderByDescending(x => x.Code)
                                       .Select(x => x.Code)
                                       .FirstOrDefault();

                    var newNumber = 0;
                    if (exitingPlanChangeCode != null)
                        if (int.TryParse(exitingPlanChangeCode.Split('_')[1], out int parsedNumber))
                            newNumber = parsedNumber;

                    string newCode = $"CHNG_{(newNumber + 1).ToString().PadLeft(6, '0')}";

                    //create new record in the planchage request table 
                    var newUserChageRequest = new PlanChangeRequest
                    {
                        FirmId = bulkUser.FirmId,
                        Status = bulkUser.Status,
                        CreatedBy = bulkUser.CreatedBy,
                        ApprovedBy = bulkUser.ApprovedBy,
                        Type = bulkUser.RequestType,
                        Code = newCode,
                        CreatedDateTime = DateTime.UtcNow,
                        Reason = bulkUser.Reason,
                    };
                    _adatDBContext.PlanChangeRequests.Add(newUserChageRequest);
                    _adatDBContext.SaveChanges();

                    bulkUser.Id = newUserChageRequest.Id;

                    if (bulkUser.UserChangeRequests.Any())
                    {
                        //add user details to user change request table 
                        foreach (var userReqDetails in bulkUser.UserChangeRequests)
                        {
                            var newUserChangeRequest = new UserChangeRequest
                            {
                                UserId = userReqDetails.UserId,
                                PrivilegeId = userReqDetails.PrivilegeId,
                                RequestType = userReqDetails.RequestType,
                                RequestId = userReqDetails.RequestId,
                                UserTypeId = userReqDetails.UserTypeId,
                                OffBoardingReason = userReqDetails.OffBoardingReason,
                                CreatedUserId = bulkUser.CreatedBy,
                                CreatedTimeStamp = DateTime.UtcNow,
                                UserName = userReqDetails.UserName,
                                ApproverStatusId = bulkUser.Status,
                                ApproverId = bulkUser.ApprovedBy,
                                PhoneNo = userReqDetails.PhoneNo,
                                DesignationId = userReqDetails.DesignationId,
                                UserStatusId = userReqDetails.Status,
                                UserInitials = userReqDetails.UserInitials,
                                ServiceId = userReqDetails.ServiceId,
                                OnBoardedDate = userReqDetails.onBoardedDate,
                                OffBoardedDate = userReqDetails.offBoardedDate,
                                Planchangereq = bulkUser.Id,
                            };

                            _adatDBContext.UserChangeRequests.Add(newUserChangeRequest);
                            _adatDBContext.SaveChanges();

                            var userPrivilege = _adatDBContext.UserPrivileges
                                        .FirstOrDefault(p => p.UserId == userReqDetails.UserId && p.RequestId == bulkUser.FirmId);
                            if (userPrivilege != null)
                            {
                                userPrivilege.UserStatusId = User_status.Mark_for_Changes;
                                _adatDBContext.UserPrivileges.Update(userPrivilege);
                                _adatDBContext.SaveChanges();
                            }
                        }
                    }

                    

                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, MessageConstant.CreateBlukUserRequestSuccess);
                }
                else
                {
                    var exitingUserRequest = _adatDBContext.PlanChangeRequests
                                                    .FirstOrDefault(x => x.Id == bulkUser.Id);
                    if(exitingUserRequest != null)
                    {
                        // Update existing user change requests

                        foreach (var updateUserReqDetails in bulkUser.UserChangeRequests)
                        {
                            var extingUserReqDetail = _adatDBContext.UserChangeRequests
                                                    .FirstOrDefault(x => x.Id == updateUserReqDetails.Id);
                            if (extingUserReqDetail != null)
                            {
                                extingUserReqDetail.UserId = updateUserReqDetails.UserId;
                                extingUserReqDetail.RequestId = updateUserReqDetails.RequestId;
                                extingUserReqDetail.PrivilegeId = updateUserReqDetails.PrivilegeId;
                                extingUserReqDetail.RequestType = updateUserReqDetails.RequestType;
                                extingUserReqDetail.UserTypeId = updateUserReqDetails.UserTypeId;
                                extingUserReqDetail.LastModifiedTimeStamp = DateTime.UtcNow;
                                extingUserReqDetail.ApproverId = bulkUser.ApprovedBy;
                                extingUserReqDetail.ApproverStatusId = bulkUser.Status;
                                extingUserReqDetail.UserStatusId = updateUserReqDetails.Status;
                                extingUserReqDetail.UserName = updateUserReqDetails.UserName;
                                extingUserReqDetail.UserInitials = updateUserReqDetails.UserInitials;
                                extingUserReqDetail.PhoneNo = updateUserReqDetails.PhoneNo;
                                extingUserReqDetail.DesignationId = updateUserReqDetails.DesignationId;
                                extingUserReqDetail.OnBoardedDate = updateUserReqDetails.onBoardedDate;
                                extingUserReqDetail.OffBoardedDate = updateUserReqDetails.offBoardedDate;
                                extingUserReqDetail.OffBoardingReason = updateUserReqDetails.OffBoardingReason;
                                extingUserReqDetail.ServiceId = updateUserReqDetails.ServiceId;
                            };
                            _adatDBContext.UserChangeRequests.Update(extingUserReqDetail);
                            _adatDBContext.SaveChanges();

                            var userPrivilege = _adatDBContext.UserPrivileges
                                                .FirstOrDefault(p => p.UserId == updateUserReqDetails.UserId && p.RequestId == bulkUser.FirmId);
                            if (userPrivilege != null)
                            {
                                userPrivilege.UserStatusId = User_status.Mark_for_Changes;
                                _adatDBContext.UserPrivileges.Update(userPrivilege);
                                _adatDBContext.SaveChanges();
                            }

                            //Resubmit flow - comments and other details are caputered here
                            AddUserChangeRequestApprovalForResubmit(bulkUser, userPrivilege.UserName);

                        }

                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, MessageConstant.UpdateBlukUserRequestSuccess);
                    }

                    else
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, MessageConstant.UserChangeRequestNotFound);

                }

                if (bulkUser.EmailNotification != null && bulkUser.EmailNotification.MailTo != null)
                {

                    var emailNotification = new EmailNotification
                    {
                        MailTo = bulkUser.EmailNotification.MailTo,
                        MailCc = bulkUser.EmailNotification.MailCc,
                        MailBcc = bulkUser.EmailNotification.MailBcc,
                        MailSubject = bulkUser.EmailNotification.MailSubject,
                        MailBody = bulkUser.EmailNotification.MailBody,
                        CreatedTimeStamp = DateTime.UtcNow,
                        IsEmailSent = bulkUser.EmailNotification.IsEmailSent
                    };
                    _adatDBContext.EmailNotifications.Add(emailNotification);
                    _adatDBContext.SaveChanges();
                }

            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;

        }

        private void AddUserChangeRequestApprovalForResubmit(BulkUserChangeRequestDto bulkUser, string userName)
        {
            try
            {
                var topVersionDetails = _adatDBContext.PlanchangeRequestApprovals.OrderByDescending(x => x.Versions)
                                        .FirstOrDefault(x => x.PlanchangeRequestId == bulkUser.Id);
                var planchangeRequestApproval = new PlanchangeRequestApproval
                {
                    PlanchangeRequestId = bulkUser.Id,
                    ApprovalUserId = bulkUser.ApprovedBy,
                    ApprovalTimeStamp = DateTime.UtcNow,
                    Versions = topVersionDetails != null ? (Convert.ToInt32(topVersionDetails.Versions) + 1) : 1,
                    Comments = bulkUser.Reason,
                    StatusId = User_status.Pending,
                    ApprovalUserName = userName,
                };
                _adatDBContext.PlanchangeRequestApprovals.Add(planchangeRequestApproval);
                _adatDBContext.SaveChanges();

                var userPlanChageRequest = _adatDBContext.PlanChangeRequests.FirstOrDefault(x => x.CreatedBy == bulkUser.CreatedBy && x.FirmId == bulkUser.FirmId && x.Code == bulkUser.Code);
                if (userPlanChageRequest != null)
                {
                    userPlanChageRequest.Status = User_status.Pending;
                    _adatDBContext.Entry(userPlanChageRequest).State = EntityState.Modified;
                    _adatDBContext.SaveChanges();
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        public class ExcelData
        {
            public string Value { get; set; }
            public string Address { get; set; }
        }

        public class BadRequestException : Exception
        {
            public BadRequestException() : base("Bad request exception occurred!") { }

            public BadRequestException(string message) : base(message) { }

            public BadRequestException(string message, Exception innerException) : base(message, innerException) { }
        }


    }
}


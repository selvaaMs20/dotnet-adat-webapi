using ADATAuditProcessApp.Mapper;
using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Repository.Definitions;
using SampleProjectAPI.Models;
using Newtonsoft.Json;
using System.Buffers.Text;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using ADATAuditProcessApp.Helper.Interface;
using Azure;
using ADAT.Domain.DBModels;
using ADAT.Application.APIModels;
using ADAT.Application.Helper;
using Microsoft.SharePoint.Client;
using Microsoft.ProjectServer.Client;
using static ADAT.Application.Helper.ToastMessagesConstants;
using ADAT.Application.APIModels.UserOnboarding;
using System.Linq;
using AngleSharp.Io;

namespace ADATAuditProcessApp.Repository
{
    public class TandFAdminRepository : ITandFAdminRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly AppSettings _appSettings;
        public SharePointHelper sharePointHelper;
        private IUserOnBoardRepository userOnBoardRepository;
        private ICommonService _commonService;
        private ICommonRepository _commonRepository;
        public TandFAdminRepository(IUserOnBoardRepository _userOnBoardRepository, ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, IOptions<AppSettings> appSettings, ICommonService commonService, ICommonRepository commonRepository)// IConfiguration configuration)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _appSettings = appSettings.Value;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            sharePointHelper = new SharePointHelper(_aPIErrorHelper, _appSettings);
            userOnBoardRepository = _userOnBoardRepository;
            _commonService = commonService;
            _commonRepository = commonRepository;
        }

        #region TandF - Get     
        public APIResponseDTO<AuditAndNetworkFirmRequestsDto> GetAuditAndNetworkFirmRequests()
        {
            var response = new APIResponseDTO<AuditAndNetworkFirmRequestsDto>();
            try
            {
                AuditAndNetworkFirmRequestsDto auditAndNetworkFirmRequestsDto = new();
                auditAndNetworkFirmRequestsDto.AuditFirmRequestDtos = new List<AuditFirmRequestDto>();
                auditAndNetworkFirmRequestsDto.NetworkFirmRequestDtos = new List<NetworkFirmRequestDtoWithUserDetails>();
                auditAndNetworkFirmRequestsDto.AuditFirmDetailResponseDtos = new List<AuditFirmDetailDto>();

                var auditFirmReq = _adatDBContext.AuditFirmRequests.ToList();
                if (auditFirmReq != null)
                    auditAndNetworkFirmRequestsDto.AuditFirmRequestDtos.AddRange(AutoMapping.Mapper.Map<List<AuditFirmRequestDto>>(auditFirmReq));

                var networkFirmReq = _adatDBContext.NetworkFirmRequests.ToList();
                if (networkFirmReq != null)
                    auditAndNetworkFirmRequestsDto.NetworkFirmRequestDtos.AddRange(AutoMapping.Mapper.Map<List<NetworkFirmRequestDtoWithUserDetails>>(networkFirmReq));

                var lastReapprovalIds = _adatDBContext.AuditFirmDetailsReapprovals
                       .GroupBy(x => x.AuditFirmDetailsId)
                       .Select(g => new
                       {
                           AuditFirmDetailsId = g.Key,
                           LastReapprovalId = g.OrderByDescending(x => x.Id).Select(x => x.Id).FirstOrDefault()
                       })
                      .ToList();



                var auditfirmdetails = _adatDBContext.AuditFirmDetails
                    .Where(x => lastReapprovalIds.Select(y => y.AuditFirmDetailsId).Contains(x.Id))
                    .ToList();

                if (auditfirmdetails != null)
                {
                    foreach (var reapprovalId in lastReapprovalIds)
                    {
                        var auditfirmDetails = auditfirmdetails.FirstOrDefault(x => x.Id == reapprovalId.AuditFirmDetailsId);
                        var status = _adatDBContext.AuditFirmDetailsReapprovals.Where(x => x.Id == reapprovalId.LastReapprovalId).Select(x => x.StatusId).FirstOrDefault();
                        if (auditfirmDetails != null)
                        {
                            var auditFirmDetailDto = AutoMapping.Mapper.Map<AuditFirmDetailDto>(auditfirmDetails);
                            auditFirmDetailDto.Id = reapprovalId.LastReapprovalId;
                            auditFirmDetailDto.FirmCode = auditfirmDetails.FirmCode;
                            auditFirmDetailDto.Aqmmscore = auditfirmDetails.Aqmmscore;
                            auditFirmDetailDto.Address1 = auditfirmDetails.Address1;
                            auditFirmDetailDto.Address2 = auditfirmDetails.Address2;
                            auditFirmDetailDto.CreatedUserId = auditfirmDetails.CreatedUserId;
                            auditFirmDetailDto.CreatedTimeStamp = auditfirmDetails.CreatedTimeStamp;
                            auditFirmDetailDto.LastApprovalUserId = auditfirmDetails.LastModifiedUserId;
                            auditFirmDetailDto.LastModifiedTimeStamp = auditfirmDetails.LastModifiedTimeStamp;
                            auditFirmDetailDto.LastApprovalTimeStamp = auditfirmDetails.LastApprovalTimeStamp;
                            auditFirmDetailDto.LastApprovalUserId = auditfirmDetails.LastApprovalUserId;
                            auditFirmDetailDto.CreatedUserName = auditfirmDetails.CreatedUserName;
                            auditFirmDetailDto.LastModifiedUserName = auditfirmDetails.LastModifiedUserName;
                            auditFirmDetailDto.FirmResgistrationCertificate = auditfirmDetails.FirmResgistrationCertificate;
                            auditFirmDetailDto.AuditFirmDetailsId = auditfirmDetails.Id;
                            auditFirmDetailDto.LastApprovalUserName = _adatDBContext.UserPrivileges.Where(x => x.UserId == auditFirmDetailDto.LastApprovalUserId).Select(x => x.UserName).FirstOrDefault();
                            auditFirmDetailDto.ApprovalUserName = _adatDBContext.UserPrivileges.Where(x => x.UserId == auditFirmDetailDto.LastApprovalUserId).Select(x => x.UserName).FirstOrDefault();
                            auditFirmDetailDto.StatusId = status;


                            auditAndNetworkFirmRequestsDto.AuditFirmDetailResponseDtos.Add(auditFirmDetailDto);
                        }
                    }
                }

                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = auditAndNetworkFirmRequestsDto;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<TandFAdminRequestDto> GetTandFRequestByUrlID(Guid urlId, string emailId)
        {
            var response = new APIResponseDTO<TandFAdminRequestDto>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<TandFAdminRequestDto>(_adatDBContext.TandFadminRequests.Where(p => p.Urlid == urlId && p.FirmConMailId.ToLower() == emailId.ToLower()).ToList().FirstOrDefault());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public List<TandFAdminRequestDto> GetAllTandFRequest()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<TandFAdminRequestDto>>(_adatDBContext.TandFadminRequests.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        public List<TandFAdminRequestDto> GetInitiatedTandFRequests()
        {
            try
            {

                var resp = AutoMapping.Mapper.Map<List<TandFAdminRequestDto>>(_adatDBContext.TandFadminRequests.ToList().Where(p => p.IsRequestSubmitted == false).ToList());

                foreach (var items in resp)
                    items.FormattedCreatedTimeStamp = Common.ConvertDateToString(items.CreatedTimeStamp);

                return resp;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        public List<UserDetailDto> GetUserDetails()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<UserDetailDto>>(_adatDBContext.UserDetails.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        public List<AuditFirmRequestDto> GetAllAuditFirmRequest()
        {
            try
            {
                List<AuditFirmRequestDto> auditFirmRequests = AutoMapping.Mapper.Map<List<AuditFirmRequestDto>>(_adatDBContext.AuditFirmRequests.ToList());

                return auditFirmRequests;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public string GetAuditFirmRequestByMailId(string MailId)
        {
            try
            {
                var resp = _adatDBContext.AuditFirmRequests.Where(p => p.TfuserId == MailId).ToList().LastOrDefault();
                return resp.AfurlId.ToString();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public List<AuditFirmRequest> GetAllAFRequests()
        {
            try
            {
                return _adatDBContext.AuditFirmRequests.ToList(); 
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<AuditFirmRequestWithServices> GetAuditFirmRequestByUrlId(string urlId)
        {
            var response = new APIResponseDTO<AuditFirmRequestWithServices>();
            try
            {

                AuditFirmRequestWithServices auditFirmRequestWithServices = new AuditFirmRequestWithServices();

                if (!string.IsNullOrEmpty(urlId))
                {
                    auditFirmRequestWithServices.AuditFirmRequestDto = AutoMapping.Mapper.Map<List<AuditFirmRequestDto>>(_adatDBContext.AuditFirmRequests.Where(o => o.AfurlId.ToString() == urlId).ToList());

                    foreach (AuditFirmRequestDto auditFirmRequests in auditFirmRequestWithServices.AuditFirmRequestDto)
                    {
                        auditFirmRequestWithServices.AuditFirmRequestApprovalDtos = AutoMapping.Mapper.Map<List<AuditFirmRequestApprovalDto>>(_adatDBContext.AuditFirmRequestApprovals.ToList().Where(p => p.AuditFirmRequestId == auditFirmRequests.Id).ToList());

                        if (auditFirmRequestWithServices.AuditFirmRequestApprovalDtos.Count() > 1)
                        {
                            auditFirmRequestWithServices.AuditFirmServiceDto = new List<AuditFirmServiceDto>();

                            if (auditFirmRequests.Service1 != null)
                            {
                                AuditFirmServiceDto auditFirmService = new AuditFirmServiceDto();
                                auditFirmService.ServiceStatusId = auditFirmRequests.Service1StatusId;
                                auditFirmService.ServiceRenewalDueDate = auditFirmRequests.Service1RenewalDueDate;
                                auditFirmService.MasterServiceId = auditFirmRequests.Service1;
                                auditFirmService.ServiceStartDate = auditFirmRequests.Service1StartDate;
                                auditFirmService.UserSubscriptionLimit = auditFirmRequests.Service1SubLimit;
                                auditFirmRequestWithServices.AuditFirmServiceDto.Add(auditFirmService);
                            }

                            if (auditFirmRequests.Service2 != null)
                            {
                                AuditFirmServiceDto auditFirmService = new AuditFirmServiceDto();
                                auditFirmService.ServiceStatusId = auditFirmRequests.Service2StatusId;
                                auditFirmService.ServiceRenewalDueDate = auditFirmRequests.Service2RenewalDueDate;
                                auditFirmService.MasterServiceId = auditFirmRequests.Service2;
                                auditFirmService.ServiceStartDate = auditFirmRequests.Service2StartDate;
                                auditFirmService.UserSubscriptionLimit = auditFirmRequests.Service2SubLimit;
                                auditFirmRequestWithServices.AuditFirmServiceDto.Add(auditFirmService);
                            }

                            if (auditFirmRequests.Service3 != null)
                            {
                                AuditFirmServiceDto auditFirmService = new AuditFirmServiceDto();
                                auditFirmService.ServiceStatusId = auditFirmRequests.Service3StatusId;
                                auditFirmService.ServiceRenewalDueDate = auditFirmRequests.Service3RenewalDueDate;
                                auditFirmService.MasterServiceId = auditFirmRequests.Service3;
                                auditFirmService.ServiceStartDate = auditFirmRequests.Service3StartDate;
                                auditFirmService.UserSubscriptionLimit = auditFirmRequests.Service3SubLimit;

                                auditFirmRequestWithServices.AuditFirmServiceDto.Add(auditFirmService);
                            }
                        }
                    }
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = auditFirmRequestWithServices;
                
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;


        }

        public APIResponseDTO<List<AuditFirmRequestBaseDto>> GetAuditFirmRequestByFirmId(int firmId)
        {
            var response = new APIResponseDTO<List<AuditFirmRequestBaseDto>>();
            try
            {

                List<AuditFirmRequestBaseDto> auditFirmRequestBaseDtos = new List<AuditFirmRequestBaseDto>();

                var auditFirmRequests = _adatDBContext.AuditFirmRequests.Where(p => p.Id == firmId).ToList();

                if (auditFirmRequests != null && auditFirmRequests.Count > 0)
                {
                    foreach (AuditFirmRequest auditFirmRequest in auditFirmRequests)
                    {
                        AuditFirmRequestBaseDto auditFirmRequestBaseDto = new AuditFirmRequestBaseDto();
                        auditFirmRequestBaseDto.AuditFirmRequestApprovalDto = new List<AuditFirmRequestApprovalDto>();
                        auditFirmRequestBaseDto.AuditFirmRequestDto = AutoMapping.Mapper.Map<AuditFirmRequestDto>(auditFirmRequest);
                        

                        var auditFirmRequestApprovals = _adatDBContext.AuditFirmRequestApprovals.Where(p => p.AuditFirmRequestId == firmId).ToList();
                        foreach (AuditFirmRequestApproval auditFirmRequestApproval in auditFirmRequestApprovals)
                        {
                            if (auditFirmRequestApproval.AuditFirmRequestId == auditFirmRequestBaseDto.AuditFirmRequestDto.Id)
                                auditFirmRequestBaseDto.AuditFirmRequestApprovalDto.Add(AutoMapping.Mapper.Map<AuditFirmRequestApprovalDto>(auditFirmRequestApproval));



                        }
                        auditFirmRequestBaseDto.AuditFirmServicesDto = GetServices(auditFirmRequest);
                        auditFirmRequestBaseDtos.Add(auditFirmRequestBaseDto);
                    }
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = auditFirmRequestBaseDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;


        }

        public List<AuditFirmRequestBaseDto> GetAuditFirmRequestByStatusId(int statusId)
        {
            try
            {

                List<AuditFirmRequestBaseDto> auditFirmRequestBaseDtos = new List<AuditFirmRequestBaseDto>();

                var auditFirmRequests = _adatDBContext.AuditFirmRequests.Where(p => p.StatusId == statusId).ToList();

                if (auditFirmRequests != null && auditFirmRequests.Count > 0)
                {
                    foreach (AuditFirmRequest auditFirmRequest in auditFirmRequests)
                    {
                        AuditFirmRequestBaseDto auditFirmRequestBaseDto = new AuditFirmRequestBaseDto();
                        auditFirmRequestBaseDto.AuditFirmRequestApprovalDto = new List<AuditFirmRequestApprovalDto>();
                        auditFirmRequestBaseDto.AuditFirmRequestDto = AutoMapping.Mapper.Map<AuditFirmRequestDto>(auditFirmRequest);
                        var auditFirmRequestApprovals = _adatDBContext.AuditFirmRequestApprovals.Where(p => p.StatusId == statusId).ToList();
                        foreach (AuditFirmRequestApproval auditFirmRequestApproval in auditFirmRequestApprovals)
                        {
                            if (auditFirmRequestApproval.AuditFirmRequestId == auditFirmRequestBaseDto.AuditFirmRequestDto.Id)
                                auditFirmRequestBaseDto.AuditFirmRequestApprovalDto.Add(AutoMapping.Mapper.Map<AuditFirmRequestApprovalDto>(auditFirmRequestApproval));

                        }
                        auditFirmRequestBaseDto.AuditFirmServicesDto = GetServices(auditFirmRequest);
                        auditFirmRequestBaseDtos.Add(auditFirmRequestBaseDto);
                    }
                }

                return auditFirmRequestBaseDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        private List<Service> GetServices(AuditFirmRequest auditFirmRequestDto)
        {
            try
            {
                List<Service> services = new List<Service>();

                var serviceList = _adatDBContext.MasterServices;

                if (auditFirmRequestDto.Service1 != null && auditFirmRequestDto.Service1 > 0)
                {
                    Service service = new Service();
                    service.Id = auditFirmRequestDto.Service1;
                    service.ServiceStartDate = auditFirmRequestDto.Service1StartDate;
                    service.ServiceRenewalDueDate = auditFirmRequestDto.Service1RenewalDueDate;
                    service.ServiceStatus = auditFirmRequestDto.Service1StatusId;
                    service.ServiceName = serviceList.Where(p => p.Id == auditFirmRequestDto.Service1).ToList().FirstOrDefault().ServiceName;
                    services.Add(service);
                }

                if (auditFirmRequestDto.Service2 != null && auditFirmRequestDto.Service2 > 0)
                {
                    Service service = new Service();
                    service.Id = auditFirmRequestDto.Service2;
                    service.ServiceStartDate = auditFirmRequestDto.Service2StartDate;
                    service.ServiceRenewalDueDate = auditFirmRequestDto.Service2RenewalDueDate;
                    service.ServiceStatus = auditFirmRequestDto.Service2StatusId;
                    service.ServiceName = serviceList.Where(p => p.Id == auditFirmRequestDto.Service2).ToList().FirstOrDefault().ServiceName;

                    services.Add(service);
                }

                if (auditFirmRequestDto.Service3 != null && auditFirmRequestDto.Service3 > 0)
                {
                    Service service = new Service();
                    service.Id = auditFirmRequestDto.Service3;
                    service.ServiceStartDate = auditFirmRequestDto.Service3StartDate;
                    service.ServiceRenewalDueDate = auditFirmRequestDto.Service3RenewalDueDate;
                    service.ServiceStatus = auditFirmRequestDto.Service3StatusId;
                    service.ServiceName = serviceList.Where(p => p.Id == auditFirmRequestDto.Service3).ToList().FirstOrDefault().ServiceName;

                    services.Add(service);
                }

                return services;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateTandFRequest(TandFAdminRequestDto tandFadminRequestDto)
        {
            try
            {
                if (tandFadminRequestDto != null)
                {
                    tandFadminRequestDto.CreatedTimeStamp = DateTime.UtcNow;
                    tandFadminRequestDto.IsRequestSubmitted = false;
                    tandFadminRequestDto.IsEmailSent = false;
                    tandFadminRequestDto.Urlid = Guid.NewGuid();
                    if (tandFadminRequestDto.RequestType.ToLower() == CreateUserRequestApprovalBulkConstants.AF.ToLower())
                    {
                        var tfReq = _adatDBContext.TandFadminRequests.Where(p => p.RequestType.ToLower() == CreateUserRequestApprovalBulkConstants.AF.ToLower()).ToList().LastOrDefault();
                        if (tfReq == null)
                        {
                            tandFadminRequestDto.RequestId = FirmIdentifiers.AuditFirmId;
                        }
                        else
                        {
                            string auditFirmRequestUniqueId = Convert.ToString(Convert.ToInt32(tfReq.RequestId.Substring(2)) + 1);
                            tandFadminRequestDto.RequestId = tfReq.RequestId.Substring(0, 2) + auditFirmRequestUniqueId;
                        }
                    }
                    else
                    {
                        var tfReq = _adatDBContext.TandFadminRequests.Where(p => p.RequestType.ToLower() == CreateUserRequestApprovalBulkConstants.NF.ToLower()).ToList().LastOrDefault();
                        if (tfReq == null)
                        {
                            tandFadminRequestDto.RequestId = FirmIdentifiers.NetworkFirmId;
                        }
                        else
                        {
                            string auditFirmRequestUniqueId = Convert.ToString(Convert.ToInt32(tfReq.RequestId.Substring(2)) + 1);
                            tandFadminRequestDto.RequestId = tfReq.RequestId.Substring(0, 2) + auditFirmRequestUniqueId;
                        }
                    }
                    var tandFadminRequestsLocal = AutoMapping.Mapper.Map<TandFadminRequest>(tandFadminRequestDto);
                    _adatDBContext.Add(tandFadminRequestsLocal);
                    _adatDBContext.SaveChanges();
                    if (tandFadminRequestsLocal.Id != 0)
                    {
                        ExternalUserAzureAdcreation externalUserAzureAdcreation = new ExternalUserAzureAdcreation();
                        externalUserAzureAdcreation.RequestType = "TF";
                        externalUserAzureAdcreation.RequestId = tandFadminRequestsLocal.Id.ToString();
                        externalUserAzureAdcreation.UserName = tandFadminRequestsLocal.FirmConUserName;
                        externalUserAzureAdcreation.UserMailId = tandFadminRequestsLocal.FirmConMailId;
                        _adatDBContext.ExternalUserAzureAdcreations.Add(externalUserAzureAdcreation);
                        _adatDBContext.SaveChanges();
                    }
                    return MessageConstant.RequestCreatedSuccessfully;
                }
                else
                    return MessageConstant.RequestCreationFailed;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        public APIResponseDTO<FirmResponse> CreateAuditFirmRequest(AuditFirmRequestBaseDto auditFirmRequestBaseDto)
        {
            var response = new APIResponseDTO<FirmResponse>();
            var resp = new FirmResponse();
            try
            {
                if (auditFirmRequestBaseDto.AuditFirmRequestDto.Service1 == null || auditFirmRequestBaseDto.AuditFirmRequestDto.Service2 == null || auditFirmRequestBaseDto.AuditFirmRequestDto.Service3 == null)
                {
                    string base64 = string.Empty;

                    if (auditFirmRequestBaseDto.AuditFirmRequestDto.UrlId != null && !string.IsNullOrEmpty(auditFirmRequestBaseDto.AuditFirmRequestDto.CreatedUserId))
                    {
                        if (auditFirmRequestBaseDto.AuditFirmRequestDto.StatusId == Constants.Initiated)
                        {
                            if (auditFirmRequestBaseDto != null && auditFirmRequestBaseDto.AuditFirmRequestDto != null)
                            {

                                var auditFirmRequestId = _adatDBContext.AuditFirmRequests.ToList().OrderBy(p => p.AuditFirmRequestId).LastOrDefault();

                                if (auditFirmRequestId == null)
                                    auditFirmRequestBaseDto.AuditFirmRequestDto.AuditFirmRequestId = FirmIdentifiers.AuditFirmId;
                                else
                                {
                                    string auditFirmRequestUniqueId = Convert.ToString(Convert.ToInt32(auditFirmRequestId.AuditFirmRequestId.Substring(2)) + 1);
                                    auditFirmRequestBaseDto.AuditFirmRequestDto.AuditFirmRequestId = auditFirmRequestId.AuditFirmRequestId.Substring(0, 2) + auditFirmRequestUniqueId;
                                }
                                auditFirmRequestBaseDto.AuditFirmRequestDto.CreatedTimeStamp = DateTime.UtcNow;
                                auditFirmRequestBaseDto.AuditFirmRequestDto.LastModifiedTimeStamp = DateTime.UtcNow;
                                base64 = auditFirmRequestBaseDto.AuditFirmRequestDto.FirmResgistrationCertificate;
                                auditFirmRequestBaseDto.AuditFirmRequestDto.FirmResgistrationCertificate = string.Empty;
                                if (!string.IsNullOrEmpty(base64))
                                {
                                    string fileName = auditFirmRequestBaseDto.AuditFirmRequestDto.FirmName + "_" + auditFirmRequestBaseDto.AuditFirmRequestDto.AuditFirmRequestId;
                                    auditFirmRequestBaseDto.AuditFirmRequestDto.Pdfurl = sharePointHelper.UploadFileInSharePointSite(base64, fileName, true);
                                    
                                }
                                auditFirmRequestBaseDto.AuditFirmRequestDto.AfurlId = Guid.NewGuid();
                                var auditFirmReq = AutoMapping.Mapper.Map<AuditFirmRequest>(auditFirmRequestBaseDto.AuditFirmRequestDto);
                                _adatDBContext.AuditFirmRequests.Add(auditFirmReq).Property(p => p.Id).IsModified = false;
                                _adatDBContext.SaveChanges();

                                ExternalUserAzureAdcreation externalUserAzureAdcreation = new ExternalUserAzureAdcreation();
                                externalUserAzureAdcreation.RequestType = CreateUserRequestApprovalBulkConstants.AF;
                                externalUserAzureAdcreation.RequestId = auditFirmReq.Id.ToString();
                                externalUserAzureAdcreation.UserName = auditFirmReq.CreatedUserName;
                                externalUserAzureAdcreation.UserMailId = auditFirmReq.CreatedUserId;
                                _adatDBContext.ExternalUserAzureAdcreations.Add(externalUserAzureAdcreation);
                                _adatDBContext.SaveChanges();


                                if (auditFirmRequestBaseDto.AuditFirmRequestDto.StatusId != Constants.Initiated)
                                {
                                    if (!string.IsNullOrEmpty(auditFirmRequestBaseDto.AuditFirmRequestDto.AuditFirmRequestId))
                                        auditFirmRequestBaseDto.EmailNotificationDto.MailBody = auditFirmRequestBaseDto.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, auditFirmRequestBaseDto.AuditFirmRequestDto.AuditFirmRequestId);
                                    else
                                        auditFirmRequestBaseDto.EmailNotificationDto.MailBody = auditFirmRequestBaseDto.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, "");
                                }


                                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateAuditFirmRequest.AFR_Create_Suc, null);
                                response.ResponseMessage = response.ResponseMessage.ToString().Replace(EngagementPlaceHolders.ContactPersonName, auditFirmRequestBaseDto.AuditFirmRequestDto.CreatedUserName.ToString());
                                response.Result = resp;
                                if (auditFirmRequestBaseDto.EmailNotificationDto != null && auditFirmRequestBaseDto.EmailNotificationDto.MailTo != null)
                                {
                                    _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(auditFirmRequestBaseDto.EmailNotificationDto));
                                    _adatDBContext.SaveChanges();
                                }

                            }
                            else
                                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateAuditFirmRequest.AFR_Create_Info_Fail, null);
                        }
                        else
                            response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateAuditFirmRequest.AFR_Create_AlreadyExist_Fail, null);
                        //resp.errorResponse = "Request already submitted";

                    }
                    else
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateAuditFirmRequest.AFR_Create_Url_Fail, null);
                    // resp.errorResponse = "URL Id or CreatedUserId is empty.";

                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateAuditFirmRequest.AF_ServiceLimit, null);


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public List<MasterService> GetMasterServices()
        {
            try
            {
                return (_adatDBContext.MasterServices.OrderBy(datalst => datalst.DisplayOrder).ToList());
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<AuditFirmWorklist> GetRequestSentWorklistByUserId(string createdUserId, string firmCode)
        {
            var response = new APIResponseDTO<AuditFirmWorklist>();
            try
            {
                AuditFirmWorklist auditFirmWorklist = new AuditFirmWorklist();
                auditFirmWorklist.userOnboarding = new List<UserRequestWorkListDto>();
                auditFirmWorklist.clientOnboarding = new List<AuditFirmClientDetailDto>();
                auditFirmWorklist.engagementOnboarding = new List<EngagementDetailsDto>();
                auditFirmWorklist.userChangRequest = new List<PlanChangeRequestsDto>();
                auditFirmWorklist.userOffBoardedDtos = new List<UserOffBoardedDto>();



                if (!string.IsNullOrEmpty(createdUserId) && !string.IsNullOrEmpty(firmCode))
                {
                    var firmDetail = _adatDBContext.AuditFirmDetails.FirstOrDefault(p => p.FirmCode == firmCode);

                    var allUserPrivilegesDetails = _commonRepository.GetAllUserPrivilegeDetailsByFirmDetailId(firmDetail!.Id);
                    var isRequestAvailable = _adatDBContext.UserRequests.Where(x => x.FirmDetailsId == firmDetail.Id).Select(x => x.ParentRequestId).ToList();
                    if (isRequestAvailable != null)
                    {

                        if (firmDetail != null && allUserPrivilegesDetails.Any())
                        {
                            var allFirmClientDetials = _adatDBContext.AuditFirmClientDetails.Include(o => o.EngagementDetails)
                                   .Where(o => o.FirmDetailsId == firmDetail!.Id).ToList();
                            var userPrivileages = allUserPrivilegesDetails.Where(x => x.RequestId == firmDetail.Id).ToList();
                            auditFirmWorklist.userOnboarding.AddRange(AutoMapping.Mapper.Map<List<UserRequestWorkListDto>>(_adatDBContext.UserRequestWorkLists.Where(o => isRequestAvailable.Contains(o.RequestId) && o.CreateUserId!.ToLower() == createdUserId.ToLower()).ToList()));

                            if (auditFirmWorklist.userOnboarding.Any())
                                auditFirmWorklist.userOnboarding.ForEach(prop =>
                                {
                                    prop.FormattedCreatedTimeStamp = Common.ConvertDateToString(prop.CreatedTimeStamp);
                                    prop.FormattedLastApprovalTimeStamp = Common.ConvertDateToString(prop.LastApprovalTimeStamp);
                                    prop.userRequests = new List<UserRequestDto>();
                                    prop.userRequests.AddRange(AutoMapping.Mapper.Map<List<UserRequestDto>>(_adatDBContext.UserRequests.Where(o => prop.RequestId == o.ParentRequestId && o.CreatedUserId.ToLower() == createdUserId.ToLower() && o.FirmDetailsId == firmDetail.Id).ToList()));
                                });

                            auditFirmWorklist.clientOnboarding.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailDto>>(allFirmClientDetials
                                    .Where(o => o.CreatedUserId!.ToLower() == createdUserId.ToLower()).ToList()));

                            if (auditFirmWorklist.clientOnboarding.Any())
                                auditFirmWorklist.clientOnboarding.ForEach(prop =>
                                {
                                    prop.ApprovalPartner = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, prop.ApprovalPartnerId!);
                                    prop.ConcurringPartner = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, prop.ConcurringPartnerId!);
                                    prop.QualityOrRiskLeader = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, prop.QualityOrRiskLeaderId!);
                                    prop.FormattedCreatedTimeStamp = Common.ConvertDateToString(prop.CreatedTimeStamp);
                                    prop.FormattedLastApprovalTimeStamp = Common.ConvertDateToString(prop.LastApprovalTimeStamp);
                                    prop.FormattedLastModifiedTimeStamp = Common.ConvertDateToString(prop.LastModifiedTimeStamp);

                                });

                            foreach (var items in allFirmClientDetials)
                            {
                                var engagementDetail = items.EngagementDetails.Where(o => o.CreatedUserId!.ToLower() == createdUserId.ToLower()).ToList();

                                if (engagementDetail.Any())
                                {
                                    auditFirmWorklist.engagementOnboarding.AddRange(AutoMapping.Mapper.Map<List<EngagementDetailsDto>>(engagementDetail));

                                    foreach (var engagement in auditFirmWorklist.engagementOnboarding)
                                    {
                                        engagement.CreatedUserDetail = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, engagement.CreatedUserId!);
                                        engagement.LastApprovalUserName = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, engagement.LastApprovalUserId!)?.UserName!;

                                    }


                                }
                            }

                            var userPlanChageRequestDetails = _adatDBContext.PlanChangeRequests.Where(x => x.CreatedBy == createdUserId && x.FirmId == firmDetail.Id).ToList();
                            if (userPlanChageRequestDetails.Any())
                            {
                                var userChageRequestDetails = userPlanChageRequestDetails.Where(x => x.Type.ToLower() == PlanChangeConstants.ChangeRequest.ToLower()).ToList();
                                if (userChageRequestDetails.Any())
                                {
                                    auditFirmWorklist.userChangRequest = AutoMapping.Mapper.Map<List<PlanChangeRequestsDto>>(userChageRequestDetails);
                                    if (userPrivileages != null)
                                        foreach (var userChangeReq in auditFirmWorklist.userChangRequest)
                                        {
                                            userChangeReq.RequestedByUserName = userPrivileages.FirstOrDefault(c => c.UserId == userChangeReq.RequestedBy)?.UserName;
                                            userChangeReq.ApprovedByUserName = userPrivileages.FirstOrDefault(c => c.UserId == userChangeReq.ApprovedBy)?.UserName;

                                        }
                                }
                                var userOffBoarded = userPlanChageRequestDetails.Where(x => x.Type.ToLower() == PlanChangeConstants.OffBoard.ToLower()).ToList();
                                if (userOffBoarded.Any())
                                {
                                    auditFirmWorklist.userOffBoardedDtos = AutoMapping.Mapper.Map<List<UserOffBoardedDto>>(userOffBoarded);
                                    if (userPrivileages != null)
                                        foreach (var userOff in auditFirmWorklist.userOffBoardedDtos)
                                        {
                                            userOff.RequestedByUserName = userPrivileages.FirstOrDefault(c => c.UserId == userOff.RequestedBy)?.UserName;
                                            userOff.ApprovedByUserName = userPrivileages.FirstOrDefault(c => c.UserId == userOff.ApprovedBy && c.RequestId == firmDetail.Id)?.UserName;

                                        }
                                }
                            }
                        }
                    }
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = auditFirmWorklist;
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<AuditFirmWorklist> GetRequestReceivedtWorklistByUserId(string approverUserId, string firmCode)
        {
            var response = new APIResponseDTO<AuditFirmWorklist>();
            try
            {
                AuditFirmWorklist auditFirmWorklist = new AuditFirmWorklist();
                auditFirmWorklist.userOnboarding = new List<UserRequestWorkListDto>();
                auditFirmWorklist.clientOnboarding = new List<AuditFirmClientDetailDto>();
                auditFirmWorklist.engagementOnboarding = new List<EngagementDetailsDto>();
                auditFirmWorklist.userChangRequest = new List<PlanChangeRequestsDto>();
                auditFirmWorklist.userOffBoardedDtos = new List<UserOffBoardedDto>();
                if (!string.IsNullOrWhiteSpace(approverUserId) && !string.IsNullOrWhiteSpace(firmCode))
                {
                    var firmDetail = _adatDBContext.AuditFirmDetails.FirstOrDefault(p => p.FirmCode == firmCode);
                                
                    if (firmDetail != null)
                    {
                        var allUserPrivilegesDetails = _commonRepository.GetAllUserPrivilegeDetailsByFirmDetailId(firmDetail!.Id);
                        var isRequestAvailable = _adatDBContext.UserRequests.Where(x => x.FirmDetailsId == firmDetail.Id).Select(x => x.ParentRequestId).ToList();
                        if (isRequestAvailable != null) {
                            var allUserRequestWorkLists = _adatDBContext.UserRequestWorkLists.Where(e => isRequestAvailable.Contains(e.RequestId)  &&  !string.IsNullOrWhiteSpace(e.RequestAssignedTo) && e.RequestAssignedTo.ToLower().Contains(approverUserId.ToLower())).ToList();
                            if (allUserRequestWorkLists.Any())
                            {
                                List<MasterPrivilege> masterPrivileges = _adatDBContext.MasterPrivileges.ToList();
                                List<MasterDesignation> masterDesignations = _adatDBContext.MasterDesignations.ToList();
                                List<MasterUserType> masterUserTypes = _adatDBContext.MasterUserTypes.ToList();

                                var userRequestList = _adatDBContext.UserRequests.Where(o => o.FirmDetailsId == firmDetail.Id && !string.IsNullOrWhiteSpace(o.ApproverId)
                                                                                  && o.ApproverId.ToLower() == approverUserId.ToLower()).ToList();

                                allUserRequestWorkLists.ForEach(prop =>
                                {
                                    UserRequestWorkListDto userRequestWorkListDto = AutoMapping.Mapper.Map<UserRequestWorkListDto>(prop);
                                    userRequestWorkListDto.FormattedLastApprovalTimeStamp = Common.ConvertDateToString(prop.LastApprovalTimeStamp);
                                    userRequestWorkListDto.FormattedCreatedTimeStamp = Common.ConvertDateToString(prop.CreatedTimeStamp);

                                    userRequestWorkListDto.userRequests = new List<UserRequestDto>();
                                    if (userRequestList.Any())
                                    {
                                        List<UserRequestDto> userRequsetDtos = AutoMapping.Mapper.Map<List<UserRequestDto>>(userRequestList.Where(o => o.ParentRequestId == prop.RequestId).ToList());
                                        if (userRequsetDtos.Any())
                                        {
                                            userRequsetDtos.ForEach(p =>
                                            {
                                                p.PrivilegeName = masterPrivileges.Any() ? masterPrivileges.FirstOrDefault(e => e.Id == p.PrivilegeId)?.Adatprivileges! : string.Empty;
                                                p.DesignationName = masterDesignations.Any() ? masterDesignations.FirstOrDefault(e => e.Id == p.DesignationId)?.Designation! : string.Empty;
                                                p.UserTypeName = masterUserTypes.Any() ? masterUserTypes.FirstOrDefault(e => e.Id == p.UserTypeId)?.Type! : string.Empty;
                                            });
                                            userRequestWorkListDto.userRequests.AddRange(userRequsetDtos);
                                        }
                                    }

                                    auditFirmWorklist.userOnboarding.Add(userRequestWorkListDto);
                                });

                            }
                        }

                      
                     
                        var allAuditFirmClientDetailsByfirmDetail = _adatDBContext.AuditFirmClientDetails.Include(o=> o.EngagementDetails).Where(o => o.ApprovalStatusId != 7 && o.FirmDetailsId == firmDetail.Id).ToList();

                        if (allAuditFirmClientDetailsByfirmDetail.Any()) {
                        var auditFirmClientDetails = allAuditFirmClientDetailsByfirmDetail.Where(o => ((!string.IsNullOrWhiteSpace(o.LastApprovalUserId) && o.LastApprovalUserId.ToLower() == approverUserId.ToLower()) || ((!string.IsNullOrWhiteSpace(o.ApproverList) && (o.ApproverList.ToLower().Contains(approverUserId.ToLower())))))).ToList();
                        auditFirmWorklist.clientOnboarding.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailDto>>(auditFirmClientDetails));

                        if (auditFirmWorklist.clientOnboarding.Any())
                        {
                            auditFirmWorklist.clientOnboarding.ForEach(prop =>
                            {
                                prop.ApprovalPartner = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, prop.ApprovalPartnerId!);
                                prop.ConcurringPartner = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, prop.ConcurringPartnerId!);
                                prop.QualityOrRiskLeader = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, prop.QualityOrRiskLeaderId!);
                                prop.FormattedCreatedTimeStamp = Common.ConvertDateToString(prop.CreatedTimeStamp);
                                prop.FormattedLastApprovalTimeStamp = Common.ConvertDateToString(prop.LastApprovalTimeStamp);
                                prop.FormattedLastModifiedTimeStamp = Common.ConvertDateToString(prop.LastModifiedTimeStamp);

                            });
                        }
                        }


                        foreach (var items in allAuditFirmClientDetailsByfirmDetail)
                        {
                            var engagementDetail = items.EngagementDetails.Where(o => !string.IsNullOrWhiteSpace(o.LastApprovalUserId) 
                                                                           && o.EngagementApprovalStatusId != 7 && o.LastApprovalUserId!.ToLower() == approverUserId.ToLower()).ToList();
                            if (engagementDetail.Any())
                            {
                                auditFirmWorklist.engagementOnboarding.AddRange(AutoMapping.Mapper.Map<List<EngagementDetailsDto>>(engagementDetail));
                                foreach (var engagement in auditFirmWorklist.engagementOnboarding)
                                {
                                    engagement.CreatedUserDetail = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails,engagement.CreatedUserId!);
                                    engagement.LastApprovalUserName = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, engagement.LastApprovalUserId!)?.UserName;
                                }
                            }
                        }

                        var allUserChangeRequestDetails = _adatDBContext.PlanChangeRequests.Where(x => x.ApprovedBy == approverUserId && x.FirmId == firmDetail.Id).ToList();
                        if (allUserChangeRequestDetails.Any()) { 
                            var userChangeRequestDetails = allUserChangeRequestDetails.Where(x =>x.Type.ToLower() == PlanChangeConstants.ChangeRequest.ToLower()).ToList();
                            if (userChangeRequestDetails.Any())
                            {
                                auditFirmWorklist.userChangRequest = AutoMapping.Mapper.Map<List<PlanChangeRequestsDto>>(userChangeRequestDetails);
                                foreach (var userChangeReq in auditFirmWorklist.userChangRequest)
                                {
                                    userChangeReq.RequestedByUserName = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, userChangeReq.RequestedBy!)?.UserName; //userPrivileage.FirstOrDefault(c => c.UserId == userChangeReq.RequestedBy && c.RequestId == firmDetail.Id)?.UserName;
                                    userChangeReq.ApprovedByUserName = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, userChangeReq.ApprovedBy!)?.UserName;
                                }
                            }
                        }

                        if (allUserChangeRequestDetails.Any())
                        { 
                            var userOffBoarded = allUserChangeRequestDetails.Where(x => x.Type.ToLower() == PlanChangeConstants.OffBoard.ToLower()).ToList();
                            if (userOffBoarded.Any())
                            {
                                auditFirmWorklist.userOffBoardedDtos = AutoMapping.Mapper.Map<List<UserOffBoardedDto>>(userOffBoarded);
                                foreach (var userOff in auditFirmWorklist.userOffBoardedDtos)
                                {
                                    userOff.RequestedByUserName = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, userOff.RequestedBy!)?.UserName;
                                    userOff.ApprovedByUserName = _commonRepository.GetUserPrivilageByEmailId(allUserPrivilegesDetails, userOff.ApprovedBy!)?.UserName;
                                }
                            }
                        }

                    }

                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = auditFirmWorklist;
            }

            catch (Exception ex)
            {

                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public List<AuditFirmRequestApprovalDto> GetAllAuditFirmRequestApprovals()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmRequestApprovalDto>>(_adatDBContext.AuditFirmRequestApprovals.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditFirmRequestApprovalDto> GetAuditFirmRequestApprovalsByAuditFirmRequestId(int AuditFirmRequestId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmRequestApprovalDto>>(_adatDBContext.AuditFirmRequestApprovals.Where(p => p.AuditFirmRequestId == AuditFirmRequestId).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public AuditFirmRequestApprovalDto GetAuditFirmRequestApprovalsByAuditFirmRequestIdWithLatestVersion(int AuditFirmRequestId)
        {
            try
            {
                return AutoMapping.Mapper.Map<AuditFirmRequestApprovalDto>(_adatDBContext.AuditFirmRequestApprovals.Where(p => p.AuditFirmRequestId == AuditFirmRequestId).ToList().OrderBy(p => p.Versions).LastOrDefault());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditFirmRequestApprovalDto> GetAuditFirmRequestApprovalsByApprovalUserId(string ApprovalUserId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmRequestApprovalDto>>(_adatDBContext.AuditFirmRequestApprovals.Where(p => p.ApprovalUserId == ApprovalUserId).ToList().LastOrDefault());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<List<AuditFirmDetailDtoWithServices>> GetAllAuditFirmDetails()
        {
            var response = new APIResponseDTO<List<AuditFirmDetailDtoWithServices>>();
            try
            {
                AuditFirmDetailDtoWithServices auditFirmDetailsDtoWithServices = new AuditFirmDetailDtoWithServices();
                List<AuditFirmDetailDtoWithServices> auditFirmDetailsDtoWithServicesList = new List<AuditFirmDetailDtoWithServices>();
                List<AuditFirmDetail> auditFirmDetails = _adatDBContext.AuditFirmDetails.ToList();
                List<AuditFirmService> auditFirmServices = _adatDBContext.AuditFirmServices.ToList();

                //MIGRATED CODE

                foreach (AuditFirmDetail firmDetail in auditFirmDetails)
                {
                    auditFirmDetailsDtoWithServices = AutoMapping.Mapper.Map<AuditFirmDetailDtoWithServices>(firmDetail);
                    if (!string.IsNullOrEmpty(auditFirmDetailsDtoWithServices.LastApprovalUserId))
                        auditFirmDetailsDtoWithServices.LastApprovalUserName = _adatDBContext.UserPrivileges.Where(x => x.RequestId == auditFirmDetailsDtoWithServices.Id && x.UserId == auditFirmDetailsDtoWithServices.LastApprovalUserId).Select(x => x.UserName).FirstOrDefault();

                    List<AuditFirmService> auditFirmService = auditFirmServices.Where(o => o.AuditFirmDetailsId == firmDetail.Id).ToList();
                    auditFirmDetailsDtoWithServices.AuditFirmServices = auditFirmService;
                    auditFirmDetailsDtoWithServicesList.Add(auditFirmDetailsDtoWithServices);
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = auditFirmDetailsDtoWithServicesList;
                
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;
        }
        public List<AuditFirmDetailDto> GetAllAuditFirmDetailsWithLatestVersion()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmDetailDto>>(_adatDBContext.AuditFirmDetails.GroupBy(p => p.FirmRegistrationNumber).Select(x => x.OrderBy(p => p.Versions).LastOrDefault()).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public APIResponseDTO<AuditFirmResponseById> GetAuditFirmDetailsById(int Id)
        {
            var response = new APIResponseDTO<AuditFirmResponseById>();
            try
            {
                AuditFirmResponseById auditFirmById = new AuditFirmResponseById();
                auditFirmById.AuditFirmDetailResponseDtos = new AuditFirmDetailResponseDto();
                auditFirmById.AuditFirmDetailResponseDtos = AutoMapping.Mapper.Map<AuditFirmDetailResponseDto>(_adatDBContext.AuditFirmDetails.Where(p => p.Id == Id).FirstOrDefault());
                if (auditFirmById.AuditFirmDetailResponseDtos != null)
                {
                    auditFirmById.AuditFirmDetailResponseDtos.AuditFirmBranchDtos = new List<AuditFirmBranchDto>();
                    auditFirmById.AuditFirmDetailResponseDtos.AuditFirmBranchDtos = AutoMapping.Mapper.Map<List<AuditFirmBranchDto>>(_adatDBContext.AuditFirmBranches.ToList().Where(p => p.AuditFirmDetailsId == Id).ToList());
                    foreach (var audifirmbranchname in auditFirmById.AuditFirmDetailResponseDtos.AuditFirmBranchDtos)
                    {
                        audifirmbranchname.CityName = _adatDBContext.MasterCities.Where(x => x.Id == audifirmbranchname.CityId).Select(x => x.CityName).FirstOrDefault();
                        audifirmbranchname.StateName = _adatDBContext.MasterStates.Where(x => x.Id == audifirmbranchname.StateId).Select(x => x.StateName).FirstOrDefault();
                        audifirmbranchname.CountryName = _adatDBContext.MasterCountries.Where(x => x.Id == audifirmbranchname.CountryId).Select(x => x.CountryName).FirstOrDefault();
                    }

                    auditFirmById.AuditFirmDetailResponseDtos.AuditFirmServiceDtos = new List<AuditFirmServiceDto>();
                    auditFirmById.AuditFirmDetailResponseDtos.AuditFirmServiceDtos = AutoMapping.Mapper.Map<List<AuditFirmServiceDto>>(_adatDBContext.AuditFirmServices.ToList().Where(p => p.AuditFirmDetailsId == Id).ToList());
                    auditFirmById.AuditFirmDetailResponseDtos.UserDetailDtos = new List<UserDetailDto>();
                    var userPriviligeDetailsForAdmin = _adatDBContext.UserPrivileges.Where(p => p.PrivilegeId == AdminIdConstants.FirmAdminId && p.UserStatusId == User_status.Active).ToList();
                    if(userPriviligeDetailsForAdmin != null)
                    auditFirmById.AuditFirmDetailResponseDtos.UserDetailDtos = AutoMapping.Mapper.Map<List<UserDetailDto>>(userPriviligeDetailsForAdmin);


                    auditFirmById.AuditFirmDetailResponseDtos.auditFirmDetailsReapprovalDtos = new List<AuditFirmDetailsReapprovalnewDto>();
                    auditFirmById.AuditFirmDetailResponseDtos.auditFirmDetailsReapprovalDtos = AutoMapping.Mapper.Map<List<AuditFirmDetailsReapprovalnewDto>>(_adatDBContext.AuditFirmDetailsReapprovals.ToList().Where(p => p.AuditFirmDetailsId == Id).ToList());

                    foreach (var reapprovalDto in auditFirmById.AuditFirmDetailResponseDtos.auditFirmDetailsReapprovalDtos)
                    {
                        reapprovalDto.auditFirmDetailsReApprovalWorklistDtos =
                            AutoMapping.Mapper.Map<List<AuditFirmDetailsReApprovalWorklistDto>>(
                                _adatDBContext.AuditFirmDetailsReApprovalWorklists
                                    .Where(p => p.AuditFirmDetailsReapprovalId == reapprovalDto.Id).ToList());
                    }

                    if (!string.IsNullOrEmpty(auditFirmById.AuditFirmDetailResponseDtos.LastApprovalUserId))
                        auditFirmById.AuditFirmDetailResponseDtos.LastApprovalUserName = _adatDBContext.UserPrivileges.Where(x => x.RequestId == Id && x.UserId == auditFirmById.AuditFirmDetailResponseDtos.LastApprovalUserId).Select(x => x.UserName).FirstOrDefault();
                    var userPrivilegesList = _adatDBContext.UserPrivileges
                                               .Where(x => x.RequestId == Id && x.CreatedUserId == auditFirmById.AuditFirmDetailResponseDtos.CreatedUserId)
                                               .ToList();
                    auditFirmById.AuditFirmDetailResponseDtos.UserDetailDtos = AutoMapping.Mapper.Map<List<UserDetailDto>>(userPrivilegesList);

                }
                response.Result = auditFirmById;
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<AuditFirmByUserId> GetAuditFirmDetailsByUserId(string UserId, string FirmCode)
        {
            var response = new APIResponseDTO<AuditFirmByUserId>();
            AuditFirmByUserId auditFirmByUserId = new AuditFirmByUserId();
            auditFirmByUserId.AuditFirmDetailDtos = new List<AuditFirmDetailDto>();
            try
            {
                if (!string.IsNullOrEmpty(UserId))
                {
                    var firmsFromUserPrivilegeByUserId = _adatDBContext.UserPrivileges.Where(x => x.UserId == UserId).ToList();
                    if (firmsFromUserPrivilegeByUserId != null && firmsFromUserPrivilegeByUserId.Count > 0)
                    {
                        foreach (var items in firmsFromUserPrivilegeByUserId)
                        {
                            var auditFirmDetail = _adatDBContext.AuditFirmDetails.Where(x => x.Id == items.RequestId && x.FirmCode == FirmCode).FirstOrDefault();
                            if (auditFirmDetail != null)
                                auditFirmByUserId.AuditFirmDetailDtos.Add(AutoMapping.Mapper.Map<AuditFirmDetailDto>(auditFirmDetail));
                        }
                    }
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = auditFirmByUserId;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public List<AuditFirmDetailDto> GetAuditFirmDetailsByRegisterNo(string RegisterNo)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmDetailDto>>(_adatDBContext.AuditFirmDetails.ToList().Where(p => p.NetworkFirmRegistrationNumber == RegisterNo).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditFirmDetailDto> GetAuditFirmDetailsByCreatedUserId(string CreatedUserId)
        {
            try
            {
                List<AuditFirmDetailDto> auditFirmDetailDtos = new List<AuditFirmDetailDto>();

                if (!string.IsNullOrEmpty(CreatedUserId))
                    auditFirmDetailDtos = AutoMapping.Mapper.Map<List<AuditFirmDetailDto>>(_adatDBContext.AuditFirmDetails.ToList().Where(p => p.CreatedUserId == CreatedUserId).ToList());

                return auditFirmDetailDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public AuditFirmRequestWithServices GetAuditFirmRequestByRegisterNo(string RegisterNo)
        {
            try
            {
                AuditFirmRequestWithServices auditFirmRequestWithServices = new AuditFirmRequestWithServices();

                if (!string.IsNullOrEmpty(RegisterNo))
                {
                    auditFirmRequestWithServices.AuditFirmRequestDto = AutoMapping.Mapper.Map<List<AuditFirmRequestDto>>(_adatDBContext.AuditFirmRequests.ToList().Where(p => p.FirmRegistrationNumber == RegisterNo).ToList());

                    foreach (AuditFirmRequestDto auditFirmRequests in auditFirmRequestWithServices.AuditFirmRequestDto)
                    {
                        auditFirmRequestWithServices.AuditFirmRequestApprovalDtos = AutoMapping.Mapper.Map<List<AuditFirmRequestApprovalDto>>(_adatDBContext.AuditFirmRequestApprovals.ToList().Where(p => p.AuditFirmRequestId == auditFirmRequests.Id).ToList());

                        if (auditFirmRequestWithServices.AuditFirmRequestApprovalDtos.Count() > 1)
                        {
                            auditFirmRequestWithServices.AuditFirmServiceDto = new List<AuditFirmServiceDto>();

                            if (auditFirmRequests.Service1 != null)
                            {
                                AuditFirmServiceDto auditFirmService = new AuditFirmServiceDto();
                                auditFirmService.ServiceStatusId = auditFirmRequests.Service1StatusId;
                                auditFirmService.ServiceRenewalDueDate = auditFirmRequests.Service1RenewalDueDate;
                                auditFirmService.MasterServiceId = auditFirmRequests.Service1;
                                auditFirmService.ServiceStartDate = auditFirmRequests.Service1StartDate;

                                auditFirmRequestWithServices.AuditFirmServiceDto.Add(auditFirmService);
                            }

                            if (auditFirmRequests.Service2 != null)
                            {
                                AuditFirmServiceDto auditFirmService = new AuditFirmServiceDto();
                                auditFirmService.ServiceStatusId = auditFirmRequests.Service2StatusId;
                                auditFirmService.ServiceRenewalDueDate = auditFirmRequests.Service2RenewalDueDate;
                                auditFirmService.MasterServiceId = auditFirmRequests.Service2;
                                auditFirmService.ServiceStartDate = auditFirmRequests.Service2StartDate;

                                auditFirmRequestWithServices.AuditFirmServiceDto.Add(auditFirmService);
                            }

                            if (auditFirmRequests.Service3 != null)
                            {
                                AuditFirmServiceDto auditFirmService = new AuditFirmServiceDto();
                                auditFirmService.ServiceStatusId = auditFirmRequests.Service3StatusId;
                                auditFirmService.ServiceRenewalDueDate = auditFirmRequests.Service3RenewalDueDate;
                                auditFirmService.MasterServiceId = auditFirmRequests.Service3;
                                auditFirmService.ServiceStartDate = auditFirmRequests.Service3StartDate;

                                auditFirmRequestWithServices.AuditFirmServiceDto.Add(auditFirmService);
                            }
                        }
                    }
                }

                return auditFirmRequestWithServices;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<AuditAndNetworkFirmDetailsAfterApproval> GetAllAuditAndNetworkFirmDetailsAfterApproval()
        {
            var response = new APIResponseDTO<AuditAndNetworkFirmDetailsAfterApproval>();
            try
            {
                AuditAndNetworkFirmDetailsAfterApproval auditAndNetworkFrimDetailsAfterApproval = new AuditAndNetworkFirmDetailsAfterApproval();
               
                List<AuditFirmDetailsWithService> auditFirmDetailsWithServices = AutoMapping.Mapper.Map<List<AuditFirmDetailsWithService>>(_adatDBContext.AuditFirmDetails.ToList());
                auditFirmDetailsWithServices.ForEach(o =>
                {
                    
                    o.AuditFirmServices = AutoMapping.Mapper.Map<List<AuditFirmServiceDto>>(_adatDBContext.AuditFirmServices.ToList().Where(p => p.AuditFirmDetailsId == o.Id));

                });
                auditAndNetworkFrimDetailsAfterApproval.NetworkFirmRequests = AutoMapping.Mapper.Map<List<NetworkFirmRequestDto>>(_adatDBContext.NetworkFirmRequests.ToList().Where(p => p.StatusId == 4));
                auditAndNetworkFrimDetailsAfterApproval.AuditFirmDetails = auditFirmDetailsWithServices;

                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = auditAndNetworkFrimDetailsAfterApproval;
                

            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public AuditFirmServiceDto GetAuditFirmServiceById(int Id)
        {
            try
            {
                return AutoMapping.Mapper.Map<AuditFirmServiceDto>(_adatDBContext.AuditFirmServices.Where(p => p.Id == Id).ToList().FirstOrDefault());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditFirmServiceDto> GetAuditFirmServiceByAuditFirmDetailsId(int AuditFirmDetailsId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmServiceDto>>(_adatDBContext.AuditFirmServices.Where(p => p.AuditFirmDetailsId == AuditFirmDetailsId).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public AuditFirmBranchDto GetAuditFirmBranchById(int Id)
        {
            try
            {
                return AutoMapping.Mapper.Map<AuditFirmBranchDto>(_adatDBContext.AuditFirmBranches.Where(p => p.Id == Id).ToList().FirstOrDefault());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditFirmBranchDto> GetAuditFirmBranchByAuditFirmDetailsId(int AuditFirmDetailsId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmBranchDto>>(_adatDBContext.AuditFirmBranches.Where(p => p.AuditFirmDetailsId == AuditFirmDetailsId).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditFirmDetailsReapprovalDto> GetAuditFirmDetailsReapprovals(int AuditFirmDetailsId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmDetailsReapprovalDto>>(_adatDBContext.AuditFirmDetailsReapprovals.Where(p => p.AuditFirmDetailsId == AuditFirmDetailsId).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public List<WorkListDto> GetAllWorkList()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<WorkListDto>>(_adatDBContext.WorkLists.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<WorkListDto> GetWorkListsByOnboardingTypeId(int OnboardingTypeId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<WorkListDto>>(_adatDBContext.WorkLists.ToList().Where(p => p.OnBoardingTypeId == OnboardingTypeId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<WorkListDto> GetWorkListsByOnboardingId(int OnboardingId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<WorkListDto>>(_adatDBContext.WorkLists.ToList().Where(p => p.OnBoardingId == OnboardingId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<WorkListDto> GetWorkListsApprovalUserId(int ApprovalUserId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<WorkListDto>>(_adatDBContext.WorkLists.ToList().Where(p => p.ApprovalUserId == ApprovalUserId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<WorkListDto> GetWorkListsApprovalStatusId(int ApprovalStatusId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<WorkListDto>>(_adatDBContext.WorkLists.ToList().Where(p => p.ApprovalStatusId == ApprovalStatusId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        #endregion


        #region TandF - Create
        public APIResponseDTO<string> CreateAuditFirmDetailsReapprovals(AuditFirmDetailsReapprovalDto auditFirmDetailsReapprovalDto)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                if (auditFirmDetailsReapprovalDto != null)
                {

                    var auditFirmDetailsReapprovalLocal = AutoMapping.Mapper.Map<AuditFirmDetailsReapproval>(auditFirmDetailsReapprovalDto);
                    _adatDBContext.AuditFirmDetailsReapprovals.Add(auditFirmDetailsReapprovalLocal);
                    _adatDBContext.SaveChanges();

                    var auditfirmworklist = _adatDBContext.AuditFirmDetailsReApprovalWorklists.FirstOrDefault(x => x.AuditFirmDetailsReapprovalId == auditFirmDetailsReapprovalLocal.Id);
                    if (auditfirmworklist != null)
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, MessageConstant.WorklistExists);

                    else
                    {
                        auditfirmworklist = new AuditFirmDetailsReApprovalWorklist();
                        auditfirmworklist.AuditFirmDetailsReapprovalId = auditFirmDetailsReapprovalLocal.Id;
                        auditfirmworklist.ApprovalUserId = auditFirmDetailsReapprovalLocal.ApprovalUserId;
                        auditfirmworklist.ApprovalUserName = auditFirmDetailsReapprovalLocal.ApprovalUserName;
                        auditfirmworklist.ApporvalTimestamp = auditFirmDetailsReapprovalLocal.ApprovalTimeStamp;
                        auditfirmworklist.Version = 1;
                        auditfirmworklist.StatusId = auditFirmDetailsReapprovalLocal.StatusId;
                        _adatDBContext.AuditFirmDetailsReApprovalWorklists.Add(auditfirmworklist);
                        _adatDBContext.SaveChanges();
                    }


                    if (auditFirmDetailsReapprovalDto.EmailNotificationDto != null && auditFirmDetailsReapprovalDto.EmailNotificationDto.MailTo != null)
                    {

                        _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(auditFirmDetailsReapprovalDto.EmailNotificationDto));
                        _adatDBContext.SaveChanges();

                    }
                    var status = _adatDBContext.MasterApprovalStatuses.Where(x => x.Id == auditFirmDetailsReapprovalDto.StatusId).Select(x => x.StatusName).FirstOrDefault();

                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateAuditFirmRequest.AF_Reapproval_Success, null);
                    response.ResponseMessage = response.ResponseMessage.Replace(EngagementPlaceHolders.Status, status);

                }
                else

                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateAuditFirmRequest.AF_Reapproval_Fail, null);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public string CreateWorkList(WorkListDto workListDto)
        {
            try
            {
                if (workListDto != null)
                {
                    workListDto.CreatedTimeStamp = DateTime.UtcNow;
                    _adatDBContext.WorkLists.Add(AutoMapping.Mapper.Map<WorkList>(workListDto));
                    _adatDBContext.SaveChanges();

                    return MessageConstant.WorklistCreatedSuccessful;
                }
                else
                    return MessageConstant.WorklistCreatedFail;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateAuditFirmBranch(AuditFirmBranchDto auditFirmBranchDto)
        {
            try
            {
                if (auditFirmBranchDto != null)
                {
                    var auditFirmBranchLocal = AutoMapping.Mapper.Map<AuditFirmBranch>(auditFirmBranchDto);
                    _adatDBContext.AuditFirmBranches.Add(auditFirmBranchLocal);
                    _adatDBContext.SaveChanges();

                    return MessageConstant.AuditFirmBranchUpdateSuccessMessage;
                }
                else
                    return MessageConstant.InsufficientInfoToCreateAuditFirmBranch;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
       
        public APIResponseDTO<string> CreateAndUpdateAuditFirmServicesBulk(CreateAndUpdateAuditFirmBulk createAndUpdateAuditFirmBulk)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                if (createAndUpdateAuditFirmBulk != null)
                {
                    if (createAndUpdateAuditFirmBulk.UpdateAuditFirmService != null && createAndUpdateAuditFirmBulk.UpdateAuditFirmService.Count > 0)
                    {
                        List<AuditFirmService> auditFirmServiceLocal = AutoMapping.Mapper.Map<List<AuditFirmService>>(createAndUpdateAuditFirmBulk.UpdateAuditFirmService);

                        foreach (AuditFirmService auditFirmService in auditFirmServiceLocal)
                            auditFirmService.LastModifiedTimeStamp = DateTime.UtcNow;

                        _adatDBContext.AuditFirmServices.UpdateRange(auditFirmServiceLocal);
                        _adatDBContext.SaveChanges();
                    }

                    if (createAndUpdateAuditFirmBulk.CreateAuditFirmService != null && createAndUpdateAuditFirmBulk.CreateAuditFirmService.Count > 0)
                    {
                        List<AuditFirmService> auditFirmServiceLocal = AutoMapping.Mapper.Map<List<AuditFirmService>>(createAndUpdateAuditFirmBulk.CreateAuditFirmService);

                        foreach (AuditFirmService auditFirmService in auditFirmServiceLocal)
                            auditFirmService.LastModifiedTimeStamp = DateTime.UtcNow;

                        _adatDBContext.AuditFirmServices.AddRange(auditFirmServiceLocal);//.Property(p => p.Id).IsModified = false;
                        _adatDBContext.SaveChanges();
   
                    }
                    if (createAndUpdateAuditFirmBulk.EmailNotificationDto != null)
                    {
                        _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(createAndUpdateAuditFirmBulk.EmailNotificationDto));
                        _adatDBContext.SaveChanges();
                    }


                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.AFS_CreateAndUpdate_Upsert_Suc, null);

                    // return "Audit Firm service upserted successfully.";
                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.AFS_CreateAndUpdate_Info_Fail, null);

                // return "Info is not sufficient to update audit firm service.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;
        }
        public string CreateAuditFirmService(AuditFirmServiceDto auditFirmService)
        {
            try
            {
                if (auditFirmService != null)
                {
                    var auditFirmServiceLocal = AutoMapping.Mapper.Map<AuditFirmService>(auditFirmService);
                    _adatDBContext.AuditFirmServices.Add(auditFirmServiceLocal);
                    _adatDBContext.SaveChanges();

                    return MessageConstant.AuditFirmServiceCreated;
                }
                else
                    return MessageConstant.InsufficientInfoToCreateAuditFirmService;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateAuditFirmDetails(AuditFirmDetailDto auditFirmDetailDto)
        {
            try
            {
                if (auditFirmDetailDto != null)
                {
                    var auditFirmDetail = _adatDBContext.AuditFirmDetails.ToList().OrderBy(p => p.FirmCode).LastOrDefault();
                    
                    var auditFirmDetailLocal = AutoMapping.Mapper.Map<AuditFirmDetail>(auditFirmDetailDto);

                    _adatDBContext.AuditFirmDetails.Add(auditFirmDetailLocal);

                    _adatDBContext.SaveChanges();

                    return MessageConstant.AuditFirmDetailsCreated;
                }
                else
                    return MessageConstant.InsufficientInfoToCreateAuditFirmDetails;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
       
        public APIResponseDTO<string> CreateAuditFirmRequestApproval(AuditFirmRequestApprovalWithEmailDto firmRequestApprovalWithEmailDto)
        {
            var response = new APIResponseDTO<string>();

            try
            {
                if (firmRequestApprovalWithEmailDto != null)
                {
                    var auditFirmRequestApprovals = _adatDBContext.AuditFirmRequestApprovals.Where(p => p.AuditFirmRequestId == firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.AuditFirmRequestId).OrderBy(p => p.Versions).ToList().LastOrDefault();

                    if (auditFirmRequestApprovals != null)
                    {
                        AuditFirmRequest? auditFirmRequests = _adatDBContext.AuditFirmRequests.Where(p => p.Id == auditFirmRequestApprovals.AuditFirmRequestId).ToList().FirstOrDefault();

                        if (auditFirmRequests != null)
                        {
                            
                            if (auditFirmRequestApprovals != null)
                            {
                                firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.ApprovalTimeStamp = DateTime.UtcNow;

                                if (auditFirmRequestApprovals != null && auditFirmRequestApprovals.Versions > 0)
                                    firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.Versions = auditFirmRequestApprovals.Versions + 1;
                                else
                                    firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.Versions = 1;

                                _adatDBContext.AuditFirmRequestApprovals.Add(AutoMapping.Mapper.Map<AuditFirmRequestApproval>(firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto));
                                _adatDBContext.SaveChanges();

                                auditFirmRequests.StatusId = firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.StatusId;
                                auditFirmRequests.LastApprovalUserId = firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.ApprovalUserId;
                                auditFirmRequests.LastApprovalTimeStamp = firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.ApprovalTimeStamp;
                                _adatDBContext.AuditFirmRequests.Update(AutoMapping.Mapper.Map<AuditFirmRequest>(auditFirmRequests)).Property(p => p.Id).IsModified = false;
                                _adatDBContext.SaveChanges();

                                //On Approval
                                if (firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.StatusId == Constants.Approved)
                                {
                                    AuditFirmDetail auditFirmDetail = new AuditFirmDetail();
                                    auditFirmDetail = AutoMapping.Mapper.Map<AuditFirmDetail>(auditFirmRequests);
                                    auditFirmDetail.AuditfirmStatusId = AuditfirmStatusConstants.Onboarding;
                                    auditFirmDetail.Versions = 1;
                                    auditFirmDetail.CreatedUserId = auditFirmRequests.CreatedUserId;
                                    auditFirmDetail.LastModifiedUserId = firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.ApprovalUserId;
                                    auditFirmDetail.Id = 0;
                                    auditFirmDetail.FirmResgistrationCertificate = auditFirmRequests.Pdfurl;
                                    _adatDBContext.AuditFirmDetails.Add(auditFirmDetail);
                                    _adatDBContext.SaveChanges();

                                   
                                    var adminusercount = 1;

                                    if (auditFirmRequests.Admin1UserId != null && auditFirmRequests.Admin2UserId != null && auditFirmRequests.Admin3UserId != null)
                                        adminusercount = 3;

                                    else if (auditFirmRequests.Admin1UserId != null && auditFirmRequests.Admin2UserId != null && auditFirmRequests.Admin3UserId == null)
                                        adminusercount = 2;


                                    int auditFirmDetailID = auditFirmDetail.Id;
                                    var auditFirmDetailsId = _adatDBContext.AuditFirmDetails.ToList().Where(p => p.FirmRegistrationNumber == auditFirmDetail.FirmRegistrationNumber && p.Versions == 1).ToList().LastOrDefault().Id;

                                    AuditFirmService auditFirmService = AutoMapping.Mapper.Map<AuditFirmService>(auditFirmRequests);
                                    auditFirmService.CreatedUserId = firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.ApprovalUserId;
                                    auditFirmService.LastModifiedUserId = firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.ApprovalUserId;
                                    auditFirmService.ServiceStatusId = 1;
                                    auditFirmService.FirmRegistrationNumber = auditFirmRequests.FirmRegistrationNumber;

                                    if (auditFirmRequests.Service1.HasValue)
                                    {
                                        auditFirmService.Id = 0;
                                        auditFirmService.ServiceStatusId = auditFirmRequests.Service1StatusId;
                                        auditFirmService.ServiceRenewalDueDate = auditFirmRequests.Service1RenewalDueDate;
                                        auditFirmService.MasterServiceId = auditFirmRequests.Service1;
                                        auditFirmService.AuditFirmDetailsId = auditFirmDetailsId;
                                        auditFirmService.ServiceStartDate = auditFirmRequests.Service1StartDate;
                                        auditFirmService.UserSubscriptionLimit = auditFirmRequests.Service1SubLimit;
                                        auditFirmService.ConsumedLimit = adminusercount;

                                        _adatDBContext.AuditFirmServices.Add(auditFirmService);
                                        _adatDBContext.SaveChanges();
                                    }

                                    if (auditFirmRequests.Service2.HasValue)
                                    {
                                        auditFirmService.Id = 0;
                                        auditFirmService.ServiceStatusId = auditFirmRequests.Service2StatusId;
                                        auditFirmService.ServiceRenewalDueDate = auditFirmRequests.Service2RenewalDueDate;
                                        auditFirmService.MasterServiceId = auditFirmRequests.Service2;
                                        auditFirmService.AuditFirmDetailsId = auditFirmDetailsId;
                                        auditFirmService.ServiceStartDate = auditFirmRequests.Service2StartDate;
                                        auditFirmService.UserSubscriptionLimit = auditFirmRequests.Service2SubLimit;
                                        auditFirmService.ConsumedLimit = adminusercount;

                                        _adatDBContext.AuditFirmServices.Add(auditFirmService);
                                        _adatDBContext.SaveChanges();
                                    }

                                    if (auditFirmRequests.Service3.HasValue)
                                    {
                                        auditFirmService.Id = 0;
                                        auditFirmService.ServiceStatusId = auditFirmRequests.Service3StatusId;
                                        auditFirmService.ServiceRenewalDueDate = auditFirmRequests.Service3RenewalDueDate;
                                        auditFirmService.AuditFirmDetailsId = auditFirmDetailsId;
                                        auditFirmService.MasterServiceId = auditFirmRequests.Service3;
                                        auditFirmService.ServiceStartDate = auditFirmRequests.Service3StartDate;
                                        auditFirmService.UserSubscriptionLimit = auditFirmRequests.Service3SubLimit;
                                        auditFirmService.ConsumedLimit = adminusercount;

                                        _adatDBContext.AuditFirmServices.Add(auditFirmService);
                                        _adatDBContext.SaveChanges();
                                    }


                                    UserDetail userDetail = AutoMapping.Mapper.Map<UserDetail>(auditFirmRequests);
                                    UserPrivilege userPrivilege = new UserPrivilege();
                                    userPrivilege.PrivilegeId = 2;



                                    AuditFirmSiteCreationReq siteInfo = new AuditFirmSiteCreationReq();

                                    if (auditFirmRequests.Admin1UserId != null)
                                    {
                                        var adminusername = _adatDBContext.UserPrivileges.Where(x => x.UserId == auditFirmRequests.Admin1UserId).Select(x => x.UserName).FirstOrDefault();
                                        siteInfo.AdminUsers = $"{auditFirmRequests.Admin1UserId}/{adminusername}";

                                        ExternalUserAzureAdcreation externalUserAzureAdcreation = new ExternalUserAzureAdcreation();
                                        externalUserAzureAdcreation.RequestType = CreateUserRequestApprovalBulkConstants.AF;
                                        externalUserAzureAdcreation.RequestId = auditFirmRequests.Id.ToString();
                                        externalUserAzureAdcreation.UserName = auditFirmRequests.Admin1UserName;
                                        externalUserAzureAdcreation.UserMailId = auditFirmRequests.Admin1UserId;
                                        _adatDBContext.ExternalUserAzureAdcreations.Add(externalUserAzureAdcreation);
                                        _adatDBContext.SaveChanges();

                                        //RECHECK - To check if userdetail var is required
                                        userDetail.Id = 0;
                                        userDetail.UserMailId = auditFirmRequests.Admin1UserId;
                                        CheckIfUserDetails(auditFirmRequests, ref userDetail);

                                        UserDetail isUserDetailExist = _adatDBContext.UserDetails.ToList().Where(p => !string.IsNullOrEmpty(p.UserMailId) && p.UserMailId.ToLower() == auditFirmRequests.Admin1UserId.ToLower()).ToList().FirstOrDefault();

                                        if (isUserDetailExist != null)
                                        {
                                            isUserDetailExist.UserMailId = auditFirmRequests.Admin1UserId;

                                            CheckIfUserDetails(auditFirmRequests, ref isUserDetailExist);
                                            _adatDBContext.UserDetails.Update(isUserDetailExist).Property(p => p.Id).IsModified = false;
                                        }
                                        else
                                            _adatDBContext.UserDetails.Add(userDetail);

                                        _adatDBContext.SaveChanges();

                                        var userByUserMail = _adatDBContext.UserPrivileges.Where(p => p.UserId == auditFirmRequests.Admin1UserId && p.PrivilegeId == AdminIdConstants.FirmAdminId && p.RequestId == auditFirmDetail.Id).FirstOrDefault();
                                        if (userByUserMail == null)
                                        {
                                            UserPrivilege newUserPrivilege = new UserPrivilege();
                                            newUserPrivilege.UserId = auditFirmRequests.Admin1UserId;
                                            newUserPrivilege.PrivilegeId = AdminIdConstants.FirmAdminId;
                                            newUserPrivilege.RequestType = CreateUserRequestApprovalBulkConstants.AF;
                                            newUserPrivilege.RequestId = auditFirmDetail.Id;
                                            newUserPrivilege.CreatedUserId = auditFirmRequests.CreatedUserId;
                                            newUserPrivilege.CreatedTimeStamp = DateTime.UtcNow;
                                            newUserPrivilege.LastModifiedUserId = auditFirmDetail.LastApprovalUserId;
                                            newUserPrivilege.LastModifiedTimeStamp = DateTime.UtcNow;
                                            newUserPrivilege.LastApprovalUserId = auditFirmDetail.LastApprovalUserId;
                                            newUserPrivilege.LastApprovalTimeStamp = DateTime.UtcNow;
                                            newUserPrivilege.UserTypeId = Constants.Internal;
                                            newUserPrivilege.ApproverId = auditFirmDetail.LastApprovalUserId;
                                            newUserPrivilege.ApproverStatusId = Constants.Approved;
                                            newUserPrivilege.PhoneNo = auditFirmRequests.Admin1MobileNo;
                                            newUserPrivilege.UserName = auditFirmRequests.Admin1UserName;
                                            newUserPrivilege.DesignationId = auditFirmRequests.Admin1DesignationId;
                                            newUserPrivilege.UserStatusId = User_status.Active; 
                                            newUserPrivilege.UserInitials = auditFirmRequests.Admin1UserInitial;

                                            newUserPrivilege.OnBoardedDate = DateTime.UtcNow;

                                            CheckIfUserPrivilege(auditFirmRequests, ref newUserPrivilege);
                                            _adatDBContext.UserPrivileges.Add(newUserPrivilege);
                                            _adatDBContext.SaveChanges();
                                        }
                                    }

                                    if (auditFirmRequests.Admin2UserId != null)
                                    {
                                        ExternalUserAzureAdcreation externalUserAzureAdcreation = new ExternalUserAzureAdcreation();
                                        externalUserAzureAdcreation.RequestType = CreateUserRequestApprovalBulkConstants.AF;
                                        externalUserAzureAdcreation.RequestId = auditFirmRequests.Id.ToString();
                                        externalUserAzureAdcreation.UserName = auditFirmRequests.Admin2UserName;
                                        externalUserAzureAdcreation.UserMailId = auditFirmRequests.Admin2UserId;
                                        _adatDBContext.ExternalUserAzureAdcreations.Add(externalUserAzureAdcreation);
                                        _adatDBContext.SaveChanges();
                                        var adminusername = _adatDBContext.UserPrivileges.Where(x => x.UserId == auditFirmRequests.Admin2UserId).Select(x => x.UserName).FirstOrDefault();
                                        if (string.IsNullOrEmpty(siteInfo.AdminUsers))
                                            siteInfo.AdminUsers = $"{auditFirmRequests.Admin2UserId}/{adminusername}";

                                        else
                                            siteInfo.AdminUsers = $"{siteInfo.AdminUsers},{auditFirmRequests.Admin2UserId}/{adminusername}";


                                        userDetail.Id = 0;
                                        userDetail.UserMailId = auditFirmRequests.Admin2UserId;
                                        CheckIfUserDetails(auditFirmRequests, ref userDetail);
                                        UserDetail isUserDetailExist = _adatDBContext.UserDetails.ToList().Where(p => !string.IsNullOrEmpty(p.UserMailId) && p.UserMailId.ToLower() == auditFirmRequests.Admin2UserId.ToLower()).ToList().FirstOrDefault();

                                        if (isUserDetailExist != null)
                                        {
                                            isUserDetailExist.UserMailId = auditFirmRequests.Admin2UserId;
                                            CheckIfUserDetails(auditFirmRequests, ref isUserDetailExist);
                                            _adatDBContext.UserDetails.Update(isUserDetailExist).Property(p => p.Id).IsModified = false;
                                            _adatDBContext.SaveChanges();
                                        }
                                        else
                                        {
                                            _adatDBContext.UserDetails.Add(userDetail);
                                            _adatDBContext.SaveChanges();
                                        }
                                        
                                        var userByUserMail = _adatDBContext.UserPrivileges.Where(p => p.UserId == auditFirmRequests.Admin2UserId && p.PrivilegeId == AdminIdConstants.FirmAdminId && p.RequestId == auditFirmDetail.Id).FirstOrDefault();
                                        if (userByUserMail == null)
                                        {
                                            UserPrivilege newUserPrivilege = new UserPrivilege();
                                            newUserPrivilege.UserId = auditFirmRequests.Admin2UserId;
                                            newUserPrivilege.PrivilegeId = AdminIdConstants.FirmAdminId;
                                            newUserPrivilege.RequestType = CreateUserRequestApprovalBulkConstants.AF;
                                            newUserPrivilege.RequestId = auditFirmDetail.Id;
                                            newUserPrivilege.CreatedUserId = auditFirmRequests.CreatedUserId;
                                            newUserPrivilege.CreatedTimeStamp = DateTime.UtcNow;
                                            newUserPrivilege.LastModifiedUserId = auditFirmDetail.LastApprovalUserId;
                                            newUserPrivilege.LastModifiedTimeStamp = DateTime.UtcNow;
                                            newUserPrivilege.LastApprovalUserId = auditFirmDetail.LastApprovalUserId;
                                            newUserPrivilege.LastApprovalTimeStamp = DateTime.UtcNow;
                                            newUserPrivilege.UserTypeId = Constants.Internal;
                                            newUserPrivilege.ApproverId = auditFirmDetail.LastApprovalUserId;
                                            newUserPrivilege.ApproverStatusId = Constants.Approved;
                                            newUserPrivilege.PhoneNo = auditFirmRequests.Admin2MobileNo;
                                            newUserPrivilege.UserName = auditFirmRequests.Admin2UserName;
                                            newUserPrivilege.DesignationId = auditFirmRequests.Admin2DesignationId;
                                            newUserPrivilege.UserStatusId = User_status.Active;
                                            newUserPrivilege.UserInitials = auditFirmRequests.Admin2UserInitial;
                                            newUserPrivilege.OnBoardedDate = DateTime.UtcNow;
                                            CheckIfUserPrivilege(auditFirmRequests, ref newUserPrivilege);
                                            _adatDBContext.UserPrivileges.Add(newUserPrivilege);
                                            _adatDBContext.SaveChanges();
                                        }
                                    }

                                    if (auditFirmRequests.Admin3UserId != null)
                                    {
                                        ExternalUserAzureAdcreation externalUserAzureAdcreation = new ExternalUserAzureAdcreation();
                                        externalUserAzureAdcreation.RequestType = CreateUserRequestApprovalBulkConstants.AF;
                                        externalUserAzureAdcreation.RequestId = auditFirmRequests.Id.ToString();
                                        externalUserAzureAdcreation.UserName = auditFirmRequests.Admin3UserName;
                                        externalUserAzureAdcreation.UserMailId = auditFirmRequests.Admin3UserId;
                                        _adatDBContext.ExternalUserAzureAdcreations.Add(externalUserAzureAdcreation);
                                        _adatDBContext.SaveChanges();
                                        var adminusername = _adatDBContext.UserPrivileges.Where(x => x.UserId == auditFirmRequests.Admin3UserId).Select(x => x.UserName).FirstOrDefault();
                                        if (string.IsNullOrEmpty(siteInfo.AdminUsers))
                                            siteInfo.AdminUsers = $"{auditFirmRequests.Admin3UserId}/{adminusername}";
                                        else
                                            siteInfo.AdminUsers = $"{siteInfo.AdminUsers},{auditFirmRequests.Admin3UserId}/{adminusername}";

                                        userDetail.Id = 0;
                                        userDetail.UserMailId = auditFirmRequests.Admin3UserId;
                                        CheckIfUserDetails(auditFirmRequests, ref userDetail);

                                        UserDetail isUserDetailExist = _adatDBContext.UserDetails.ToList().Where(p => !string.IsNullOrEmpty(p.UserMailId) && p.UserMailId.ToLower() == auditFirmRequests.Admin3UserId.ToLower()).ToList().FirstOrDefault();

                                        if (isUserDetailExist != null)
                                        {
                                            isUserDetailExist.UserMailId = auditFirmRequests.Admin3UserId;
                                            CheckIfUserDetails(auditFirmRequests, ref isUserDetailExist);

                                            _adatDBContext.UserDetails.Update(isUserDetailExist).Property(p => p.Id).IsModified = false;


                                        }
                                        else
                                            _adatDBContext.UserDetails.Add(userDetail);

                                        _adatDBContext.SaveChanges();

                                        var userByUserMail = _adatDBContext.UserPrivileges.Where(p => p.UserId == auditFirmRequests.Admin3UserId && p.PrivilegeId == AdminIdConstants.FirmAdminId && p.RequestId == auditFirmDetail.Id).FirstOrDefault();
                                        if (userByUserMail == null)
                                        {
                                            UserPrivilege newUserPrivilege = new UserPrivilege();
                                            newUserPrivilege.UserId = auditFirmRequests.Admin3UserId;
                                            newUserPrivilege.PrivilegeId = AdminIdConstants.FirmAdminId;
                                            newUserPrivilege.RequestType = CreateUserRequestApprovalBulkConstants.AF;
                                            newUserPrivilege.RequestId = auditFirmDetail.Id;
                                            newUserPrivilege.CreatedUserId = auditFirmRequests.CreatedUserId;
                                            newUserPrivilege.CreatedTimeStamp = DateTime.UtcNow;
                                            newUserPrivilege.LastModifiedUserId = auditFirmDetail.LastApprovalUserId;
                                            newUserPrivilege.LastModifiedTimeStamp = DateTime.UtcNow;
                                            newUserPrivilege.LastApprovalUserId = auditFirmDetail.LastApprovalUserId;
                                            newUserPrivilege.LastApprovalTimeStamp = DateTime.UtcNow;
                                            newUserPrivilege.UserTypeId = Constants.Internal;
                                            newUserPrivilege.ApproverId = auditFirmDetail.LastApprovalUserId;
                                            newUserPrivilege.ApproverStatusId = Constants.Approved;
                                            newUserPrivilege.PhoneNo = auditFirmRequests.Admin3MobileNo;
                                            newUserPrivilege.UserName = auditFirmRequests.Admin3UserName;
                                            newUserPrivilege.DesignationId = auditFirmRequests.Admin3DesignationId;
                                            newUserPrivilege.UserStatusId = User_status.Active;
                                            newUserPrivilege.UserInitials = auditFirmRequests.Admin3UserInitial;
                                            newUserPrivilege.OnBoardedDate = DateTime.UtcNow;
                                            CheckIfUserPrivilege(auditFirmRequests, ref newUserPrivilege);
                                            _adatDBContext.UserPrivileges.Add(newUserPrivilege);
                                            _adatDBContext.SaveChanges();
                                        }
                                    }


                                    var site_AuditFirmDetails = _adatDBContext.AuditFirmDetails.Where(p => p.Id == auditFirmDetailID).FirstOrDefault();
                                    siteInfo.Title = auditFirmRequests.FirmName;
                                    siteInfo.AuditFirmCode = site_AuditFirmDetails.FirmCode.ToString();
                              
                                    RealtimeRequest request = new RealtimeRequest();
                                    request.RequestId = auditFirmDetail.Id;
                                    request.Status = StatusConstants.NewState;
                                    request.CreatedTime = DateTime.Now;
                                    request.ModifiedTime = DateTime.Now;
                                    request.RequestType = RealTimeRequetsTypeConstants.AFO;
                                    _adatDBContext.RealtimeRequests.Add(request);
                                    _adatDBContext.SaveChanges();
                                    siteInfo.Requestor = auditFirmRequests.CreatedUserId;
                                    var resp = sharePointHelper.CreateAuditFirmSiteURL(JsonConvert.SerializeObject(siteInfo));
                                    if (!resp.ToLower().StartsWith(EngagementPlaceHolders.Success))
                                    {
                                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, null);
                                        response.Result = resp;
                                        if (firmRequestApprovalWithEmailDto.EmailNotificationDto != null)
                                        {
                                            firmRequestApprovalWithEmailDto.EmailNotificationDto.MailTo = auditFirmRequests.CreatedUserId;
                                            _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(firmRequestApprovalWithEmailDto.EmailNotificationDto));
                                            _adatDBContext.SaveChanges();
                                        }
                                        return response;
                                    }


                                }



                                if (firmRequestApprovalWithEmailDto.EmailNotificationDto != null)
                                {
                                    if (!string.IsNullOrEmpty(auditFirmRequests.AuditFirmRequestId))
                                        firmRequestApprovalWithEmailDto.EmailNotificationDto.MailBody = firmRequestApprovalWithEmailDto.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, auditFirmRequests.AuditFirmRequestId);
                                    else
                                        firmRequestApprovalWithEmailDto.EmailNotificationDto.MailBody = firmRequestApprovalWithEmailDto.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, "");

                                    _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(firmRequestApprovalWithEmailDto.EmailNotificationDto));
                                    _adatDBContext.SaveChanges();
                                }

                                string status = _adatDBContext.MasterApprovalStatuses.ToList().Where(p => p.Id == firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto.StatusId).ToList().FirstOrDefault().StatusName;

                                // return "Audit Firm Onboarding Request <<span class=\"request_id\">" + auditFirmRequests.AuditFirmRequestId + "</span>> " + status;
                                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateFirmRequestApprovalBulk.AFRA_Create_Suc, null);
                                response.ResponseMessage = response.ResponseMessage.ToString().Replace(EngagementPlaceHolders.RequestId, auditFirmRequests.AuditFirmRequestId.ToString());
                                response.ResponseMessage = response.ResponseMessage.ToString().Replace(EngagementPlaceHolders.Status, status);



                            }
                            else
                                // return "There is a pending approval for this audit firm request.";
                                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateFirmRequestApprovalBulk.AFRA_Create_Pend_App_Fail, null);

                        }
                        else
                            //return "There is no audit firm request found for approval.";
                            response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateFirmRequestApprovalBulk.AFRA_Create_NotFound_Fail, null);


                    }
                    else
                        // return "Audit Firm Request Approval table has no entry for Audit Firm request";
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateFirmRequestApprovalBulk.AFRA_Create_NoEntry_Fail, null);

                }
                else
                    // return "Info is not sufficient to create audit firm request form approval.";
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateFirmRequestApprovalBulk.AFRA_Create_Info_Fail, null);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        private static void CheckIfUserPrivilege(AuditFirmRequest? auditFirmRequests, ref UserPrivilege newUserPrivilege)
        {
            if (auditFirmRequests.Service1.HasValue)
                newUserPrivilege.ServiceId = auditFirmRequests.Service1.Value;

            else if (auditFirmRequests.Service2.HasValue)
                newUserPrivilege.ServiceId = auditFirmRequests.Service2.Value;

            else
                newUserPrivilege.ServiceId = auditFirmRequests.Service3.Value;

        }

        private static void CheckIfUserDetails(AuditFirmRequest? auditFirmRequests, ref UserDetail isUserDetailExist)
        {
            if (auditFirmRequests.Service1.HasValue)
                isUserDetailExist.ServiceId = auditFirmRequests.Service1.Value;

            else if (auditFirmRequests.Service2.HasValue)
                isUserDetailExist.ServiceId = auditFirmRequests.Service2.Value;

            else
                isUserDetailExist.ServiceId = auditFirmRequests.Service3.Value;

        }


        public List<string> CreateFirmRequestApprovalBulk(AuditFirmRequestApprovalBulkWithEmailDto firmRequestApprovalWithEmailDto)
        {

            string response = "";
            List<string> responseList = new();
            try
            {
                if (firmRequestApprovalWithEmailDto != null)
                {
                    foreach (AuditFirmRequestApprovalDto requestApproval in firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto)
                    {
                        var auditFirmRequestApprovals = _adatDBContext.AuditFirmRequestApprovals.Where(p => p.AuditFirmRequestId == requestApproval.AuditFirmRequestId).OrderBy(p => p.Versions).ToList().LastOrDefault();

                        AuditFirmRequest? auditFirmRequests = _adatDBContext.AuditFirmRequests.Where(p => p.Id == requestApproval.AuditFirmRequestId).ToList().FirstOrDefault();
                        if (auditFirmRequests != null && requestApproval != null)
                        {
                            if (requestApproval.IsSubmitted == true)
                            {
                                requestApproval.ApprovalTimeStamp = DateTime.UtcNow;
                                if (auditFirmRequestApprovals != null && auditFirmRequestApprovals.Versions > 0)
                                    requestApproval.Versions = auditFirmRequestApprovals.Versions + 1;
                                else
                                    requestApproval.Versions = 1;

                                _adatDBContext.AuditFirmRequestApprovals.Add(AutoMapping.Mapper.Map<AuditFirmRequestApproval>(requestApproval));
                                _adatDBContext.SaveChanges();

                                auditFirmRequests.StatusId = requestApproval.StatusId;
                                auditFirmRequests.LastApprovalUserId = requestApproval.ApprovalUserId;
                                auditFirmRequests.LastApprovalTimeStamp = requestApproval.ApprovalTimeStamp;
                                _adatDBContext.AuditFirmRequests.Update(AutoMapping.Mapper.Map<AuditFirmRequest>(auditFirmRequests)).Property(p => p.Id).IsModified = false;
                                _adatDBContext.SaveChanges();

                                
                                foreach (var approvalDto in firmRequestApprovalWithEmailDto.AuditFirmRequestApprovalDto)
                                {
                                    if (approvalDto.EmailNotificationDto != null)
                                    {
                                        if (!string.IsNullOrEmpty(approvalDto.AuditFirmRequestId?.ToString()))
                                            approvalDto.EmailNotificationDto.MailBody = approvalDto.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, approvalDto.AuditFirmRequestId.ToString());

                                        else
                                            approvalDto.EmailNotificationDto.MailBody = approvalDto.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, "");

                                        _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(approvalDto.EmailNotificationDto));
                                    }
                                }

                                _adatDBContext.SaveChanges();



                                string status = _adatDBContext.MasterApprovalStatuses.ToList().Where(p => p.Id == requestApproval.StatusId).ToList().FirstOrDefault().StatusName;

                                response = "Audit Firm Onboarding Request <<span class=\"request_id\">" + auditFirmRequests.AuditFirmRequestId + "</span>> " + status;
                                responseList.Add(response);

                            }
                            else
                                responseList.Add(MessageConstant.PendingApproval);
                        }
                        else
                        {
                            response = MessageConstant.NoRequestFound;
                            responseList.Add(response);
                            return responseList;
                        }
                    }

                    if (firmRequestApprovalWithEmailDto.networkFirmRequestApprovalDto != null && firmRequestApprovalWithEmailDto.networkFirmRequestApprovalDto.Count > 0)
                    {
                        foreach (NetworkFirmRequestApprovalDto networkRequest in firmRequestApprovalWithEmailDto.networkFirmRequestApprovalDto)
                        {
                            if (networkRequest != null)
                            {

                                if (networkRequest != null && networkRequest.Versions > 0)
                                    networkRequest.Versions = networkRequest.Versions + 1;
                                else
                                    networkRequest!.Versions = 1;

                                networkRequest.ApprovalTimeStamp = DateTime.UtcNow;
                                var networkFirmRequestApprovalLocal = AutoMapping.Mapper.Map<NetworkFirmApproval>(networkRequest);
                                NetworkFirmRequest? networkFirmRequest = _adatDBContext.NetworkFirmRequests.ToList().Where(p => p.Id == networkRequest.NetworkFirmRequestId).ToList().FirstOrDefault();
                                if (networkFirmRequest != null)
                                {
                                    networkFirmRequest.LastModifiedUserId = networkRequest.ApprovalUserId;
                                    networkFirmRequest.LastModifiedTimeStamp = DateTime.UtcNow;
                                    networkFirmRequest.StatusId = networkRequest.StatusId;
                                    networkFirmRequest.LastApprovalTimeStamp = DateTime.UtcNow;
                                    networkFirmRequest.LastApprovalUserId = networkRequest.ApprovalUserId;
                                    _adatDBContext.NetworkFirmRequests.Update(networkFirmRequest).Property(p => p.Id).IsModified = false; ;

                                    _adatDBContext.NetworkFirmApprovals.Add(networkFirmRequestApprovalLocal);


                 

                                    _adatDBContext.SaveChanges();

                                    string status = _adatDBContext.MasterApprovalStatuses.ToList().Where(p => p.Id == networkRequest.StatusId).ToList().FirstOrDefault().StatusName;

                                    responseList.Add("Network Firm Onboarding Request <<span class=\"request_id\">" + networkFirmRequest.NetworkFirmRequestId + "</span>> " + status);
                                }
                                else
                                    responseList.Add(MessageConstant.NoNetworkRequestData);
                            }
                            else
                                responseList.Add(MessageConstant.InsufficientInfoNetworkFirmRequest);
                        }

                    }
                    return responseList;
                }
                else
                {
                    response = MessageConstant.InsufficientInfoAuditFirmRequestApproval;
                    responseList.Add(response);
                }

                return responseList;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        #endregion

        #region TandF - Update
        public string UpdateAuditFirmRequestApproval(AuditFirmRequestApprovalDto auditFirmRequestApprovalDto)
        {
            try
            {
                if (auditFirmRequestApprovalDto != null)
                {
                    var auditFirmRequestApprovalLocal = AutoMapping.Mapper.Map<AuditFirmRequestApproval>(auditFirmRequestApprovalDto);
                    _adatDBContext.AuditFirmRequestApprovals.Update(auditFirmRequestApprovalLocal).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();
                    return MessageConstant.AuditFirmRequestApprovalUpdated;
                }
                else
                    return MessageConstant.InsufficientInfoUpdateAuditFirmRequestApproval;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<string> UpdateAuditFirmDetails(AuditFirmDetailDto auditFirmDetailDto)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                if (auditFirmDetailDto != null)
                {
                    var auditFirmDetailLocal = AutoMapping.Mapper.Map<AuditFirmDetail>(auditFirmDetailDto);
                    AuditFirmDetail auditFirmDetail = _adatDBContext.AuditFirmDetails.Where(p => p.Id == auditFirmDetailDto.Id).ToList().FirstOrDefault();
                    if (auditFirmDetail != null && auditFirmDetail.StatusId != 1)
                    {
                        AuditFirmDetailsReapproval auditFirmDetailsReapproval = AutoMapping.Mapper.Map<AuditFirmDetailsReapproval>(auditFirmDetailDto);
                        auditFirmDetailsReapproval.Id = 0;
                        _adatDBContext.AuditFirmDetailsReapprovals.Add(auditFirmDetailsReapproval);
                        AuditFirmTrialInfo auditFirmTrialInfo = new AuditFirmTrialInfo();
                        auditFirmTrialInfo.TimeStamp = DateTime.Now;
                        auditFirmTrialInfo.AuditFirmOnboardingId = auditFirmDetailDto.Id;
                        auditFirmTrialInfo.UserId = auditFirmDetailDto.CreatedUserId;
                        auditFirmTrialInfo.AfterSnapshot = JsonConvert.SerializeObject(_adatDBContext.AuditFirmDetails.ToList().Where(p => p.Id == auditFirmDetailDto.Id).ToList().First());
                        auditFirmTrialInfo.BeforeSnapshot = JsonConvert.SerializeObject(auditFirmTrialInfo);
                        _adatDBContext.AuditFirmTrialInfos.Add(auditFirmTrialInfo);
                        _adatDBContext.SaveChanges();
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.AFD_Update_ReAppr_Suc, null);

                        //return "AuditFirm Reapproval details added successfully.";

                    }
                    else
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.AFD_Update_Pend_Fail, null);

                    // return "AuditFirm details already pending status.";
                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.AFD_Update_Info_Fail, null);

                // return "Info is not sufficient to update audit firm details.";
            }
            catch (Exception ex)
            {
              
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;
        }
        public string UpdateWorkList(WorkListDto workListDto)
        {
            try
            {
                if (workListDto != null)
                {
                    _adatDBContext.WorkLists.Update(AutoMapping.Mapper.Map<WorkList>(workListDto)).Property(p => p.Id).IsModified = false; ;
                    _adatDBContext.SaveChanges();
                    return MessageConstant.WorklistUpdateSuccessful;
                }
                else
                    return MessageConstant.InsufficientInfoToCreateOnboardRequest;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateAuditFirmDetailsReapprovals(AuditFirmDetailsReapprovalDto auditFirmDetailsReapprovalDto)
        {
            try
            {
                if (auditFirmDetailsReapprovalDto != null)
                {
                    var auditFirmDetailsReapprovalLocal = AutoMapping.Mapper.Map<AuditFirmDetailsReapproval>(auditFirmDetailsReapprovalDto);
                    _adatDBContext.AuditFirmDetailsReapprovals.Update(auditFirmDetailsReapprovalLocal);
                    _adatDBContext.SaveChanges();
                    return MessageConstant.AuditFirmDetailsReapprovalUpdated;
                }
                else
                    return MessageConstant.InsufficientInfoToUpdateReapproval;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
      
        public APIResponseDTO<FirmResponse> UpdateAuditFirmRequest(AuditFirmRequestBaseDto auditFirmRequestBaseDto)
        {
            var response = new APIResponseDTO<FirmResponse>();
            FirmResponse resp = new FirmResponse();
            string base64 = string.Empty;

            try
            {
                if (auditFirmRequestBaseDto != null && auditFirmRequestBaseDto.AuditFirmRequestDto != null)
                {
                    var auditFirmRequest = _adatDBContext.AuditFirmRequests.FirstOrDefault(p => p.Id == auditFirmRequestBaseDto.AuditFirmRequestDto.Id
                                            && p.CreatedUserId == auditFirmRequestBaseDto.AuditFirmRequestDto.CreatedUserId
                                            && p.AfurlId == auditFirmRequestBaseDto.AuditFirmRequestDto.AfurlId);

                    if (auditFirmRequest != null)
                    {
                        //To check if incoming status is pending
                        if (auditFirmRequest.StatusId == Constants.Pending && auditFirmRequestBaseDto.AuditFirmRequestDto.StatusId == Constants.Pending)
                            response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.AFR_Update_Pending_Fail, null);

                        //resp.errorResponse = "Already in pending";
                        else
                        {

                            base64 = auditFirmRequestBaseDto.AuditFirmRequestDto.FirmResgistrationCertificate;
                            auditFirmRequestBaseDto.AuditFirmRequestDto.Id = auditFirmRequest.Id;
                            auditFirmRequestBaseDto.AuditFirmRequestDto.LastModifiedTimeStamp = DateTime.UtcNow;
                            auditFirmRequestBaseDto.AuditFirmRequestDto.FirmResgistrationCertificate = string.Empty;

                            if (!string.IsNullOrEmpty(base64))
                            {
                                string fileName = $"{auditFirmRequestBaseDto.AuditFirmRequestDto.FirmName}_{auditFirmRequestBaseDto.AuditFirmRequestDto.AuditFirmRequestId}";
                                auditFirmRequestBaseDto.AuditFirmRequestDto.Pdfurl = sharePointHelper.UploadFileInSharePointSite(base64, fileName, true);
                            }


                            _adatDBContext.AuditFirmRequests.Update(AutoMapping.Mapper.Map<AuditFirmRequest>(auditFirmRequestBaseDto.AuditFirmRequestDto)).Property(p => p.Id).IsModified = false;
                            _adatDBContext.SaveChanges();

                            //Entry will not be made in approval table when status is Draft
                            if (auditFirmRequestBaseDto.AuditFirmRequestApprovalDto != null && auditFirmRequestBaseDto.AuditFirmRequestApprovalDto.Count() > 0 && auditFirmRequestBaseDto.AuditFirmRequestDto.StatusId != Constants.Draft)
                            {
                                var auditFirmRequestLocal = _adatDBContext.AuditFirmRequests.Where(p => p.FirmRegistrationNumber == auditFirmRequestBaseDto.AuditFirmRequestDto.FirmRegistrationNumber).ToList().LastOrDefault();

                                if (auditFirmRequestLocal != null)
                                {

                                    var auditFirmRequestApprovals = _adatDBContext.AuditFirmRequestApprovals.Where(p => p.AuditFirmRequestId == auditFirmRequestLocal.Id).ToList().LastOrDefault();

                                    if (auditFirmRequestApprovals == null)
                                        auditFirmRequestBaseDto.AuditFirmRequestApprovalDto[0].Versions = 1;

                                    else
                                    {
                                        auditFirmRequestApprovals = _adatDBContext.AuditFirmRequestApprovals.Where(p => p.AuditFirmRequestId == auditFirmRequestLocal.Id).OrderBy(p => p.Versions).ToList().LastOrDefault();
                                        auditFirmRequestBaseDto.AuditFirmRequestApprovalDto[0].Versions = auditFirmRequestApprovals.Versions + 1;
                                    }
                                    auditFirmRequestBaseDto.AuditFirmRequestApprovalDto[0].AuditFirmRequestId = auditFirmRequestLocal.Id;
                                    auditFirmRequestBaseDto.AuditFirmRequestApprovalDto[0].ApprovalTimeStamp = DateTime.UtcNow;
                                    _adatDBContext.AuditFirmRequestApprovals.Add(AutoMapping.Mapper.Map<AuditFirmRequestApproval>(auditFirmRequestBaseDto.AuditFirmRequestApprovalDto[0]));
                                    _adatDBContext.SaveChanges();
                                }
                                else
                                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.AFR_Update_No_Req_App_Fail, null);
                                //resp.errorResponse = "There is no request created for this approval.";

                            }
                            if (auditFirmRequestBaseDto.EmailNotificationDto != null && auditFirmRequestBaseDto.EmailNotificationDto.MailTo != null && auditFirmRequestBaseDto.AuditFirmRequestDto.StatusId != Constants.Draft)
                            {
                                if (!string.IsNullOrEmpty(auditFirmRequestBaseDto.AuditFirmRequestDto.AuditFirmRequestId))
                                    auditFirmRequestBaseDto.EmailNotificationDto.MailBody = auditFirmRequestBaseDto.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, auditFirmRequestBaseDto.AuditFirmRequestDto.AuditFirmRequestId);
                                else
                                    auditFirmRequestBaseDto.EmailNotificationDto.MailBody = auditFirmRequestBaseDto.EmailNotificationDto.MailBody.Replace(EngagementPlaceHolders.Email_RequestId, "");


                                _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(auditFirmRequestBaseDto.EmailNotificationDto));

                                _adatDBContext.SaveChanges();
                            }
                            else if (auditFirmRequestBaseDto.EmailNotificationDto != null && auditFirmRequestBaseDto.EmailNotificationDto.MailTo == null)
                            {
                                //TODO
                                // resp.errorResponse = "Mail not sent as mailto value is null";
                                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.AFR_Update_Mail_Fail, null);
                            }

                            // resp.Result = "Audit Firm Onboarding Request <<span class=\"request_id\">" + auditFirmRequestBaseDto.AuditFirmRequestDto.AuditFirmRequestId + "</span>> Submitted";

                            response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.AFR_Update_Suc, null);
                            response.ResponseMessage = response.ResponseMessage.ToString().Replace(EngagementPlaceHolders.RequestId, auditFirmRequestBaseDto.AuditFirmRequestDto.AuditFirmRequestId.ToString());
                            response.Result = resp;

                        }
                    }
                    else
                        // resp.errorResponse = "No request found for updation";
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.AFR_Update_Req_Notfound_Fail, null);
                }
                else
                    //resp.errorResponse = "Info is not sufficient to update audit firm request.";
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.AFR_Update_Info_Fail, null);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<string> UpdateAuditFirmBranchBulk(AuditFirmBranchBulkUpdate auditFirmBranchBulkUpdate)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                if (auditFirmBranchBulkUpdate != null)
                {
                    if (auditFirmBranchBulkUpdate.AuditFirmBranchToAdd != null && auditFirmBranchBulkUpdate.AuditFirmBranchToAdd.Count > 0)
                    {
                        _adatDBContext.AuditFirmBranches.AddRange(AutoMapping.Mapper.Map<List<AuditFirmBranch>>(auditFirmBranchBulkUpdate.AuditFirmBranchToAdd));
                        _adatDBContext.SaveChanges();
                    }
                    if (auditFirmBranchBulkUpdate.AuditFirmBranchToUpdate != null && auditFirmBranchBulkUpdate.AuditFirmBranchToUpdate.Count > 0)
                    {
                        _adatDBContext.AuditFirmBranches.UpdateRange(AutoMapping.Mapper.Map<List<AuditFirmBranch>>(auditFirmBranchBulkUpdate.AuditFirmBranchToUpdate));
                        _adatDBContext.SaveChanges();
                    }
                    if (auditFirmBranchBulkUpdate.AuditFirmBranchToDelete != null && auditFirmBranchBulkUpdate.AuditFirmBranchToDelete.Count > 0)
                    {
                        _adatDBContext.AuditFirmBranches.RemoveRange(AutoMapping.Mapper.Map<List<AuditFirmBranch>>(auditFirmBranchBulkUpdate.AuditFirmBranchToDelete));
                        _adatDBContext.SaveChanges();
                    }

                    if (auditFirmBranchBulkUpdate.EmailNotificationDto != null && auditFirmBranchBulkUpdate.EmailNotificationDto.Any())
                    {
                        foreach (var eamil in auditFirmBranchBulkUpdate.EmailNotificationDto)
                            _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(eamil));

                        _adatDBContext.SaveChanges();

                    }
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.AFB_Update_Suc, null);

                    if (auditFirmBranchBulkUpdate.auditFirmDetailsToUpdate != null)
                    {
                        var auditfirmdetails = _adatDBContext.AuditFirmDetails.FirstOrDefault(x => x.Id == auditFirmBranchBulkUpdate.auditFirmDetailsToUpdate.auditFirmDetailsId);
                        if (auditfirmdetails != null)
                        {
                            auditfirmdetails.Aqmmscore = auditFirmBranchBulkUpdate.auditFirmDetailsToUpdate.aqmmScore;
                            _adatDBContext.AuditFirmDetails.Update(auditfirmdetails);
                            _adatDBContext.SaveChanges();
                        }
                    }

                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.AFB_Update_Info_Fail, null);
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public string UpdateAuditFirmBranch(AuditFirmBranchDto auditFirmBranchDto)
        {
            try
            {
                if (auditFirmBranchDto != null)
                {
                    var auditFirmBranchLocal = AutoMapping.Mapper.Map<AuditFirmBranch>(auditFirmBranchDto);
                    _adatDBContext.AuditFirmBranches.Update(auditFirmBranchLocal).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();
                    return MessageConstant.AuditFirmBranchUpdateSuccessMessage;
                }
                else
                    return MessageConstant.InsufficientInfoToUpdateBranch;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateAuditFirmService(AuditFirmServiceDto auditFirmService)
        {
            try
            {
                if (auditFirmService != null)
                {
                    var auditFirmServiceLocal = AutoMapping.Mapper.Map<AuditFirmService>(auditFirmService);
                    _adatDBContext.AuditFirmServices.Update(auditFirmServiceLocal).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();
                    return MessageConstant.AuditFirmServiceUpdated;
                }
                else
                    return MessageConstant.InsufficientInfoToUpdateService;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateTandFRequestBulk(List<TandFBulkUpdateRequestDto> tandFBulkUpdateRequestDto)
        {
            try
            {
                if (tandFBulkUpdateRequestDto != null && tandFBulkUpdateRequestDto.Count > 0)
                {

                    foreach (TandFBulkUpdateRequestDto tandf in tandFBulkUpdateRequestDto)
                    {
                        TandFadminRequest? tandFAdminRequest = _adatDBContext.TandFadminRequests.Where(o => o.Id == tandf.Id).FirstOrDefault();
                        tandFAdminRequest!.RequestStatus = tandf.RequestStatus;
                        tandFAdminRequest.CancellationReason = tandf.CancellationReason;
                        _adatDBContext.Update(tandFAdminRequest);
                    }

                    _adatDBContext.SaveChanges();
                    return MessageConstant.TandFRequestUpdated;
                }
                else
                    return MessageConstant.TandFRequestUpdateFailed;

            }
            catch (Exception ex)
            {

                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public string UpdateTandFRequest(TandFUpdateRequestDto tandFUpdateRequestDto)
        {
            try
            {
                if (tandFUpdateRequestDto != null)
                {
                    TandFadminRequest? tandFAdminRequest = _adatDBContext.TandFadminRequests.Where(o => o.Id == tandFUpdateRequestDto.Id).FirstOrDefault();
                    tandFAdminRequest!.RequestStatus = tandFUpdateRequestDto.RequestStatus;
                    _adatDBContext.TandFadminRequests.Update(tandFAdminRequest);

                    _adatDBContext.SaveChanges();
                    return MessageConstant.TandFRequestUpdated;
                }
                else
                    return MessageConstant.TandFRequestUpdateFailed;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public string TestAPI()
        {
            try
            {
                return sharePointHelper.GetAppSettingsURL();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public string CloseAuditFirmRequest(string afCode)
        {
            try
            {
                var auditFirmReq = _adatDBContext.AuditFirmRequests.FirstOrDefault(p => p.AuditFirmRequestId == afCode);
                if (auditFirmReq != null)
                {
                    auditFirmReq.StatusId = TandFAdminStausConstants.Closed;
                    _adatDBContext.Update(auditFirmReq);
                    _adatDBContext.SaveChanges();
                    return TandFAdmin.CloseAuditFirmRequestSuccess;
                }
                return TandFAdmin.FirmNotFound;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                return "Error:" + ex.Message;
            }
        }

        public string TestSiteCreation()
        {
            try
            {
                AuditFirmSiteCreationReq siteInfo = new AuditFirmSiteCreationReq();
                siteInfo.Title = "AJA";
                siteInfo.AuditFirmCode = "AF1100007";
                siteInfo.AdminUsers = "ravi.d@ajafirm.com";
                var resp = sharePointHelper.CreateAuditFirmSiteURL(JsonConvert.SerializeObject(siteInfo));
                if (resp.ToLower().StartsWith("success"))
                    return resp;
                else return "error";
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public List<AuditFirmClientDetailsDto> GetAuditFirmClientDetailsbyFirmId(int firmDetailsID)
        {
            try
            {
                var response = AutoMapping.Mapper.Map<List<AuditFirmClientDetailsDto>>(_adatDBContext.AuditFirmClientDetails.Where(p => p.FirmDetailsId == firmDetailsID).ToList());
                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        
        public APIResponseDTO<bool> CheckIsRegistrationNumberValid(string RegistrationNumber, int Id)
        {
            var response = new APIResponseDTO<bool>();
            try
            {
                var auditFirmRequestRegisternum = _adatDBContext.AuditFirmRequests.FirstOrDefault(x => x.FirmRegistrationNumber == RegistrationNumber && x.Id != Id);
                var auditfirmRegnum = _adatDBContext.AuditFirmDetails.FirstOrDefault(x => x.FirmRegistrationNumber == RegistrationNumber);

                if (auditFirmRequestRegisternum != null || auditfirmRegnum != null)
                    response.Result = false;

                else
                    response.Result = true;

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }


        public APIResponseDTO<AuditFirmReapprovalWorklistdto> CreateAuditFirmDetailsReapprovalWorklist(AuditFirmReapprovalWorklistdto auditFirmReapproval)
        {
            var response = new APIResponseDTO<AuditFirmReapprovalWorklistdto>();

            try
            {
                var existreapproval = _adatDBContext.AuditFirmDetailsReapprovals.SingleOrDefault(x => x.Id == auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.AuditFirmDetailsReapprovalId);

                var existingFirm = _adatDBContext.AuditFirmDetails
                                  .SingleOrDefault(x => x.Id == existreapproval.AuditFirmDetailsId);

                if (existingFirm != null)
                {

                    var existingStatus = _adatDBContext.AuditFirmDetailsReapprovals
                                        .FirstOrDefault(x => x.Id == auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.AuditFirmDetailsReapprovalId 
                                        && x.StatusId == Approval_Status.Pending);


                    if (existingStatus != null && existingStatus.StatusId == auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.StatusId)
                    {
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, ToastMessagesConstants.CreateAuditFirmDetailsReapprovalWorklist.AFD_Create_Pend_Fail, null);
                        return response;
                    }

                  
                    var worklistDto = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto;
                    var latestVersion = _adatDBContext.AuditFirmDetailsReApprovalWorklists
                            .Where(x => x.AuditFirmDetailsReapprovalId == worklistDto.AuditFirmDetailsReapprovalId)
                            .OrderByDescending(x => x.Version)
                            .Select(x => x.Version)
                            .FirstOrDefault();

                    worklistDto.Version = (latestVersion ?? 0) + 1;


                    var auditFirmWorklistEntities = AutoMapping.Mapper.Map<AuditFirmDetailsReApprovalWorklist>(auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto);

                    _adatDBContext.AuditFirmDetailsReApprovalWorklists.Add(auditFirmWorklistEntities);
                    _adatDBContext.SaveChanges();

                    existreapproval.StatusId = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.StatusId;
                    existreapproval.ApprovalUserId = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.ApprovalUserId;
                    existreapproval.ApprovalUserName = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.ApprovalUserName;
                    existreapproval.ApprovalTimeStamp = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.ApporvalTimestamp;

                    _adatDBContext.AuditFirmDetailsReapprovals.Update(existreapproval);
                    _adatDBContext.SaveChanges();



                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateAuditFirmDetailsReapprovalWorklist.AFD_Create_ReApprWork_Suc, null);

                    if (auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.StatusId == Approval_Status.Approved)
                    {
                        var existingReapproval = _adatDBContext.AuditFirmDetailsReapprovals.FirstOrDefault(x => x.Id == auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.AuditFirmDetailsReapprovalId);

                        var existingEntity = _adatDBContext.AuditFirmDetails.FirstOrDefault(x => x.Id == existingReapproval.AuditFirmDetailsId);



                        if (existingEntity != null)
                        {
                            
                            if (!string.IsNullOrEmpty(existingReapproval.FirmRegistrationNumber))
                                existingEntity.FirmRegistrationNumber = existingReapproval.FirmRegistrationNumber;

                            if (!string.IsNullOrEmpty(existingReapproval.FirmName))
                                existingEntity.FirmName = existingReapproval.FirmName;

                            if (!string.IsNullOrEmpty(existingReapproval.AddressLine1))
                                existingEntity.Address1 = existingReapproval.AddressLine1;

                            if (!string.IsNullOrEmpty(existingReapproval.AddressLine2))
                                existingEntity.Address2 = existingReapproval.AddressLine2;

                            if (existingReapproval.CityId != null && existingReapproval.CityId != 0)
                                existingEntity.CityId = existingReapproval.CityId;

                            if (!string.IsNullOrEmpty(existingReapproval.Zipcode))
                                existingEntity.ZipCode = existingReapproval.Zipcode;

                            if (existingReapproval.StateId != null && existingReapproval.StateId != 0)
                                existingEntity.StateId = existingReapproval.StateId;

                            if (existingReapproval.CountryId != null && existingReapproval.CountryId != 0)
                                existingEntity.CountryId = existingReapproval.CountryId;

                            existingEntity.StatusId = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.StatusId;
                            existingEntity.LastApprovalUserId = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.ApprovalUserId;
                            existingEntity.LastApprovalTimeStamp = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.ApporvalTimestamp;
                            existingEntity.LastModifiedUserId = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.ApprovalUserId;
                            existingEntity.LastModifiedTimeStamp = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.ApporvalTimestamp;
                            existingEntity.LastModifiedUserName = auditFirmReapproval.auditFirmDetailsReApprovalsWorklistdto.ApprovalUserName;
                            
                            _adatDBContext.AuditFirmDetails.Update(existingEntity);
                            _adatDBContext.SaveChanges();
                        }

                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateAuditFirmDetailsReapprovalWorklist.AFD_Create_ReApprWork_App_Suc, null);
                        response.ResponseMessage = response.ResponseMessage.Replace(EngagementPlaceHolders.AuditFirmCode, existingEntity.FirmCode);

                    }


                    if (auditFirmReapproval.EmailNotificationDto != null)
                    {
                        _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(auditFirmReapproval.EmailNotificationDto));
                        _adatDBContext.SaveChanges();
                    }
                }
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }

            return response;
        }

        public APIResponseDTO<List<AuditFirmServiceDto>> GetAuditFirmService(int AuditFirmId)
        {
            var response = new APIResponseDTO<List<AuditFirmServiceDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                var auditServices = AutoMapping.Mapper.Map<List<AuditFirmServiceDto>>(_adatDBContext.AuditFirmServices.Where(x => x.AuditFirmDetailsId == AuditFirmId && x.ServiceStatusId == User_status.Active).ToList());
                var masterService = _adatDBContext.MasterServices.ToList();
                foreach (var items in auditServices)
                    items.ServiceName = masterService.Where(x => x.Id == items.MasterServiceId).FirstOrDefault().ServiceName;

                response.Result = auditServices;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;

        }
        public APIResponseDTO<PlanChangeRequestUsers> GetUserDetailsByPlanChangeRequestId(int PlanChangeRequestId)
        {
            var response = new APIResponseDTO<PlanChangeRequestUsers>();
            try
            {
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);

                var planChangeRequest = _adatDBContext.PlanChangeRequests.FirstOrDefault(x => x.Id == PlanChangeRequestId);

                if (planChangeRequest != null)
                {
                    var planchangeRequestResponse = new PlanChangeRequestUsers
                    {
                        planChangeRequestUsersDetails = new List<UserStatusChangeDetails>(),
                        comments = new List<PlanchangerequestApprovalDto>()
                    };

                    var userPlanChangeList = _adatDBContext.UserPlanChangeLists.Where(x => x.PlanChangeReqId == planChangeRequest.Id)
                                            .ToList();

                    var planChangeRequestApprovals = _adatDBContext.PlanchangeRequestApprovals
                                                    .Where(x => x.PlanchangeRequestId == PlanChangeRequestId)
                                                    .ToList();

                    var userChangeRequest = _adatDBContext.UserChangeRequests.Where(x => x.RequestId == planChangeRequest.FirmId
                                            && x.Planchangereq == planChangeRequest.Id).ToList();


                    if (planChangeRequest.Type.ToLower() == PlanChangeConstants.ChangeRequest.ToLower())
                        planchangeRequestResponse.planChangeRequestUsersDetails = FetchUserDetailsForChangeRequest(userChangeRequest, planChangeRequest.FirmId, planChangeRequest.Code);

                    else if (planChangeRequest.Type.ToLower() == PlanChangeConstants.OffBoard.ToLower())
                    {
                        var userOffboardedRequest = _adatDBContext.PlanChangeRequests.FirstOrDefault(x => x.Id == PlanChangeRequestId && x.Type.ToLower() == PlanChangeConstants.OffBoard.ToLower());
                        if (userOffboardedRequest != null)
                            planchangeRequestResponse.userOffBoardedDtos = FetchUserDetailsForOffBoard(userPlanChangeList, planChangeRequest.FirmId, userOffboardedRequest.Code);

                    }

                    //Comment and other details for all the flow

                    if (planChangeRequestApprovals != null)
                    {
                        var mappedApprovals = new List<PlanchangerequestApprovalDto>();
                        foreach (var approval in planChangeRequestApprovals)
                        {
                            var approvalDto = new PlanchangerequestApprovalDto
                            {
                                PlanchangeRequestId = approval?.PlanchangeRequestId,
                                ApprovalTimeStamp = approval?.ApprovalTimeStamp,
                                Comments = approval?.Comments,
                                StatusId = approval?.StatusId
                            };

                            // Map CreatedByUserId or ApproverUserId based on status id
                            if (approval?.StatusId == Approval_Status.Pending)
                            {
                                approvalDto.ApprovalUserId = planChangeRequest.CreatedBy;
                                approvalDto.ApprovalUserName = GetUserNameByEmail(planChangeRequest.CreatedBy, planChangeRequest.FirmId);
                            }
                            else if(approval?.StatusId == Approval_Status.SentBack)
                            {
                                approvalDto.ApprovalUserId = planChangeRequest.ApprovedBy;
                                approvalDto.ApprovalUserName = GetUserNameByEmail(planChangeRequest.ApprovedBy, planChangeRequest.FirmId);
                            }
                            mappedApprovals.Add(approvalDto);
                        }
                        planchangeRequestResponse.comments = mappedApprovals;
                    }
                    
                    response.Result = planchangeRequestResponse;
                }
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        private string? GetUserNameByEmail(string? userId, int firmId)
        {
            var userPriviligeDetail = _adatDBContext.UserPrivileges.FirstOrDefault(x => x.UserId == userId && x.RequestId == firmId);
            return userPriviligeDetail?.UserName ?? string.Empty;
        }

        private List<UserStatusChangeDetails> FetchUserDetailsForChangeRequest(List<UserChangeRequest> userChangeRequests, int firmID, string code)
        {
            var userDetails = new List<UserStatusChangeDetails>();
            var masterPrivileges = _adatDBContext.MasterPrivileges.ToList();
            var masterDesignations = _adatDBContext.MasterDesignations.ToList();
            var services = _adatDBContext.MasterServices.ToList();
            var userTypes = _adatDBContext.MasterUserTypes.ToList();
            var masterUserStatus = _adatDBContext.MasterUserStatuses.ToList();

            var privileageData = _adatDBContext.UserChangeRequests.Where(x => x.RequestId == firmID).ToList();

            foreach (var userChangeRequest in userChangeRequests)
            {
                var userPrivileage = privileageData.FirstOrDefault(x => x.UserId == userChangeRequest.UserId && x.Planchangereq == userChangeRequest.Planchangereq);

                var user = new UserStatusChangeDetails
                {
                    UserId = userChangeRequest.UserId,
                    PhoneNo = userPrivileage?.PhoneNo,
                    UserName = userPrivileage?.UserName,
                    ApproverId = userPrivileage?.ApproverId,
                    PrivilegeId = userPrivileage?.PrivilegeId,
                    Privilege = masterPrivileges.FirstOrDefault(x => x.Id == userPrivileage?.PrivilegeId)?.Adatprivileges,
                    DesignationId = userPrivileage?.DesignationId,
                    Designation = masterDesignations.FirstOrDefault(x => x.Id == userPrivileage?.DesignationId)?.Designation,
                    SubscriptionCategory = services.FirstOrDefault(x => x.Id == userPrivileage?.ServiceId)?.ServiceName,
                    ServiceId = userPrivileage?.ServiceId,
                    UserTypeName = userTypes.FirstOrDefault(x => x.Id == userPrivileage?.UserTypeId)?.Type,
                    UserTypeId = userPrivileage?.UserTypeId,
                    RequestId = userPrivileage?.RequestId,
                    RequestCode = code,
                    OnBoardingDate = userPrivileage?.OnBoardedDate,
                    OffBoardedDate = userPrivileage?.OffBoardedDate,
                    UserInitials = userPrivileage?.UserInitials,
                    Status = userPrivileage?.UserStatusId,
                    Id = userPrivileage?.Id,
                    
                    
                };

                SetChangeFlags(user, userChangeRequest);
                userDetails.Add(user);
            }
            return userDetails;
        }

        private void SetChangeFlags(UserStatusChangeDetails user, UserChangeRequest userChangeRequest)
        {
            try
            {
                var userPrivilegMasterDetails = _adatDBContext.UserPrivileges
                        .FirstOrDefault(x => x.UserId == userChangeRequest.UserId && x.RequestId == userChangeRequest.RequestId);

                if(userPrivilegMasterDetails != null)
                {
                    user.IsUserNameChanged = userChangeRequest.UserName != userPrivilegMasterDetails?.UserName;
                    user.IsPhoneNoChanged = userChangeRequest.PhoneNo != userPrivilegMasterDetails?.PhoneNo;
                    user.IsUserTypeChanged = userChangeRequest.UserTypeId != userPrivilegMasterDetails?.UserTypeId;
                    user.IsDesignationIdChanged = userChangeRequest.DesignationId != userPrivilegMasterDetails?.DesignationId;
                    user.IsPrivilegeChanged = userChangeRequest.PrivilegeId != userPrivilegMasterDetails?.PrivilegeId;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        private List<UserStatusChangeDetails> FetchUserDetailsForOffBoard(List<UserPlanChangeList> userPlanChangeLists, int firmID, string code)
        {
            var userDetails = new List<UserStatusChangeDetails>();
            var masterPrivileges = _adatDBContext.MasterPrivileges.ToList();
            var masterDesignations = _adatDBContext.MasterDesignations.ToList();
            var services = _adatDBContext.MasterServices.ToList();
            var userTypes = _adatDBContext.MasterUserTypes.ToList();
            var masterUserStatus = _adatDBContext.MasterUserStatuses.ToList();

            var privileageData = _adatDBContext.UserPrivileges.Where(x => x.RequestId == firmID).ToList();

            foreach (var userPlanChange in userPlanChangeLists)
            {
                var userPrivileage = privileageData.FirstOrDefault(x => x.UserId == userPlanChange.UserId);

                var user = new UserStatusChangeDetails
                {
                    UserId = userPlanChange.UserId,
                    PhoneNo = userPrivileage?.PhoneNo,
                    UserName = userPrivileage?.UserName,
                    ApproverId = userPrivileage?.ApproverId,
                    PrivilegeId = userPrivileage?.PrivilegeId,
                    Privilege = masterPrivileges.FirstOrDefault(x => x.Id == userPrivileage?.PrivilegeId)?.Adatprivileges,
                    DesignationId = userPrivileage?.DesignationId,
                    Designation = masterDesignations.FirstOrDefault(x => x.Id == userPrivileage?.DesignationId)?.Designation,
                    SubscriptionCategory = services.FirstOrDefault(x => x.Id == userPrivileage?.ServiceId)?.ServiceName,
                    ServiceId = userPrivileage?.ServiceId,
                    UserTypeName = userTypes.FirstOrDefault(x => x.Id == userPrivileage?.UserTypeId)?.Type,
                    UserTypeId = userPrivileage?.UserTypeId,
                    RequestId = userPrivileage?.RequestId,
                    RequestCode = code,
                    OnBoardingDate = userPrivileage?.OnBoardedDate,
                    OffBoardedDate = userPrivileage?.OffBoardedDate,
                    UserInitials = userPrivileage?.UserInitials,
                    Status = userPrivileage?.UserStatusId,
                    Id = userPrivileage?.Id
                };
                userDetails.Add(user);
            }
            return userDetails;
        }

        #endregion


    }
}

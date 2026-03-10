
using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Mapper;
using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using Newtonsoft.Json;
using SampleProjectAPI.Models;
using System.Buffers.Text;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using ADATAuditProcessApp.Helper.Interface;
using Azure;
using AngleSharp.Io;
using ADAT.Domain.DBModels;
using ADAT.Application.APIModels;
using ADAT.Application.Helper;

namespace ADATAuditProcessApp.Repository
{
    public class NetworkRepository : INetworkRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly AppSettings _appSettings;
        public SharePointHelper sharePointHelper;

        private ICommonService _commonService;

        public NetworkRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, IOptions<AppSettings> appSettings, ICommonService commonService)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            _appSettings = appSettings.Value;
            sharePointHelper = new SharePointHelper(_aPIErrorHelper, _appSettings);
            _commonService = commonService;
        }

        #region Network - Get
        public List<NetworkFirmRequestBaseDto> GetAllNetworkFirmRequest()
        {
            try
            {

                List<NetworkFirmRequestBaseDto> networkFirmRequestBaseDtos = new List<NetworkFirmRequestBaseDto>();

                var networkFirmRequests = _adatDBContext.NetworkFirmRequests.ToList();
                var networkFirmRequestApprovals = _adatDBContext.NetworkFirmApprovals.ToList();


                if (networkFirmRequests != null && networkFirmRequests.Count > 0)
                {
                    foreach (NetworkFirmRequest networkFirmRequest in networkFirmRequests)
                    {
                        NetworkFirmRequestBaseDto networkFirmRequestBaseDto = new NetworkFirmRequestBaseDto();
                        networkFirmRequestBaseDto.networkFirmRequestApprovalDto = new List<NetworkFirmRequestApprovalDto>();
                        networkFirmRequestBaseDto.networkFirmRequestDto = AutoMapping.Mapper.Map<NetworkFirmRequestDto>(networkFirmRequest);
                        foreach (NetworkFirmApproval networkFirmRequestApproval in networkFirmRequestApprovals)
                        {
                            if (networkFirmRequest.Id == networkFirmRequestApproval.NetworkFirmRequestId)
                            {
                                networkFirmRequestBaseDto.networkFirmRequestApprovalDto.Add(AutoMapping.Mapper.Map<NetworkFirmRequestApprovalDto>(networkFirmRequestApproval));
                            }
                            networkFirmRequestBaseDtos.Add(networkFirmRequestBaseDto);
                        }
                    }
                }

                return networkFirmRequestBaseDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<NetworkFirmRequestBaseDto> GetNetworkFirmRequestByUrlId(string urlId)
        {
            var response = new APIResponseDTO<NetworkFirmRequestBaseDto>();
            try
            {
                NetworkFirmRequestBaseDto networkFirmRequestBaseDtos = new();

                var networkFirmRequests = _adatDBContext.NetworkFirmRequests.Where(p => p.AfurlId.ToString() == urlId).FirstOrDefault();
                if (networkFirmRequests != null)
                {
                    NetworkFirmRequestBaseDto networkFirmRequestBaseDto = new NetworkFirmRequestBaseDto();
                    networkFirmRequestBaseDto.networkFirmRequestApprovalDto = new List<NetworkFirmRequestApprovalDto>();
                    networkFirmRequestBaseDto.MemberAuditFirmDetailDtos = new List<MemberAuditFirmDetailDto>();
                    networkFirmRequestBaseDto.firmUserRequestDtos = new List<FirmUserRequestDto>();

                    networkFirmRequestBaseDto.networkFirmRequestDto = AutoMapping.Mapper.Map<NetworkFirmRequestDto>(networkFirmRequests);

                    var networkFirmRequestApprovals = _adatDBContext.NetworkFirmApprovals.Where(p => p.NetworkFirmRequestId == networkFirmRequests.Id).ToList();
                    if (networkFirmRequestApprovals != null & networkFirmRequestApprovals.Count > 0)
                        networkFirmRequestBaseDto.networkFirmRequestApprovalDto.AddRange(AutoMapping.Mapper.Map<List<NetworkFirmRequestApprovalDto>>(networkFirmRequestApprovals));

                    var memberAuditFirmDetails = _adatDBContext.MemberAuditFirmDetails.Where(p => p.NetworkFirmRegistrationNumber == networkFirmRequests.NetworkFirmRegistrationNumber).ToList();
                    if (memberAuditFirmDetails != null && memberAuditFirmDetails.Count > 0)
                        networkFirmRequestBaseDto.MemberAuditFirmDetailDtos.AddRange(AutoMapping.Mapper.Map<List<MemberAuditFirmDetailDto>>(memberAuditFirmDetails));

                    //To check how to find the userDEtail to be mapped
                    var userDetails = _adatDBContext.FirmUserRequests.Where(p => p.RequestId == networkFirmRequests.Id).ToList();
                    if (userDetails != null && userDetails.Count > 0)
                        networkFirmRequestBaseDto.firmUserRequestDtos.AddRange(AutoMapping.Mapper.Map<List<FirmUserRequestDto>>(userDetails));

                    networkFirmRequestBaseDtos = networkFirmRequestBaseDto;
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = networkFirmRequestBaseDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }



        public NetworkFirmRequestBaseTempDto GetNetworkFirmRequestDtosByUrlId1(string urlId)
        {
            try
            {
                NetworkFirmRequestBaseTempDto networkFirmRequestBaseDtos = new();

                var networkFirmRequests = _adatDBContext.NetworkFirmRequests.Where(p => p.AfurlId.ToString() == urlId).FirstOrDefault();
                if (networkFirmRequests != null)
                {
                    NetworkFirmRequestBaseTempDto networkFirmRequestBaseDto = new NetworkFirmRequestBaseTempDto();
                    networkFirmRequestBaseDto.networkFirmRequestApprovalDto = new List<NetworkFirmRequestApprovalDto>();
                    networkFirmRequestBaseDto.networkFirmRequestDtos.Add(AutoMapping.Mapper.Map<NetworkFirmRequestDto>(networkFirmRequests));
                    var networkFirmRequestApprovals = _adatDBContext.NetworkFirmApprovals.Where(p => p.NetworkFirmRequestId == networkFirmRequests.Id).ToList();
                    foreach (NetworkFirmApproval networkFirmRequestApproval in networkFirmRequestApprovals)
                    {
                        networkFirmRequestBaseDto.networkFirmRequestApprovalDto.Add(AutoMapping.Mapper.Map<NetworkFirmRequestApprovalDto>(networkFirmRequestApproval));
                    }
                    var memberAuditFirmDetails = _adatDBContext.MemberAuditFirmDetails.Where(p => p.NetworkFirmRegistrationNumber == networkFirmRequests.NetworkFirmRegistrationNumber).ToList();
                    foreach (MemberAuditFirmDetail memberAuditFirm in memberAuditFirmDetails)
                    {
                        // networkFirmRequestBaseDto.MemberAuditFirmDetailDtos.Add(AutoMapping.Mapper.Map<MemberAuditFirmDetailDto>(memberAuditFirm));
                    }
                    networkFirmRequestBaseDtos = networkFirmRequestBaseDto;
                }

                return networkFirmRequestBaseDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        //public NetworkFirmRequestWithOtherDetails GetNetworkFirmApprovalByNetworkFirmRegistrationNumber(string networkFirmRegistrationNumber)
        //{
        //    try
        //    {
        //        _adatDBContext.NetworkFirmApprovals.ToList().Where(p=>p.)
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
        public List<NetworkFirmRequestApprovalDto> GetNetworkFirmApprovalByNetworkId(int NetworkFirmRequestId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<NetworkFirmRequestApprovalDto>>(_adatDBContext.NetworkFirmApprovals.ToList().Where(p => p.NetworkFirmRequestId == NetworkFirmRequestId).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<NetworkFirmRequestWithOtherDetails?>? GetNetworkFirmRequestByNetworkFirmRegistrationNumber(string networkFirmRegistrationNumber)
        {
            var response = new APIResponseDTO<NetworkFirmRequestWithOtherDetails?>();
            try
            {
                NetworkFirmRequestWithOtherDetails networkFirmRequestWithOtherDetails = new NetworkFirmRequestWithOtherDetails();

                //NetworkFirmRequestWithOtherDetails networkFirmRequestBaseDto = new NetworkFirmRequestWithOtherDetails();

                //if (networkFirmRegistrationNumber != null)
                //{
                //    networkFirmRequestBaseDto.networkFirmRequestDtos = new List<NetworkFirmRequestDto>();
                //    networkFirmRequestBaseDto.userDetailDto = new List<UserDetailDto>();
                //    networkFirmRequestBaseDto.memberAuditFirmDetailDtos = new List<MemberAuditFirmDetailDto>();
                //    networkFirmRequestBaseDto.networkFirmRequestDtos.AddRange(AutoMapping.Mapper.Map<List<NetworkFirmRequestDto>>(_adatDBContext.NetworkFirmRequests.ToList().Where(p => p.NetworkFirmRegistrationNumber == networkFirmRegistrationNumber).ToList()));
                //    networkFirmRequestBaseDto.userDetailDto.AddRange(AutoMapping.Mapper.Map<List<UserDetailDto>>(_adatDBContext.UserDetails.ToList().Where(p => p.IsNetworkFirmRegNumber != null && p.IsNetworkFirmRegNumber.ToLower() == "yes" && p.FirmRegistrationNumber != null && p.FirmRegistrationNumber.ToLower() == networkFirmRegistrationNumber.ToLower()).ToList()));
                //    networkFirmRequestBaseDto.memberAuditFirmDetailDtos.AddRange(AutoMapping.Mapper.Map<List<MemberAuditFirmDetailDto>>(_adatDBContext.MemberAuditFirmDetails.ToList().Where(p => p.NetworkFirmRegistrationNumber == networkFirmRegistrationNumber).ToList()));
                //}
                if (networkFirmRegistrationNumber != null)
                {
                    networkFirmRequestWithOtherDetails = GetOtherDetailsByNetworkFirm(AutoMapping.Mapper.Map<List<NetworkFirmRequestDto>>(_adatDBContext.NetworkFirmRequests.ToList().Where(p => p.NetworkFirmRegistrationNumber != null && p.NetworkFirmRegistrationNumber.ToLower() == networkFirmRegistrationNumber.ToLower()).ToList()));
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = networkFirmRequestWithOtherDetails;


                // return networkFirmRequestBaseDto;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<NetworkFirmRequestWithOtherDetails> GetNetworkFirmRequestById(int id)
        {
            var response = new APIResponseDTO<NetworkFirmRequestWithOtherDetails>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = GetOtherDetailsByNetworkFirm(AutoMapping.Mapper.Map<List<NetworkFirmRequestDto>>(_adatDBContext.NetworkFirmRequests.ToList().Where(p => p.Id == id).ToList()));
                //  return GetOtherDetailsByNetworkFirm(AutoMapping.Mapper.Map<List<NetworkFirmRequestDto>>(_adatDBContext.NetworkFirmRequests.ToList().Where(p => p.Id == id).ToList()));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
            }
            return response;
        }
        public APIResponseDTO<NetworkFirmRequestWithOtherDetails> GetNetworkFirmRequestByStatusId(int statusId)
        {
            var response = new APIResponseDTO<NetworkFirmRequestWithOtherDetails>();
            try
            {

                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = GetOtherDetailsByNetworkFirm(AutoMapping.Mapper.Map<List<NetworkFirmRequestDto>>(_adatDBContext.NetworkFirmRequests.ToList().Where(p => p.StatusId == statusId).ToList()));
                // return GetOtherDetailsByNetworkFirm(AutoMapping.Mapper.Map<List<NetworkFirmRequestDto>>(_adatDBContext.NetworkFirmRequests.ToList().Where(p => p.StatusId == statusId).ToList()));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
            }
            return response;
        }
        public NetworkFirmRequestWithOtherDetails GetNetworkFirmRequestByCreatedUserId(string createdUserId)
        {
            try
            {
                return GetOtherDetailsByNetworkFirm(AutoMapping.Mapper.Map<List<NetworkFirmRequestDto>>(_adatDBContext.NetworkFirmRequests.ToList().Where(p => p.CreatedUserId == createdUserId).ToList()));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public NetworkFirmRequestWithOtherDetails GetNetworkFirmRequestByCreatedUserIdAndStatusId(string createdUserId, int statusId)
        {
            try
            {
                return GetOtherDetailsByNetworkFirm(AutoMapping.Mapper.Map<List<NetworkFirmRequestDto>>(_adatDBContext.NetworkFirmRequests.ToList().Where(p => p.CreatedUserId == createdUserId && p.StatusId == statusId).ToList()));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        private NetworkFirmRequestWithOtherDetails GetOtherDetailsByNetworkFirm(List<NetworkFirmRequestDto> networkFirmRequestDtos)
        {
            try
            {
                NetworkFirmRequestWithOtherDetails networkFirmRequestWithOtherDetails = new NetworkFirmRequestWithOtherDetails();
                int index = 0;
                if (networkFirmRequestDtos != null)
                {
                    networkFirmRequestWithOtherDetails.networkFirmRequestDtos = networkFirmRequestDtos;
                    networkFirmRequestWithOtherDetails.memberAuditFirmDetailDtos = new List<MemberAuditFirmDetailDto>();
                    networkFirmRequestWithOtherDetails.firmUserRequestDtos = new List<FirmUserRequestDto>();
                    //  networkFirmRequestWithOtherDetails.userDetailDto = new List<UserDetailDto>();
                    networkFirmRequestWithOtherDetails.networkFirmRequestApprovalDtos = new List<NetworkFirmRequestApprovalDto>();

                    foreach (NetworkFirmRequestDto networkFirmRequestDto in networkFirmRequestDtos)
                    {
                        networkFirmRequestWithOtherDetails.memberAuditFirmDetailDtos.AddRange(AutoMapping.Mapper.Map<List<MemberAuditFirmDetailDto>>(_adatDBContext.MemberAuditFirmDetails.ToList().Where(p => p.NetworkFirmRegistrationNumber != null && p.NetworkFirmRegistrationNumber == networkFirmRequestDto.NetworkFirmRegistrationNumber).ToList()));
                        networkFirmRequestWithOtherDetails.firmUserRequestDtos.AddRange(AutoMapping.Mapper.Map<List<FirmUserRequestDto>>(_adatDBContext.FirmUserRequests.Where(p => p.RequestId == networkFirmRequestDto.Id).ToList()));
                        //networkFirmRequestWithOtherDetails.userDetailDto.AddRange(AutoMapping.Mapper.Map<List<UserDetailDto>>(_adatDBContext.UserDetails.ToList().Where(p => p.NetworkFirmRegistrationNumber != null && p.NetworkFirmRegistrationNumber == networkFirmRequestDto.NetworkFirmRegistrationNumber).ToList()));
                        networkFirmRequestWithOtherDetails.networkFirmRequestApprovalDtos.AddRange(AutoMapping.Mapper.Map<List<NetworkFirmRequestApprovalDto>>(_adatDBContext.NetworkFirmApprovals.ToList().Where(p => p.NetworkFirmRequestId != null && p.NetworkFirmRequestId == networkFirmRequestDto.Id).ToList()));
                        //foreach (UserDetailDto userDetailDto in networkFirmRequestWithOtherDetails.userDetailDto)
                        //{
                        //    var userPrivileges = _adatDBContext.UserPrivileges.ToList().Where(p => p.UserId != null && p.UserId.ToLower() == userDetailDto.UserMailId.ToLower() && p.PrivilegeId == Constants.NetworkPrivilegeId).ToList();

                        //    if(userPrivileges!=null && userPrivileges.Count >0)
                        //        networkFirmRequestWithOtherDetails.userDetailDto[index].UserPrivileges.AddRange(AutoMapping.Mapper.Map<List<UserPrivilegesDto>>(userPrivileges));

                        //}
                    }
                }
                return networkFirmRequestWithOtherDetails;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public List<MemberAuditFirmDetailDto> GetMemberAuditFirmDetailsByNetworkRegisterNo(string networkFirmRegistrationNumber)
        {
            try
            {
                List<MemberAuditFirmDetailDto> memberAuditFirmDetailDtos = new List<MemberAuditFirmDetailDto>();
                if (!string.IsNullOrEmpty(networkFirmRegistrationNumber))
                {
                    memberAuditFirmDetailDtos = AutoMapping.Mapper.Map<List<MemberAuditFirmDetailDto>>(_adatDBContext.MemberAuditFirmDetails.ToList().Where(p => p.NetworkFirmRegistrationNumber != null && p.NetworkFirmRegistrationNumber.ToLower() == networkFirmRegistrationNumber.ToLower()));

                }
                return memberAuditFirmDetailDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        #endregion

        #region Network - Create
        public APIResponseDTO<FirmResponse> CreateNetworkFirmRequest(NetworkFirmRequestBaseDto networkFirmRequestBaseDto)
        {
            var responses = new APIResponseDTO<FirmResponse>();
            FirmResponse resp = new FirmResponse();
            try
            {
                string response = string.Empty;
                string base64 = string.Empty;
                NetworkFirmRequest NetworkFirmRequestsLocal = null;

                if (networkFirmRequestBaseDto != null && networkFirmRequestBaseDto.networkFirmRequestDto != null)
                {
                    //foreach (MemberAuditFirmDetailDto memberAuditFirmDetailDto in networkFirmRequestBaseDto.MemberAuditFirmDetailDtos)
                    //{
                    //    if (string.IsNullOrEmpty(memberAuditFirmDetailDto.MemberFirmRegistrationNumber))
                    //        return MessageConstant.CreateNetworkFirmRequestMissingValue;
                    //}

                    //foreach (UserDetailDto userDetailDto in networkFirmRequestBaseDto.userDetailDto)
                    //{
                    //    if (string.IsNullOrEmpty(userDetailDto.UserMailId))
                    //        return userDetailDto.UserName + "User mail id is missing.";
                    //    else
                    //    {
                    //        if (userDetailDto.UserPrivileges.ToList().Count() == 0)
                    //        {
                    //            return userDetailDto.UserName + "has no privilege data.";
                    //        }

                    //    }
                    //}

                    NetworkFirmRequest networkFirmRequest = null;
                    NetworkFirmApproval networkFirmRequestApprovals = null;
                    if (networkFirmRequestBaseDto.networkFirmRequestDto.StatusId != Constants.Initiated)
                    {
                        networkFirmRequest = _adatDBContext.NetworkFirmRequests.ToList().Where(p => !string.IsNullOrEmpty(p.NetworkFirmRegistrationNumber) && p.NetworkFirmRegistrationNumber.ToLower() == networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRegistrationNumber.ToLower()).ToList().LastOrDefault();
                        networkFirmRequestApprovals = _adatDBContext.NetworkFirmApprovals.ToList().Where(p => p.NetworkFirmRequestId == networkFirmRequestBaseDto.networkFirmRequestDto.Id).ToList().OrderBy(p => p.Versions).LastOrDefault();
                    }

                    if (networkFirmRequest == null)
                    {
                        var networkFirmRequestId = _adatDBContext.NetworkFirmRequests.ToList().OrderBy(p => p.NetworkFirmRequestId).ToList().LastOrDefault();
                        //This should be mapped from input itslef.UI will send the corresponding ID.
                        if (networkFirmRequestId == null)
                            networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRequestId = NetworkConstant.NetworkFirmRequestId;
                        else
                        {
                            string networkFirmRequestUniqueId = Convert.ToString(Convert.ToInt32(networkFirmRequestId.NetworkFirmRequestId.Substring(2)) + 1);
                            networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRequestId = networkFirmRequestId.NetworkFirmRequestId.Substring(0, 2) + networkFirmRequestUniqueId;
                        }
                        networkFirmRequestBaseDto.networkFirmRequestDto.CreatedTimeStamp = DateTime.UtcNow;
                        NetworkFirmRequestsLocal = AutoMapping.Mapper.Map<NetworkFirmRequest>(networkFirmRequestBaseDto.networkFirmRequestDto);

                        base64 = networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRegistrationCertificate;
                        NetworkFirmRequestsLocal.NetworkFirmRegistrationCertificate = string.Empty;

                        if (!string.IsNullOrEmpty(base64))
                        {
                            string fileName = networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmName + "_" + networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRequestId;
                            NetworkFirmRequestsLocal.Pdfurl = sharePointHelper.UploadFileInSharePointSite(base64, fileName, false);
                            //var networkFirmRequestLocal = _adatDBContext.NetworkFirmRequests.ToList().Where(p => !string.IsNullOrEmpty(p.NetworkFirmRegistrationNumber) && p.NetworkFirmRegistrationNumber.ToLower() == networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRegistrationNumber.ToLower()).ToList().FirstOrDefault();

                            //if (networkFirmRequestLocal != null)
                            //{
                            //    networkFirmRequestLocal.Pdfurl = pdfUrl;
                            //    _adatDBContext.NetworkFirmRequests.Update(networkFirmRequestLocal).Property(p => p.Id).IsModified = false;
                            //    _adatDBContext.SaveChanges(true);
                            //}
                        }
                        NetworkFirmRequestsLocal.IsTermsAndConditionAccepted = networkFirmRequestBaseDto.networkFirmRequestDto.IsTermsAndConditionAccepted;
                        NetworkFirmRequestsLocal.AfurlId = Guid.NewGuid();
                        _adatDBContext.NetworkFirmRequests.Add(NetworkFirmRequestsLocal);
                        _adatDBContext.SaveChanges();
                        resp.Result = NetworkFirmRequestsLocal.Id.ToString();
                        resp.AFUrlId = NetworkFirmRequestsLocal.AfurlId.ToString();
                        resp.networkFirm = NetworkFirmRequestsLocal;
                        //  resp.Result = "Network Firm Onboarding Request <<span class=\"request_id\">" + NetworkFirmRequestsLocal.NetworkFirmRequestId + "</span>> submitted.";

                        if (networkFirmRequestBaseDto.MemberAuditFirmDetailDtos != null && networkFirmRequestBaseDto.MemberAuditFirmDetailDtos.Count > 0)
                        {
                            foreach (MemberAuditFirmDetailDto memberAuditFirmDetailDto in networkFirmRequestBaseDto.MemberAuditFirmDetailDtos)
                            {
                                var memberAuditFirmDetailsLocal = _adatDBContext.MemberAuditFirmDetails.ToList().Where(p => !string.IsNullOrEmpty(p.MemberFirmRegistrationNumber) && p.MemberFirmRegistrationNumber == memberAuditFirmDetailDto.MemberFirmRegistrationNumber).ToList().FirstOrDefault();

                                if (memberAuditFirmDetailsLocal != null)
                                {
                                    memberAuditFirmDetailDto.Id = memberAuditFirmDetailsLocal.Id;
                                    response = response + "\n" + memberAuditFirmDetailDto.MemberFirmRegistrationNumber + " is already exist";//need to check
                                }
                                else
                                {
                                    _adatDBContext.MemberAuditFirmDetails.Add(AutoMapping.Mapper.Map<MemberAuditFirmDetail>(memberAuditFirmDetailDto));
                                    _adatDBContext.SaveChanges();
                                }
                            }
                        }

                        if (networkFirmRequestBaseDto.firmUserRequestDtos != null && networkFirmRequestBaseDto.firmUserRequestDtos.Count > 0)
                        {
                            foreach (FirmUserRequestDto userDetailDto in networkFirmRequestBaseDto.firmUserRequestDtos)
                            {
                                if (userDetailDto.UserMailId != null && userDetailDto.DesignationId != null)
                                {
                                    userDetailDto.RequestId = NetworkFirmRequestsLocal.Id;
                                    userDetailDto.CreatedTimeStamp = DateTime.Now;
                                    userDetailDto.LastModifiedTimeStamp = DateTime.Now;
                                    _adatDBContext.FirmUserRequests.Add(AutoMapping.Mapper.Map<FirmUserRequest>(userDetailDto));
                                    _adatDBContext.SaveChanges();
                                }
                            }
                        }
                        if (networkFirmRequestBaseDto.networkFirmRequestApprovalDto != null && networkFirmRequestBaseDto.networkFirmRequestApprovalDto.Count > 0 && networkFirmRequestBaseDto.networkFirmRequestDto.StatusId != Constants.Draft)
                        {
                            foreach (NetworkFirmRequestApprovalDto networkFirmRequestApprovalDto in networkFirmRequestBaseDto.networkFirmRequestApprovalDto)
                            {
                                if (NetworkFirmRequestsLocal != null)
                                    networkFirmRequestApprovalDto.NetworkFirmRequestId = NetworkFirmRequestsLocal.Id;

                                if (networkFirmRequestApprovals == null)
                                {
                                    networkFirmRequestApprovalDto.Versions = 1;
                                }
                                else
                                {
                                    networkFirmRequestApprovalDto.Versions = networkFirmRequestApprovals.Versions + 1;
                                }
                                networkFirmRequestApprovalDto.ApprovalTimeStamp = DateTime.UtcNow;
                                _adatDBContext.NetworkFirmApprovals.Add(AutoMapping.Mapper.Map<NetworkFirmApproval>(networkFirmRequestApprovalDto));
                                _adatDBContext.SaveChanges();
                            }
                        }


                        ExternalUserAzureAdcreation externalUserAzureAdcreation = new ExternalUserAzureAdcreation();
                        externalUserAzureAdcreation.RequestType = "NF";
                        externalUserAzureAdcreation.RequestId = NetworkFirmRequestsLocal.Id.ToString();
                        externalUserAzureAdcreation.UserName = NetworkFirmRequestsLocal.CreatedUserName;
                        externalUserAzureAdcreation.UserMailId = NetworkFirmRequestsLocal.CreatedUserId;
                        _adatDBContext.ExternalUserAzureAdcreations.Add(externalUserAzureAdcreation);
                        _adatDBContext.SaveChanges();

                        if (networkFirmRequestBaseDto.networkFirmRequestDto.StatusId != Constants.Initiated && networkFirmRequestBaseDto.networkFirmRequestDto.StatusId != Constants.Draft)
                        {
                            if (!string.IsNullOrEmpty(networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRequestId))
                                networkFirmRequestBaseDto.emailNotificationDtos.MailBody = networkFirmRequestBaseDto.emailNotificationDtos.MailBody.Replace("*RequestID*", networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRequestId);
                            else
                                networkFirmRequestBaseDto.emailNotificationDtos.MailBody = networkFirmRequestBaseDto.emailNotificationDtos.MailBody.Replace("*RequestID*", "");

                            networkFirmRequestBaseDto.emailNotificationDtos.CreatedTimeStamp = DateTime.UtcNow;
                            _adatDBContext.EmailNotifications.AddRange(AutoMapping.Mapper.Map<List<EmailNotification>>(networkFirmRequestBaseDto.emailNotificationDtos));
                            _adatDBContext.SaveChanges();
                        }
                        resp.Result = NetworkFirmRequestsLocal.Id.ToString();
                        responses = _commonService.FrameSuccessOrBadRequestAPIResponse(responses, Constants.SuccessCode, Constants.NFR_Update_Suc, null);
                        responses.ResponseMessage = responses.ResponseMessage.ToString().Replace("{requestid}", resp.Result);
                        responses.Result = resp;
                    }
                    else
                    {
                        // resp.errorResponse = MessageConstant.CreateNetworkFirmRequestExist;
                        responses = _commonService.FrameSuccessOrBadRequestAPIResponse(responses, Constants.BadRequestCode, Constants.NF_Create_Exist_Fail, null);

                    }
                }
                else
                {
                    // resp.errorResponse = MessageConstant.CreateNetworkFirmRequestInfoMissing;
                    responses = _commonService.FrameSuccessOrBadRequestAPIResponse(responses, Constants.BadRequestCode, ToastMessagesConstants.CreateFirmRequestApprovalBulk.NFR_Create_Info_Fail, null);

                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                responses = _commonService.FrameSuccessOrBadRequestAPIResponse(responses, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return responses;
        }
        public APIResponseDTO<string> CreateNetworkFirmRequestApproval(NetworkFirmRequestApprovalDtoWithEmailNotificationDto networkFirmRequestApprovalDtoWithEmailNotificationDto)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                if (networkFirmRequestApprovalDtoWithEmailNotificationDto != null && networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto != null && networkFirmRequestApprovalDtoWithEmailNotificationDto.emailNotificationDtos != null)
                {

                    networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.ApprovalTimeStamp = DateTime.UtcNow;
                    var networkFirmRequestApprovalLocal = AutoMapping.Mapper.Map<NetworkFirmApproval>(networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto);
                    NetworkFirmRequest networkFirmRequest = _adatDBContext.NetworkFirmRequests.ToList().Where(p => p.Id == networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.NetworkFirmRequestId).ToList().FirstOrDefault();
                    if (networkFirmRequest != null)
                    {
                        networkFirmRequest.LastModifiedUserId = networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.ApprovalUserId;
                        networkFirmRequest.LastModifiedTimeStamp = DateTime.UtcNow;
                        networkFirmRequest.StatusId = networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.StatusId;
                        networkFirmRequest.LastApprovalTimeStamp = DateTime.UtcNow;
                        networkFirmRequest.LastApprovalUserId = networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.ApprovalUserId;
                        _adatDBContext.NetworkFirmRequests.Update(networkFirmRequest).Property(p => p.Id).IsModified = false; ;

                        _adatDBContext.NetworkFirmApprovals.Add(networkFirmRequestApprovalLocal);


                        if (networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.StatusId == Constants.Approved)
                        {
                            var firmUserReq = _adatDBContext.FirmUserRequests.Where(p => p.RequestId == networkFirmRequest.Id).FirstOrDefault();
                            if (firmUserReq != null)
                            {
                                firmUserReq.LastModifiedUserId = networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.ApprovalUserId;
                                firmUserReq.LastModifiedTimeStamp = DateTime.UtcNow;
                                firmUserReq.LastApprovalUserId = networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.ApprovalUserId;
                                firmUserReq.LastApprovalTimeStamp = DateTime.UtcNow;
                                _adatDBContext.FirmUserRequests.Update(firmUserReq).Property(p => p.Id).IsModified = false; ;
                            }
                            else
                            {
                                firmUserReq = new FirmUserRequest();
                                firmUserReq.RequestType = "NF";
                                firmUserReq.RequestId = networkFirmRequest.Id;
                                _adatDBContext.FirmUserRequests.Add(firmUserReq);
                            }

                            _adatDBContext.SaveChanges();
                            var networkUser = _adatDBContext.UserDetails.Where(p => p.UserMailId == firmUserReq.UserMailId).FirstOrDefault();
                            if (networkUser == null)
                            {
                                networkUser = AutoMapping.Mapper.Map<UserDetail>(firmUserReq);
                                networkUser.Id = 0;
                                _adatDBContext.UserDetails.Add(networkUser);
                                _adatDBContext.SaveChanges();
                            }
                            var UserPrivilegeDetail = _adatDBContext.UserPrivileges.Where(p => p.UserId == networkUser.UserMailId && p.PrivilegeId == Constants.NetworkPrivilegeId).FirstOrDefault();
                            if (UserPrivilegeDetail == null)
                            {
                                UserPrivilege newUserPrivilege = new UserPrivilege();
                                newUserPrivilege.UserId = networkUser.UserMailId;
                                newUserPrivilege.PrivilegeId = Constants.NetworkPrivilegeId;
                                newUserPrivilege.RequestType = "NF";
                                newUserPrivilege.RequestId = networkFirmRequest.Id;
                                newUserPrivilege.UserTypeId = 1;
                                newUserPrivilege.CreatedUserId = firmUserReq.CreatedUserId;
                                newUserPrivilege.CreatedTimeStamp = DateTime.UtcNow;
                                newUserPrivilege.LastModifiedUserId = networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.ApprovalUserId;
                                newUserPrivilege.LastModifiedTimeStamp = DateTime.UtcNow;
                                newUserPrivilege.LastApprovalUserId = networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.ApprovalUserId;
                                newUserPrivilege.LastApprovalTimeStamp = DateTime.UtcNow;
                                newUserPrivilege.ApproverId = networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.ApprovalUserId;
                                newUserPrivilege.ApproverStatusId = Constants.Approved;

                            }
                        }

                        var firmUserReqDetail = _adatDBContext.FirmUserRequests.Where(p => p.RequestId == networkFirmRequest.Id).FirstOrDefault();


                        ExternalUserAzureAdcreation externalUserAzureAdcreation = new ExternalUserAzureAdcreation();
                        externalUserAzureAdcreation.RequestType = "NF";
                        externalUserAzureAdcreation.RequestId = networkFirmRequest.Id.ToString();
                        externalUserAzureAdcreation.UserName = firmUserReqDetail.UserName;
                        externalUserAzureAdcreation.UserMailId = firmUserReqDetail.UserMailId;
                        _adatDBContext.ExternalUserAzureAdcreations.Add(externalUserAzureAdcreation);
                        _adatDBContext.SaveChanges();

                        if (!string.IsNullOrEmpty(networkFirmRequest.NetworkFirmRequestId))
                            networkFirmRequestApprovalDtoWithEmailNotificationDto.emailNotificationDtos.MailBody = networkFirmRequestApprovalDtoWithEmailNotificationDto.emailNotificationDtos.MailBody.Replace("*RequestID*", networkFirmRequest.NetworkFirmRequestId);
                        else
                            networkFirmRequestApprovalDtoWithEmailNotificationDto.emailNotificationDtos.MailBody = networkFirmRequestApprovalDtoWithEmailNotificationDto.emailNotificationDtos.MailBody.Replace("*RequestID*", "");


                        networkFirmRequestApprovalDtoWithEmailNotificationDto.emailNotificationDtos.CreatedTimeStamp = DateTime.UtcNow;
                        _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(networkFirmRequestApprovalDtoWithEmailNotificationDto.emailNotificationDtos));

                        _adatDBContext.SaveChanges();

                        string status = _adatDBContext.MasterApprovalStatuses.ToList().Where(p => p.Id == networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto.StatusId).ToList().FirstOrDefault().StatusName;
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.NFA_Create_Suc, null);
                        response.ResponseMessage = response.ResponseMessage.Replace("{requestid}", networkFirmRequest.NetworkFirmRequestId.ToString()).Replace("{status}", status);
                        //return "Network Firm Onboarding Request <<span class=\"request_id\">" + networkFirmRequest.NetworkFirmRequestId + "</span>> " + status;
                    }
                    else
                    {
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.NFA_Create_Notfound_Fail, null);
                        //return MessageConstant.CreateNetworkFirmApprovalNoData;
                    }
                }
                else
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.NFA_Create_Info_Fail, null);
                    //   return MessageConstant.CreateNetworkFirmApprovalInfoMissing;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public string CreateMemberAuditFirmDetails(MemberAuditFirmDetailDto memberAuditFirmDetailDto)
        {
            try
            {
                if (memberAuditFirmDetailDto != null)
                {
                    _adatDBContext.MemberAuditFirmDetails.Add(AutoMapping.Mapper.Map<MemberAuditFirmDetail>(memberAuditFirmDetailDto));
                    _adatDBContext.SaveChanges();
                    return MessageConstant.CreateMemberAuditFirmDetailsSuccess;
                }
                else
                    return MessageConstant.CreateMemberAuditFirmDetailsInfoMissing;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        #endregion

        #region Network - Update
        public string UpdateMemberAuditFirmDetails(MemberAuditFirmDetailDto memberAuditFirmDetailDto)
        {
            try
            {
                if (memberAuditFirmDetailDto != null)
                {
                    _adatDBContext.MemberAuditFirmDetails.Update(AutoMapping.Mapper.Map<MemberAuditFirmDetail>(memberAuditFirmDetailDto)).Property(p => p.Id).IsModified = false; ;
                    _adatDBContext.SaveChanges();
                    return MessageConstant.UpdateAuditFirmClientDetailsSuccess;
                }
                else
                    return MessageConstant.UpdateMemberAuditFirmDetailsInfoMissing;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateNetworkFirmRequestApproval(NetworkFirmRequestApprovalDtoWithEmailNotificationDto networkFirmRequestApprovalDtoWithEmailNotificationDto)
        {
            try
            {
                if (networkFirmRequestApprovalDtoWithEmailNotificationDto != null && networkFirmRequestApprovalDtoWithEmailNotificationDto.emailNotificationDtos != null && networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto != null)
                {
                    var networkFirmRequestApprovalLocal = AutoMapping.Mapper.Map<NetworkFirmApproval>(networkFirmRequestApprovalDtoWithEmailNotificationDto.networkFirmRequestApprovalDto);
                    _adatDBContext.NetworkFirmApprovals.Update(networkFirmRequestApprovalLocal).Property(p => p.Id).IsModified = false;

                    networkFirmRequestApprovalDtoWithEmailNotificationDto.emailNotificationDtos.CreatedTimeStamp = DateTime.UtcNow;
                    _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(networkFirmRequestApprovalDtoWithEmailNotificationDto.emailNotificationDtos));


                    _adatDBContext.SaveChanges();
                    return MessageConstant.UpdateNetworkFirmRequestApprovalSuccess;
                }
                else
                    return MessageConstant.UpdateNetworkFirmRequestApprovalInfoMissing;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<FirmResponse> UpdateNetworkFirmRequest(NetworkFirmRequestBaseDto networkFirmRequestBaseDto)
        {
            var response = new APIResponseDTO<FirmResponse>();
            FirmResponse resp = new FirmResponse();
            string base64 = string.Empty;
            bool IsExistingApprovedNetwork = false;
            try
            {
                if (networkFirmRequestBaseDto != null && networkFirmRequestBaseDto.networkFirmRequestDto != null)// && networkFirmRequestBaseDto.networkFirmRequestApprovalDto != null)
                {
                    var networkFirmRequest = _adatDBContext.NetworkFirmRequests.ToList().Where(p => p.Id == networkFirmRequestBaseDto.networkFirmRequestDto.Id && p.AfurlId == networkFirmRequestBaseDto.networkFirmRequestDto.AfurlId).LastOrDefault();


                    var networkFirmRequestApprovals = _adatDBContext.NetworkFirmApprovals.ToList().Where(p => p.NetworkFirmRequestId == networkFirmRequestBaseDto.networkFirmRequestDto.Id).ToList().LastOrDefault();

                    if (networkFirmRequest != null)
                    {
                        if (networkFirmRequest.StatusId == Constants.Approved)
                            IsExistingApprovedNetwork = true;
                        NetworkFirmRequestBaseDto networkFirmRequestBaseDtoBeforeUpdate = new NetworkFirmRequestBaseDto();
                        networkFirmRequestBaseDtoBeforeUpdate.networkFirmRequestDto = AutoMapping.Mapper.Map<NetworkFirmRequestDto>(networkFirmRequest);
                        networkFirmRequestBaseDtoBeforeUpdate.networkFirmRequestApprovalDto = AutoMapping.Mapper.Map<List<NetworkFirmRequestApprovalDto>>(_adatDBContext.NetworkFirmApprovals.Where(p => p.NetworkFirmRequestId == networkFirmRequestBaseDto.networkFirmRequestDto.Id).ToList());

                        if (networkFirmRequestBaseDto.MemberAuditFirmDetailDtos != null && networkFirmRequestBaseDto.MemberAuditFirmDetailDtos.Count() > 0)
                            networkFirmRequestBaseDtoBeforeUpdate.MemberAuditFirmDetailDtos = AutoMapping.Mapper.Map<List<MemberAuditFirmDetailDto>>(_adatDBContext.MemberAuditFirmDetails.ToList().Where(p => !string.IsNullOrEmpty(p.NetworkFirmRegistrationNumber) && p.NetworkFirmRegistrationNumber.ToLower() == networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRegistrationNumber.ToLower()).ToList());


                        NetworkFirmTrialInfo networkFirmTrialInfo = new NetworkFirmTrialInfo();
                        networkFirmTrialInfo.NetworkFirmOnboardingId = networkFirmRequestBaseDto.networkFirmRequestDto.Id;
                        networkFirmTrialInfo.UserId = networkFirmRequestBaseDto.networkFirmRequestDto.CreatedUserId;
                        networkFirmTrialInfo.AfterSnapshot = JsonConvert.SerializeObject(networkFirmRequestBaseDto);
                        networkFirmTrialInfo.BeforeSnapshot = JsonConvert.SerializeObject(networkFirmRequestBaseDtoBeforeUpdate);
                        _adatDBContext.NetworkFirmTrialInfos.Add(networkFirmTrialInfo);
                        _adatDBContext.SaveChanges();

                        if (networkFirmRequestBaseDto.MemberAuditFirmDetailDtos != null && networkFirmRequestBaseDto.MemberAuditFirmDetailDtos.Count > 0)
                        {
                            foreach (MemberAuditFirmDetailDto memberAuditFirmDetailDto in networkFirmRequestBaseDto.MemberAuditFirmDetailDtos)
                            {
                                var isMemberAuditExist = _adatDBContext.MemberAuditFirmDetails.ToList().Where(p => !string.IsNullOrEmpty(p.MemberFirmRegistrationNumber) && p.MemberFirmRegistrationNumber.ToLower() == memberAuditFirmDetailDto.MemberFirmRegistrationNumber.ToLower()).ToList().FirstOrDefault();
                                if (isMemberAuditExist != null)
                                {
                                    _adatDBContext.MemberAuditFirmDetails.Update(AutoMapping.Mapper.Map<MemberAuditFirmDetail>(memberAuditFirmDetailDto)).Property(p => p.Id).IsModified = false;
                                    _adatDBContext.SaveChanges();
                                }
                                else
                                {
                                    _adatDBContext.MemberAuditFirmDetails.Add(AutoMapping.Mapper.Map<MemberAuditFirmDetail>(memberAuditFirmDetailDto));
                                    _adatDBContext.SaveChanges();
                                }
                            }

                        }



                        //if(networkFirmRequestBaseDto.networkFirmRequestApprovalDto !=null  && networkFirmRequestBaseDto.networkFirmRequestApprovalDto.Count >0)
                        //{
                        //    foreach (NetworkFirmRequestApprovalDto networkFirmRequestApprovalDto in networkFirmRequestBaseDto.networkFirmRequestApprovalDto)
                        //    {
                        //        if (networkFirmRequestApprovals != null)
                        //        {
                        //            networkFirmRequestApprovalDto.Versions = 1;
                        //        }
                        //        else
                        //        {
                        //            networkFirmRequestApprovalDto.Versions = networkFirmRequestApprovals.Versions + 1;
                        //        }
                        //        networkFirmRequestApprovalDto.ApprovalTimeStamp = DateTime.UtcNow;
                        //        _adatDBContext.NetworkFirmApprovals.Add(AutoMapping.Mapper.Map<NetworkFirmApproval>(networkFirmRequestApprovalDto));
                        //    }
                        //}


                        base64 = networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRegistrationCertificate;
                        networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRegistrationCertificate = string.Empty;

                        if (!string.IsNullOrEmpty(base64))
                        {
                            string fileName = networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmName + "_" + networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRequestId;
                            networkFirmRequestBaseDto.networkFirmRequestDto.Pdfurl = sharePointHelper.UploadFileInSharePointSite(base64, fileName, false);
                            //var networkFirmRequestLocal = _adatDBContext.NetworkFirmRequests.ToList().Where(p => !string.IsNullOrEmpty(p.NetworkFirmRegistrationNumber) && p.NetworkFirmRegistrationNumber.ToLower() == networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRegistrationNumber.ToLower()).ToList().FirstOrDefault();

                            //if (networkFirmRequestLocal != null)
                            //{
                            //    networkFirmRequestLocal.Pdfurl = pdfUrl;
                            //    _adatDBContext.NetworkFirmRequests.Update(networkFirmRequestLocal).Property(p => p.Id).IsModified = false;
                            //    _adatDBContext.SaveChanges(true);
                            //}
                        }

                        networkFirmRequestBaseDto.networkFirmRequestDto.Id = networkFirmRequest.Id;
                        networkFirmRequestBaseDto.networkFirmRequestDto.LastModifiedTimeStamp = DateTime.UtcNow;
                        var networkFirmRequestNew = AutoMapping.Mapper.Map<NetworkFirmRequest>(networkFirmRequestBaseDto.networkFirmRequestDto);
                        _adatDBContext.NetworkFirmRequests.Update(networkFirmRequestNew).Property(p => p.Id).IsModified = false;
                        _adatDBContext.SaveChanges();

                        if (networkFirmRequestBaseDto.firmUserRequestDtos != null && networkFirmRequestBaseDto.firmUserRequestDtos.Count > 0)
                        {
                            foreach (FirmUserRequestDto userDetailDto in networkFirmRequestBaseDto.firmUserRequestDtos)
                            {
                                if (userDetailDto.UserMailId != null && userDetailDto.DesignationId != null)
                                {
                                    userDetailDto.RequestId = networkFirmRequestNew.Id;
                                    userDetailDto.CreatedTimeStamp = DateTime.Now;
                                    userDetailDto.LastModifiedTimeStamp = DateTime.Now;
                                    userDetailDto.Id = 0;
                                    _adatDBContext.FirmUserRequests.Add(AutoMapping.Mapper.Map<FirmUserRequest>(userDetailDto));
                                    _adatDBContext.SaveChanges();
                                }
                            }
                        }

                        if (networkFirmRequestBaseDto.networkFirmRequestApprovalDto != null && networkFirmRequestBaseDto.networkFirmRequestApprovalDto.Count > 0 && IsExistingApprovedNetwork == false)
                        {
                            networkFirmRequestBaseDto.networkFirmRequestApprovalDto.ForEach(p =>
                            {
                                NetworkFirmApproval networkFirmApproval = _adatDBContext.NetworkFirmApprovals.ToList().Where(u => u.NetworkFirmRequestId == p.Id).ToList().OrderBy(o => o.Versions).ToList().LastOrDefault();
                                if (networkFirmApproval != null)
                                    p.Versions = networkFirmApproval.Versions + 1;
                                p.ApprovalTimeStamp = DateTime.UtcNow;
                            });
                            var networkFrimApprovalList = AutoMapping.Mapper.Map<List<NetworkFirmApproval>>(networkFirmRequestBaseDto.networkFirmRequestApprovalDto);
                            foreach (var item in networkFrimApprovalList)
                            {
                                item.StatusId = networkFirmRequestNew.StatusId.Value;
                                item.NetworkFirmRequestId = networkFirmRequestNew.Id;
                            }
                            _adatDBContext.NetworkFirmApprovals.AddRange(networkFrimApprovalList);

                            _adatDBContext.SaveChanges(true);
                        }

                        if (networkFirmRequestBaseDto.emailNotificationDtos != null && networkFirmRequestBaseDto.emailNotificationDtos.MailTo != null && networkFirmRequestBaseDto.networkFirmRequestDto.StatusId != Constants.Draft)
                        {
                            if (!string.IsNullOrEmpty(networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRequestId))
                                networkFirmRequestBaseDto.emailNotificationDtos.MailBody = networkFirmRequestBaseDto.emailNotificationDtos.MailBody.Replace("*RequestID*", networkFirmRequestBaseDto.networkFirmRequestDto.NetworkFirmRequestId);
                            else
                                networkFirmRequestBaseDto.emailNotificationDtos.MailBody = networkFirmRequestBaseDto.emailNotificationDtos.MailBody.Replace("*RequestID*", "");


                            networkFirmRequestBaseDto.emailNotificationDtos.CreatedTimeStamp = DateTime.UtcNow;
                            _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(networkFirmRequestBaseDto.emailNotificationDtos));

                        }

                        _adatDBContext.SaveChanges();
                        // resp.Result = "Network Firm Onboarding Request <<span class=\"request_id\">" + networkFirmRequestNew.NetworkFirmRequestId + "</span>> Submitted";
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.NFR_Update_Suc, null);
                        response.ResponseMessage = response.ResponseMessage.ToString().Replace("{requestid}", networkFirmRequestNew.NetworkFirmRequestId.ToString());
                        response.Result = resp;
                    }
                    else
                    {
                        // resp.errorResponse = MessageConstant.UpdateNetworkFirmRequestSuccess;
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.NFR_Update_Notfound_Fail, null);


                    }
                }
                else
                {
                    // resp.errorResponse =  MessageConstant.UpdateNetworkFirmRequestInfoMissing;

                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.NFR_Update_Info_Fail, null);


                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                // resp.errorResponse = ex.Message;
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public List<NetworkFirmRequest> GetAllNetworkRequests()
        {
            try
            {
                return _adatDBContext.NetworkFirmRequests.ToList();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        #endregion
    }
}

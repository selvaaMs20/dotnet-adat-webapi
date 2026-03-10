using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;

using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helper.Interface;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Mapper;
using ADATAuditProcessApp.Repository.Definitions;
using AngleSharp.Io;
using Azure;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Microsoft.Extensions.Azure;
using Microsoft.SharePoint.News.DataModel;

namespace ADATAuditProcessApp.Repository
{
    public class RiskITProcessRepository : IRiskITProcessRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;

        private readonly ICommonService _commonService;

        public RiskITProcessRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, ICommonService commonService)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            _commonService = commonService;

        }

        #region UAU - Create

        public APIResponseDTO<string> AddUAUApp(string EngCode)
        {
            var response = new APIResponseDTO<string>();
            string AppId = "App_1000";
            try
            {
                var existingApp = _adatDBContext.EngagementRiskUaus.Where(x => x.EngCode == EngCode).OrderBy(x => x.AppId).LastOrDefault();
                if (existingApp == null)
                {
                    AppId = AppId + 1;
                }
                else
                {
                    int appIdNumber = int.Parse(existingApp.AppId.Replace("App_", ""));
                    appIdNumber++;
                    AppId = "App_" + appIdNumber.ToString("D4");
                }
                response.Result = AppId;
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null); //RECHECK - Success code to be added
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }

        public APIResponseDTO<EngagementRiskUauResponseDto> SaveUAUByAppId(EngagementRiskUauDto engagementRiskUau)
        {
            var Response = new APIResponseDTO<EngagementRiskUauResponseDto>();
            try
            {

                var existingId = _adatDBContext.EngagementRiskUaus.FirstOrDefault(x => x.Id == engagementRiskUau.Id);

                engagementRiskUau.AppInterfaceDetails = string.Join(",", engagementRiskUau.AppInterfaceDetails);

                var engagementRiskUaumapped = AutoMapping.Mapper.Map<EngagementRiskUauDto, EngagementRiskUau>(engagementRiskUau);

                if (existingId != null)                
                    _adatDBContext.EngagementRiskUaus.Update(engagementRiskUaumapped);

                else               
                    _adatDBContext.EngagementRiskUaus.Add(engagementRiskUaumapped);

                
                _adatDBContext.SaveChanges();
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, null, null);
                Response.Result = AutoMapping.Mapper.Map<EngagementRiskUauResponseDto>(engagementRiskUaumapped);

                if (engagementRiskUau.EngagementItprelements != null)
                {
                    if (engagementRiskUau.EngagementItprelements.IdToRemove != null && engagementRiskUau.EngagementItprelements.IdToRemove.Count > 0)
                    {
                        var engagementITPRDetailToRemove = _adatDBContext.EngagementItprelements.Where(p => engagementRiskUau.EngagementItprelements.IdToRemove.Contains(p.Id));
                        _adatDBContext.EngagementItprelements.RemoveRange(engagementITPRDetailToRemove);
                        _adatDBContext.SaveChanges();
                    }

                    if (engagementRiskUau.EngagementItprelements.engagementITPRDetailDtos != null)
                    {

                        var engagementITPRDetailToUpdate = AutoMapping.Mapper.Map<List<EngagementItprelement>>(engagementRiskUau.EngagementItprelements.engagementITPRDetailDtos.Where(k => k.Id != 0));

                        /*RECHECK - Check if this scenario can come
                        if (engagementITPRDetailToUpdate != null && engagementITPRDetailToUpdate.Count > 0)
                        {
                            foreach (var items in engagementITPRDetailToUpdate)
                            {
                                items.EngagementDetailsId = EngagementDetail.Id;
                                items.AuditFirmClientDetailsId = EngagementDetail.AuditFirmClientDetailsId;
                                items.EngagementCode = EngagementDetail.EngagementCode;
                            }
                            _adatDBContext.EngagementBranchDetails.UpdateRange(engagementBranchDetailToUpdate);
                            _adatDBContext.SaveChanges();
                        Response.Result.engagementITPRDetailDtos = AutoMapping.Mapper.Map<List<EngagementItprElementDto>>(engagementITPRDetailToUpdate)
                     
                        }*/

                        var engagementITPRDetailToAdd = AutoMapping.Mapper.Map<List<EngagementItprelement>>(engagementRiskUau.EngagementItprelements.engagementITPRDetailDtos.Where(k => k.Id == 0));
                        if (engagementITPRDetailToAdd != null && engagementITPRDetailToAdd.Count > 0)
                        {

                            var existingITPR = _adatDBContext.EngagementItprelements.Where(x => x.Engcode == engagementRiskUau.EngCode && x.UauappId == engagementRiskUaumapped.Id).Select(x => x.ItprocessName).ToList();
                            foreach (var items in engagementITPRDetailToAdd)
                            {
                                items.UauappId = engagementRiskUaumapped.Id;
                                if (existingITPR.Contains(items.ItprocessName))
                                    engagementITPRDetailToAdd.Remove(items); //removing from the To addlist as its already present

                            }
                            _adatDBContext.EngagementItprelements.AddRange(engagementITPRDetailToAdd);
                            _adatDBContext.SaveChanges();
                            Response.Result.engagementITPRDetailDtos = AutoMapping.Mapper.Map<List<EngagementItprElementDto>>(engagementITPRDetailToAdd);
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, null, null);
            }
            return Response;
        }

        public APIResponseDTO<string> SaveUAUByEngCode(string EngCode)
        {
            var Response = new APIResponseDTO<string>();
            try
            {
                var moveAppsToIKFA = _adatDBContext.EngagementRiskUaus.Where(x => x.EngCode == EngCode).ToList();

                var existingIKFAApp = _adatDBContext.EngagementIkfas.Where(x => x.EngCode == EngCode).Select(x => x.AppId).ToList();
                List<EngagementIkfa> IKFAApps = new List<EngagementIkfa>();
                foreach (var app in moveAppsToIKFA)
                {
                    if (!existingIKFAApp.Contains(app.AppId))
                    {
                        EngagementIkfa engagementIkfa = new EngagementIkfa();
                        engagementIkfa.AppId = app.AppId;
                        engagementIkfa.UauappId = app.Id;
                        engagementIkfa.EngCode = EngCode;
                        engagementIkfa.CreatedTimestamp = DateTime.UtcNow;
                        IKFAApps.Add(engagementIkfa);
                    }
                }
                _adatDBContext.EngagementIkfas.AddRange(IKFAApps);
                _adatDBContext.SaveChanges();
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, Constants.ITPR_UAU_Sav_Succ, null);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, null, null);
            }
            return Response;
        }

        #endregion

        #region UAU - Get

        public APIResponseDTO<EngagementRiskUauResponseDtos> GetAllAppsUAU(string EngCode, string userId, string RiskProcess)
        {
            var Response = new APIResponseDTO<EngagementRiskUauResponseDtos>();
            var responsedto = new EngagementRiskUauResponseDtos();
            try
            {
                var EngagementRiskStatuses = _adatDBContext.EngagementRiskStatuses
                    .Where(x => x.EngCode == EngCode && x.ItemId == Constants.ITPRItemId && x.ItemCategory.ToLower() == Constants.ItemCategory.ToLower() && x.RiskProcess.ToLower() == RiskProcess.ToLower())
                    .FirstOrDefault();

                if (EngagementRiskStatuses != null)
                    if (EngagementRiskStatuses.Status == Constants.IP || EngagementRiskStatuses.Status == Constants.IPAR)
                        responsedto.TotalStatus = Constants.IP;
                    else
                        responsedto.TotalStatus = EngagementRiskStatuses.Status;

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(EngCode, Constants.ITPRItemId, Constants.ItemCategory, userId, RiskProcess);
                responsedto.canView = riskPermissionDto.canView;
                responsedto.canEdit = riskPermissionDto.canEdit;
                responsedto.canEditReview = riskPermissionDto.canEditReview;
                responsedto.roleId = riskPermissionDto.role;
                responsedto.IsLastReviewer = riskPermissionDto.isLastReviewer;

                var engagementRiskUaus = _adatDBContext.EngagementRiskUaus
                    .Where(x => x.EngCode == EngCode)
                    .ToList();

                var engagementRiskUausbyId = engagementRiskUaus.Select(x => x.Id).ToList();
                var result = AutoMapping.Mapper.Map<EngagementRiskUauResponseDtos>(responsedto);
                result.EngagementRiskUauDto = AutoMapping.Mapper.Map<List<EngagementRiskUauResponseDto>>(engagementRiskUaus);
                
                foreach (var Itprelemnt in result.EngagementRiskUauDto)
                    Itprelemnt.engagementITPRDetailDtos = AutoMapping.Mapper.Map<List<EngagementItprElementDto>>(_adatDBContext.EngagementItprelements.Where(x => x.Engcode == Itprelemnt.EngCode && x.UauappId == Itprelemnt.Id).ToList());
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, null, null);
                Response.Result = result;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, null, null);
            }
            return Response;
        }




        public RiskPermissionDto CheckEngRolewithStatus(string EngCode, string ItemId, string ItemCategory, string UserId, string RiskProcess)
        {
            RiskPermissionDto response = new RiskPermissionDto();
            response.canView = true;
            response.canEdit = false;
            var engagementRiskStatus = new EngagementRiskStatus();
            engagementRiskStatus = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(c => c.EngCode == EngCode && c.ItemId == ItemId && c.ItemCategory.ToLower() == ItemCategory.ToLower() && c.RiskProcess.ToLower() == RiskProcess.ToLower());
            if (engagementRiskStatus != null)
            {
                var engdetail = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == engagementRiskStatus.EngCode);
                if (engdetail != null)
                {
                    var sectionConfigDetail = _adatDBContext.EngagementAfSectionConfigs.FirstOrDefault(c => c.EngagementDetailsId == engdetail.Id && c.SectionCode == engagementRiskStatus.ItemId);
                    if (sectionConfigDetail != null)
                    {
                        var SectionAllocation = _adatDBContext.EngagementAfSectionAllocations.FirstOrDefault(x => x.EngAfsectionConfigId == sectionConfigDetail.Id && x.EngagementCode == EngCode
        && x.UserId == UserId);

                        if (SectionAllocation != null)
                        {

                            response.role = SectionAllocation.EngagementRoleId.Value;
                            if ((SectionAllocation.EngagementRoleId == Constants.Preparer && (engagementRiskStatus.Status == Constants.IP || engagementRiskStatus.Status == Constants.IPAR || engagementRiskStatus.Status == Constants.NotStarted || engagementRiskStatus.Status == Constants.Completed)) //Not completed
                                || (SectionAllocation.EngagementRoleId == Constants.PrimaryReviewer && engagementRiskStatus.Status == Constants.PR)
                                || (SectionAllocation.EngagementRoleId == Constants.Reviewer1 && engagementRiskStatus.Status == Constants.R1)
                                || (SectionAllocation.EngagementRoleId == Constants.Reviewer2 && engagementRiskStatus.Status == Constants.R2)
                                || (SectionAllocation.EngagementRoleId == Constants.Reviewer3 && engagementRiskStatus.Status == Constants.R3)
                                || (SectionAllocation.EngagementRoleId == Constants.Reviewer4 && engagementRiskStatus.Status == Constants.R4)
                                || (SectionAllocation.EngagementRoleId == Constants.EQCR_Reviewer1 && (engagementRiskStatus.Status == Constants.IPEQCR1))
                                || (SectionAllocation.EngagementRoleId == Constants.EQCR_Reviewer2 && (engagementRiskStatus.Status == Constants.IPEQCR2)))
                                response.canEdit = true;
                            var LastRoleId = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngAfsectionConfigId == sectionConfigDetail.Id).OrderByDescending(m => m.EngagementRoleId).Select(k => k.EngagementRoleId).FirstOrDefault();

                            response.isLastReviewer = LastRoleId != null && SectionAllocation.EngagementRoleId == LastRoleId ? true : false;

                            if ((SectionAllocation.EngagementRoleId == Constants.EQCR_Reviewer1 || SectionAllocation.EngagementRoleId == Constants.EQCR_Reviewer2) && (engagementRiskStatus.Status != Constants.IP && engagementRiskStatus.Status != Constants.NotStarted))
                                response.canEditReview = true;
                            else
                                response.canEditReview = false;
                        }
                    }
                }
            }
            else
                response.canEdit = false;

            return response;
        }





        public APIResponseDTO<EngagementRiskUauResponseDtos> GetUAUAppById(string EngCode, string AppId, string UserId, string RiskProcess)
        {
            //UserId to be handled in diff way 
            var response = new APIResponseDTO<EngagementRiskUauResponseDtos>();
            var responsedto = new EngagementRiskUauResponseDtos();
            try
            {
                var engagementRiskStatuses = _adatDBContext.EngagementRiskStatuses
                   .FirstOrDefault(x => x.EngCode == EngCode && x.ItemId == Constants.ITPRItemId && x.ItemCategory.ToLower() == Constants.ItemCategory.ToLower() && x.RiskProcess.ToLower() == RiskProcess.ToLower());
               
                if (engagementRiskStatuses != null)
                    if (engagementRiskStatuses.Status == Constants.IP || engagementRiskStatuses.Status == Constants.IPAR)
                        responsedto.TotalStatus = Constants.IP;
                    else
                        responsedto.TotalStatus = engagementRiskStatuses.Status;

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(EngCode, Constants.ITPRItemId, Constants.ItemCategory, UserId, RiskProcess);
                responsedto.canView = riskPermissionDto.canView;
                responsedto.canEdit = riskPermissionDto.canEdit;
                responsedto.canEditReview = riskPermissionDto.canEditReview;
                responsedto.roleId = riskPermissionDto.role;
                responsedto.IsLastReviewer = riskPermissionDto.isLastReviewer;

                var engagementRiskUaus = _adatDBContext.EngagementRiskUaus
             .FirstOrDefault(x => x.EngCode == EngCode && x.AppId == AppId);
                var itprElementByAppId = _adatDBContext.EngagementItprelements.Where(x => x.Engcode == EngCode && x.UauappId == engagementRiskUaus.Id).ToList();//RECHECK
                var result = AutoMapping.Mapper.Map<EngagementRiskUauResponseDtos>(responsedto);
                result.engagementRiskUauResponse = AutoMapping.Mapper.Map<EngagementRiskUauResponseDto>(engagementRiskUaus);
                result.engagementRiskUauResponse.engagementITPRDetailDtos = AutoMapping.Mapper.Map<List<EngagementItprElementDto>>(itprElementByAppId);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = result;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }

        #endregion

        public APIResponseDTO<LayerDomainResponseDto> GetDomainLayerApplicability()
        {
            var response = new APIResponseDTO<LayerDomainResponseDto>();
            try
            {
                LayerDomainResponseDto res = new LayerDomainResponseDto();
                var layers = _adatDBContext.MasterLayerApplicabilities.ToList();
                var domains = _adatDBContext.MasterDomainApplicabilities.ToList();
                var layerDomains = _adatDBContext.MasterMappingLayerDomains.ToList();

                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                res.Layers = new List<MasterLayerApplicability>();
                res.Domains = new List<MasterDomainApplicability>();
                res.LayerDomain = new List<MasterMappingLayerDomain>();
                res.Layers = layers;
                res.Domains = domains;
                res.LayerDomain = layerDomains;
                response.Result = res;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }

        public APIResponseDTO<List<EngagementItprelement>> GetAllITPRelement(string EngCode)
        {
            var response = new APIResponseDTO<List<EngagementItprelement>>();
            try
            {
                var result = _adatDBContext.EngagementItprelements.Where(x => x.Engcode == EngCode).ToList();
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = result;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }

        #region IKFA - Get

        public APIResponseDTO<EngagementRiskIKFAResponseDtos> GetIKFAbyAppId(string AppId, string Engcode, string UserId, string RiskProcess)
        {
            var response = new APIResponseDTO<EngagementRiskIKFAResponseDtos>();
            var responsedto = new EngagementRiskIKFAResponseDtos();

            try
            {

                var EngagementRiskStatuses = _adatDBContext.EngagementRiskStatuses
                   .FirstOrDefault(x => x.EngCode == Engcode && x.ItemId == Constants.ITPRItemId && x.ItemCategory.ToLower() == Constants.ItemCategory.ToLower() && x.RiskProcess.ToLower() == RiskProcess.ToLower()) ;
                
                if (EngagementRiskStatuses != null)
                    if (EngagementRiskStatuses.Status == Constants.IP || EngagementRiskStatuses.Status == Constants.IPAR)
                        responsedto.TotalStatus = Constants.IP;

                    else
                        responsedto.TotalStatus = EngagementRiskStatuses.Status;

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(Engcode, Constants.ITPRItemId, Constants.ItemCategory, UserId, RiskProcess);
                responsedto.canView = riskPermissionDto.canView;
                responsedto.canEdit = riskPermissionDto.canEdit;
                responsedto.canEditReview = riskPermissionDto.canEditReview;
                responsedto.roleId = riskPermissionDto.role;
                responsedto.IsLastReviewer = riskPermissionDto.isLastReviewer;

                var result = _adatDBContext.EngagementIkfas.FirstOrDefault(x => x.AppId == AppId && x.EngCode == Engcode);
                var engagementUAU = _adatDBContext.EngagementRiskUaus.FirstOrDefault(x => x.AppId == AppId && x.EngCode == Engcode);
                if (result != null)
                {
                    var ikfaResponseDtos = AutoMapping.Mapper.Map<EngagementRiskIKFAResponseDtos>(responsedto);
                    ikfaResponseDtos.IKFAResponseDto = AutoMapping.Mapper.Map<IKFAResponseDto>(result);
                    ikfaResponseDtos.IKFAResponseDto.AppDb = engagementUAU.AppDb;
                    ikfaResponseDtos.IKFAResponseDto.AppDbdescription = engagementUAU.AppDbdescription;
                    var mastermappedapptobus = _adatDBContext.EngagementRiskMappedApplicationToBusinesses
                        .Where(x => x.Ikfaid == result.Id)
                        .ToList();
                    var mappedApplicationToBusinessesDto = AutoMapping.Mapper.Map<List<EngagementRiskMappedApplicationToBusinessDto>>(mastermappedapptobus);
                    ikfaResponseDtos.IKFAResponseDto.engagementRiskMappedApplicationToBusinesses = mappedApplicationToBusinessesDto;
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = ikfaResponseDtos;
                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, null);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }


        public APIResponseDTO<EngagementRiskIKFAResponseDtos> GetAllAppsIKFA(string EngCode, string UserId, string RiskProcess)
        {
            var response = new APIResponseDTO<EngagementRiskIKFAResponseDtos>();
            var responsedto = new EngagementRiskIKFAResponseDtos();
            try
            {
                var engagementRiskStatuses = _adatDBContext.EngagementRiskStatuses
                   .FirstOrDefault(x => x.EngCode == EngCode && x.ItemId == Constants.ITPRItemId && x.ItemCategory.ToLower() == Constants.ItemCategory.ToLower() && x.RiskProcess.ToLower() == RiskProcess.ToLower());
                
                if (engagementRiskStatuses != null)
                    if (engagementRiskStatuses.Status == Constants.IP || engagementRiskStatuses.Status == Constants.IPAR)
                        responsedto.TotalStatus = Constants.IP;
                    else
                        responsedto.TotalStatus = engagementRiskStatuses.Status;

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(EngCode, Constants.ITPRItemId, Constants.ItemCategory, UserId, RiskProcess);
                responsedto.canView = riskPermissionDto.canView;
                responsedto.canEdit = riskPermissionDto.canEdit;
                responsedto.canEditReview = riskPermissionDto.canEditReview;
                responsedto.roleId = riskPermissionDto.role;
                responsedto.IsLastReviewer = riskPermissionDto.isLastReviewer;
                var result = _adatDBContext.EngagementIkfas.Where(x => x.EngCode == EngCode).ToList();
                var uauApps = _adatDBContext.EngagementRiskUaus.Where(x => x.EngCode == EngCode).ToList();
                var ikfaResponseDtoList = AutoMapping.Mapper.Map<EngagementRiskIKFAResponseDtos>(responsedto);
                ikfaResponseDtoList.IKFAResponseList = AutoMapping.Mapper.Map<List<IKFAResponseDto>>(result);
                var ikfaList = ikfaResponseDtoList.IKFAResponseList.Select(x => x.Id).ToList();
                var appBusinessModule = _adatDBContext.EngagementRiskMappedApplicationToBusinesses.Where(x => ikfaList.Contains(x.Ikfaid));
                
                foreach (var app in ikfaResponseDtoList.IKFAResponseList)
                {
                    app.AppDb = uauApps.FirstOrDefault(x => x.Id == app.UAUAppID)?.AppDb;
                    app.AppDbdescription = uauApps.FirstOrDefault(x => x.Id == app.UAUAppID)?.AppDbdescription;
                    app.engagementRiskMappedApplicationToBusinesses = AutoMapping.Mapper.Map<List<EngagementRiskMappedApplicationToBusinessDto>>(appBusinessModule.Where(x => x.Ikfaid == app.Id));
                }
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = ikfaResponseDtoList;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }

        //Get Impacted Account Balance by engCode
        public APIResponseDTO<List<ImpactedAccountBalanceDto>> GetAllImpactedAccountBalanceByEngCode(string engCode)
        {
            var response = new APIResponseDTO<List<ImpactedAccountBalanceDto>>();
            try
            {
                var engagementDetails = _adatDBContext.EngagementDetails.FirstOrDefault(ed => ed.EngagementCode == engCode);
                var impactedAccountBalance = _adatDBContext.EngagementAfSectionConfigs.Where(eafsc => eafsc.EngagementDetailsId == engagementDetails.Id).ToList();
                var accountBalance = impactedAccountBalance.Select(ab => new ImpactedAccountBalanceDto
                {
                    Id = ab.Id,
                    EngagementDetailsId = ab.EngagementDetailsId,
                    SectionCode = ab.SectionCode,
                    SectionName = ab.SectionName

                }).ToList();
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = accountBalance;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;

        }


        #endregion

        #region IKFA - Create

        public APIResponseDTO<IKFAResponseDto> SaveIKFA(IKFARequesteDto engagementRiskIKFA)
        {
            var Response = new APIResponseDTO<IKFAResponseDto>();
            try
            {
                var existingId = _adatDBContext.EngagementIkfas.FirstOrDefault(x => x.AppId == engagementRiskIKFA.AppId);

                var engagementIKFAEntity = AutoMapping.Mapper.Map<EngagementIkfa>(engagementRiskIKFA);
                if (existingId == null)
                {
                    _adatDBContext.EngagementIkfas.Add(engagementIKFAEntity);
                    _adatDBContext.SaveChanges();
                }
                else
                {
                    _adatDBContext.EngagementIkfas.Update(engagementIKFAEntity).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();
                }
                if (engagementRiskIKFA.BusinessProcess != null && engagementRiskIKFA.BusinessProcess.Count > 0)
                {
                    var business = AutoMapping.Mapper.Map<List<MasterClientBusinessProcessMapping>>(engagementRiskIKFA.BusinessProcess.Where(k => k.Id == 0).ToList());

                    var engCode = _adatDBContext.EngagementRiskUaus.Where(x => x.Id == engagementRiskIKFA.UauappId).Select(x => x.EngCode).FirstOrDefault();
                    var clientId = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engCode).Select(x => x.AuditFirmClientDetailsId).FirstOrDefault();

                    var existingAppBusinessProcessList = _adatDBContext.MasterClientBusinessProcessMappings.Where(x => x.AuditfirmClientId == clientId).Select(x => x.BusinessName).ToList();

                    var itemsToRemove = new List<MasterClientBusinessProcessMapping>();
                    foreach (var item in business)
                    {
                        item.AuditfirmClientId = (int)clientId;
                        if (existingAppBusinessProcessList.Contains(item.BusinessName, StringComparer.OrdinalIgnoreCase))
                            itemsToRemove.Add(item);

                    }
                    foreach (var item in itemsToRemove)
                        business.Remove(item);


                    _adatDBContext.MasterClientBusinessProcessMappings.AddRange(business);
                    _adatDBContext.SaveChanges();
                }

                if (engagementRiskIKFA.BusinessNameIdsToRemove != null && engagementRiskIKFA.BusinessNameIdsToRemove.Count > 0)
                {
                    var businessNameIdsToRemove = _adatDBContext.MasterClientBusinessProcessMappings
                        .Where(p => engagementRiskIKFA.BusinessNameIdsToRemove.Contains(p.Id));

                    _adatDBContext.MasterClientBusinessProcessMappings.RemoveRange(businessNameIdsToRemove);
                    _adatDBContext.SaveChanges();
                }

                if (engagementRiskIKFA.ModuleName != null && engagementRiskIKFA.ModuleName.Count > 0)
                {
                    var ModuleNames = AutoMapping.Mapper.Map<List<MasterRiskItappModulesName>>(engagementRiskIKFA.ModuleName.Where(k => k.Id == 0).ToList());
                    var engCode = _adatDBContext.EngagementRiskUaus.FirstOrDefault(x => x.Id == engagementRiskIKFA.UauappId);

                    var clientId = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engCode.EngCode).Select(x => x.AuditFirmClientDetailsId).FirstOrDefault();

                    var existingAppModuleList = _adatDBContext.MasterRiskItappModulesNames.Where(x => x.AuditfirmClientId == clientId && x.AppId == engCode.AppId).Select(x => x.ModuleName).ToList();

                    var modulesToRemove = new List<MasterRiskItappModulesName>();
                    foreach (var item in ModuleNames)
                    {
                        item.AuditfirmClientId = (int)clientId;
                        item.AppId = engCode.AppId;
                        if (existingAppModuleList.Contains(item.ModuleName, StringComparer.OrdinalIgnoreCase))
                            modulesToRemove.Add(item);

                    }
                    foreach (var item in modulesToRemove)
                        ModuleNames.Remove(item);


                    _adatDBContext.MasterRiskItappModulesNames.AddRange(ModuleNames);
                    _adatDBContext.SaveChanges();
                }

                if (engagementRiskIKFA.ModuleNameIdsToRemove != null && engagementRiskIKFA.ModuleNameIdsToRemove.Count > 0)
                {
                    var moduleNameIdsToRemove = _adatDBContext.MasterRiskItappModulesNames
                        .Where(p => engagementRiskIKFA.ModuleNameIdsToRemove.Contains(p.Id));

                    _adatDBContext.MasterRiskItappModulesNames.RemoveRange(moduleNameIdsToRemove);
                    _adatDBContext.SaveChanges();
                }


                if (engagementRiskIKFA.MappedApplicationToBusinesses != null && engagementRiskIKFA.MappedApplicationToBusinesses.Count > 0)
                {
                    var newMappings = AutoMapping.Mapper.Map<List<EngagementRiskMappedApplicationToBusiness>>(engagementRiskIKFA.MappedApplicationToBusinesses.Where(k => k.Id == 0));

                    var existingAppBusinessList = _adatDBContext.EngagementRiskMappedApplicationToBusinesses.Where(x => x.Ikfaid == engagementIKFAEntity.Id).Select(x => x.ApplicationtoBusinessName).ToList();
                    foreach (var items in newMappings)
                    {
                        items.Ikfaid = engagementIKFAEntity.Id;
                        if (existingAppBusinessList.Contains(items.ApplicationtoBusinessName)) //RECHECK ToLOwer check to be added
                            newMappings.Remove(items); //removing from the To addlist as its already present
                    }
                    _adatDBContext.EngagementRiskMappedApplicationToBusinesses.AddRange(newMappings);
                    _adatDBContext.SaveChanges();
                }
                //For existing items ,it will be without zero . And we are not handling that.

                if (engagementRiskIKFA.AppBusinessIdsToRemove != null && engagementRiskIKFA.AppBusinessIdsToRemove.Count > 0)
                {
                    var engagementMappedApplicationToRemove = _adatDBContext.EngagementRiskMappedApplicationToBusinesses
                        .Where(p => engagementRiskIKFA.AppBusinessIdsToRemove.Contains(p.Id));

                    _adatDBContext.EngagementRiskMappedApplicationToBusinesses.RemoveRange(engagementMappedApplicationToRemove);
                    _adatDBContext.SaveChanges();
                }
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, null, "IKFA details saved succesfully");


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Response;
        }



        public APIResponseDTO<string> SaveIKFAByEngCode(string EngCode)
        {
            var Response = new APIResponseDTO<string>();
            try
            {
                var moveAppsToRAIT = _adatDBContext.EngagementIkfas
                    .Where(x => x.EngCode == EngCode && x.Itgscope == true)
                    .ToList();

                var existingRAITAppIds = _adatDBContext.EngagementRaits
                    .Where(x => x.EngCode == EngCode)
                    .Select(x => x.AppId)
                    .ToList();

                var newRAITApps = moveAppsToRAIT
                    .Where(app => !existingRAITAppIds.Contains(app.AppId))
                    .Select(app => new EngagementRait
                    {
                        AppId = app.AppId,
                        UauappId = app.UauappId,
                        EngCode = EngCode
                    })
                    .ToList();

                _adatDBContext.EngagementRaits.AddRange(newRAITApps);
                _adatDBContext.SaveChanges();

                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, Constants.ITPR_MoveIKFA_Succ, null);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, null, null);
            }
            return Response;
        }



        #endregion

        #region RAIT - Get


        public APIResponseDTO<EngagementRiskRAITResponseDtos> GetAllRAIT(string EngCode, string UserId, string RiskProcess)
        {
            var response = new APIResponseDTO<EngagementRiskRAITResponseDtos>();
            var responsedto = new EngagementRiskRAITResponseDtos();
            try
            {
                var engagementRiskStatuses = _adatDBContext.EngagementRiskStatuses
                   .FirstOrDefault(x => x.EngCode == EngCode && x.ItemId == Constants.ITPRItemId && x.ItemCategory.ToLower() == Constants.ItemCategory.ToLower() && x.RiskProcess.ToLower() == RiskProcess.ToLower());
                
                if (engagementRiskStatuses != null)
                    if (engagementRiskStatuses.Status == Constants.IP || engagementRiskStatuses.Status == Constants.IPAR)
                        responsedto.TotalStatus = Constants.IP;

                    else
                        responsedto.TotalStatus = engagementRiskStatuses.Status;

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(EngCode, Constants.ITPRItemId, Constants.ItemCategory, UserId, RiskProcess);
                responsedto.canView = riskPermissionDto.canView;
                responsedto.canEdit = riskPermissionDto.canEdit;
                responsedto.canEditReview = riskPermissionDto.canEditReview;
                responsedto.roleId = riskPermissionDto.role;
                responsedto.IsLastReviewer = riskPermissionDto.isLastReviewer;
                var raitList = _adatDBContext.EngagementRaits.Where(x => x.EngCode == EngCode).ToList();
                var result = AutoMapping.Mapper.Map<EngagementRiskRAITResponseDtos>(responsedto);
                result.EngagementRaitDtolist = AutoMapping.Mapper.Map<List<EngagementRaitDto>>(raitList);

                foreach (var item in result.EngagementRaitDtolist)
                {
                    var uauDetails = _adatDBContext.EngagementRiskUaus.Where(x => x.AppId == item.AppId).FirstOrDefault();
                    item.AppDb = uauDetails.AppDb;
                }
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = result;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }

        public APIResponseDTO<EngagementRiskRAITResponseDtos> GetRAITbyAppId(string AppId, string EngCode, string UserId, string RiskProcess)
        {
            var response = new APIResponseDTO<EngagementRiskRAITResponseDtos>();
            var responsedto = new EngagementRiskRAITResponseDtos();

            try
            {
                var engagementRiskStatuses = _adatDBContext.EngagementRiskStatuses
                   .FirstOrDefault(x => x.EngCode == EngCode && x.ItemId == Constants.ITPRItemId && x.ItemCategory.ToLower() == Constants.ItemCategory.ToLower() && x.RiskProcess.ToLower() == RiskProcess.ToLower());
                
                if (engagementRiskStatuses != null)
                    if (engagementRiskStatuses.Status == Constants.IP || engagementRiskStatuses.Status == Constants.IPAR)
                        responsedto.TotalStatus = Constants.IP;
                    else
                        responsedto.TotalStatus = engagementRiskStatuses.Status;
                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(EngCode, Constants.ITPRItemId, Constants.ItemCategory, UserId, RiskProcess);
                responsedto.canView = riskPermissionDto.canView;
                responsedto.canEdit = riskPermissionDto.canEdit;
                responsedto.canEditReview = riskPermissionDto.canEditReview;
                responsedto.roleId = riskPermissionDto.role;
                responsedto.IsLastReviewer = riskPermissionDto.isLastReviewer;
                var ikfaList = _adatDBContext.EngagementIkfas.FirstOrDefault(x => x.AppId == AppId && x.EngCode == EngCode);
                
                if (ikfaList != null)
                { 
                    var result = AutoMapping.Mapper.Map<EngagementRiskRAITResponseDtos>(responsedto);
                    var raitList = _adatDBContext.EngagementRaits.Where(x => x.UauappId == ikfaList.UauappId && x.EngCode == EngCode).ToList();
                    result.EngagementRaitDtolist = AutoMapping.Mapper.Map<List<EngagementRaitDto>>(raitList);
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = result;
                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, null);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }






        public APIResponseDTO<EngagementRiskRAITResponseDtos> GetRAITAppDetails(string AppId, string EngCode, string UserId, string RiskProcess)
        {
            var response = new APIResponseDTO<EngagementRiskRAITResponseDtos>();
            var responsedto = new EngagementRiskRAITResponseDtos();
            try
            {

                var EngagementRiskStatuses = _adatDBContext.EngagementRiskStatuses
                   .FirstOrDefault(x => x.EngCode == EngCode && x.ItemId == Constants.ITPRItemId && x.ItemCategory.ToLower() == Constants.ItemCategory.ToLower() && x.RiskProcess.ToLower() == RiskProcess.ToLower());

                if (EngagementRiskStatuses != null)
                    if (EngagementRiskStatuses.Status == Constants.IP || EngagementRiskStatuses.Status == Constants.IPAR)
                        responsedto.TotalStatus = Constants.IP;

                    else
                        responsedto.TotalStatus = EngagementRiskStatuses.Status;

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(EngCode, Constants.ITPRItemId, Constants.ItemCategory, UserId, RiskProcess);
                responsedto.canView = riskPermissionDto.canView;
                responsedto.canEdit = riskPermissionDto.canEdit;
                responsedto.canEditReview = riskPermissionDto.canEditReview;
                responsedto.roleId = riskPermissionDto.role;
                responsedto.IsLastReviewer = riskPermissionDto.isLastReviewer;
                var raitdetails = _adatDBContext.EngagementRaits.FirstOrDefault(x => x.AppId == AppId && x.EngCode == EngCode);
                
                if (raitdetails != null)
                {
                    var UauDetails = _adatDBContext.EngagementRiskUaus.FirstOrDefault(x => x.Id == raitdetails.UauappId);//RECHECK
                    var result = AutoMapping.Mapper.Map<EngagementRiskRAITResponseDtos>(responsedto);
                    var engagementRaitDto = new EngagementRaitDto
                    {
                        Id = raitdetails.Id,
                        AppId = raitdetails.AppId,
                        Pervasivness = raitdetails?.Pervasivness,
                        VolumeTrans = raitdetails?.VolumeTrans,
                        AutoControls = raitdetails?.AutoControls,
                        AutoReports = raitdetails?.AutoReports,
                        HistoryOfErrors = raitdetails?.HistoryOfErrors,
                        Itstatus = raitdetails?.Itstatus,
                        NoOfUsers = raitdetails?.NoOfUsers,
                        Complexity = raitdetails?.Complexity,
                        Modification = raitdetails?.Modification,
                        DataMig = raitdetails.DataMig,
                        SisJobs = raitdetails.SisJobs,
                        IsWebFacing = raitdetails.IsWebFacing,
                        IsAuditTrial = raitdetails.IsAuditTrial,
                        Raitclassification = raitdetails.Raitclassification,
                        Factors = raitdetails.Factors,
                        EngCode = UauDetails.EngCode,
                        UAUproperties = new UAUproperties
                        {
                            UAUId = UauDetails.Id,
                            UauappId = UauDetails.AppId,
                            UauAppName = UauDetails.AppDb,
                            UauAppDescription = UauDetails.AppDbdescription,
                            UauAppNature = UauDetails.Nature,
                            UauAppSourceCode = UauDetails.SourceCode
                        }
                    };
                    result.EngagementRaitDto = engagementRaitDto;
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = result;
                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, null);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }

        #endregion

        #region RAIT - Create

        public APIResponseDTO<EngagementRaitDto> SaveRait(EngagementRaitResponse engagementRaitDto)
        {
            var response = new APIResponseDTO<EngagementRaitDto>();
            try
            {
                var engagementUAU = _adatDBContext.EngagementRiskUaus.FirstOrDefault(x => x.Id == engagementRaitDto.UauappId);
                var existingId = _adatDBContext.EngagementRaits.FirstOrDefault(x => x.AppId == engagementRaitDto.AppId);

                var engagementRaitEntity = AutoMapping.Mapper.Map<EngagementRaitResponse, EngagementRait>(engagementRaitDto);
                if (existingId == null)
                {

                    _adatDBContext.EngagementRaits.Add(engagementRaitEntity);
                    _adatDBContext.SaveChanges();
                }
                else
                {

                    _adatDBContext.EngagementRaits.Update(engagementRaitEntity);
                    _adatDBContext.SaveChanges();
                }

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = AutoMapping.Mapper.Map<EngagementRaitDto>(engagementRaitEntity);
                var UAUproperties = new UAUproperties
                {
                    UauappId = engagementUAU.AppId,
                    UauAppName = engagementUAU.AppDb,
                    UauAppDescription = engagementUAU.AppDbdescription,
                    UauAppSourceCode = engagementUAU.SourceCode,
                    UauAppNature = engagementUAU.Nature

                };

                response.Result.UAUproperties = UAUproperties;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        #endregion

        private List<MoveRiskITPRDto> MoveRisk_ITPR(string EngCode, string CreatedUserId)
        {
            var allITPRElements = _adatDBContext.EngagementItprelements.Where(x => x.Engcode == EngCode).ToList();
            List<MoveRiskITPRDto> moveRiskITPRDtos = new List<MoveRiskITPRDto>();

            foreach (var element in allITPRElements)
            {
                // Move Engagement_Risk_Status entries for the current element
                MoveEngagementRiskStatus(element, CreatedUserId);

                // Retrieve the list of ITPRElements along with their associated Risks
                MoveRiskITPRDto itprElement = new MoveRiskITPRDto
                {
                    ItprocessName = element.ItprocessName,
                    Risks = new List<RiskMappingInfo>()
                };

                List<string> riskIdsForElement = GetRiskIdsByITPR(element, EngCode);

                foreach (var riskId in riskIdsForElement)
                {
                    // Retrieve the list of riskMappingInfo along with their associated ProcessId and QuestionId
                    RiskMappingInfo riskMappingInfo = GetMappingProcessAndQuestion(riskId, EngCode);
                    if (riskMappingInfo != null)
                        itprElement.Risks.Add(riskMappingInfo);

                }
                moveRiskITPRDtos.Add(itprElement);
            }

            //Move EngagementRisks against element, RiskId, and ProcessId from the list of Risks
            MoveEngagementRisks(moveRiskITPRDtos, EngCode, CreatedUserId);

            return moveRiskITPRDtos;
        }





        private void MoveEngagementRisks(List<MoveRiskITPRDto> moveRiskITPRDtos, string EngCode, string CreatedUserId)
        {
            foreach (var risk in moveRiskITPRDtos)
            {
                foreach (var riskMapping in risk.Risks)
                {
                    var exitingEngagementUABUP = _adatDBContext.EngagementUabUps.FirstOrDefault(e => e.EngCode == EngCode && e.ItemId == risk.ItprocessName && e.ProcessId == riskMapping.ProcessId);

                    //NOTDEFINED whether to handel exitingEngagementUABUP
                    if (exitingEngagementUABUP == null)
                        // Move Engagement_UAB_UP against ProcessId from the list of Risks
                        AddEngagementUABUP(EngCode, risk.ItprocessName, riskMapping.ProcessId, riskMapping.QuestionId, CreatedUserId);

                    // Move EngagementRisks against element, RiskId, and ProcessId from the list of Risks
                    var existingEngRisk = _adatDBContext.EngagementRisks.FirstOrDefault(r => r.EngCode == EngCode && r.ItemId == risk.ItprocessName && r.RiskId == riskMapping.RiskId
                                                        && r.ProcessId == riskMapping.ProcessId); //NOTDEFINED whether to handel existingEngRisk
                    if (existingEngRisk != null)
                        throw new Exception(ITPRConstant.IsEngeRiskExists); //NOTDEFINED

                    else
                    {
                        var masterRisk = _adatDBContext.MasterRisks.FirstOrDefault(r => r.RiskId == riskMapping.RiskId);
                        if (masterRisk != null)
                        {
                            var newRisk = new EngagementRisk
                            {
                                EngCode = EngCode,
                                ItemId = risk.ItprocessName,
                                ItemName = risk.ItprocessName,
                                ItemCategory = ITPRConstant.Itpr,
                                ProcessId = riskMapping.ProcessId,
                                QuestionId = riskMapping.QuestionId,
                                RiskId = riskMapping.RiskId,
                                RiskDescription = masterRisk.RiskDescription,
                                RiskCategory = ITPRConstant.ItprRiskCategory, //RECHECK RiskCategory as PROCESS or Process
                                CreatedUserId = CreatedUserId,
                                CreatedTimestamp = DateTime.UtcNow,
                                LastModifiedUserId = CreatedUserId,
                                LastModifiedTimestamp = DateTime.UtcNow,
                                LastApprovalUserId = null,
                                LastApprovalTimestamp = null,
                                RiskType = ITPRConstant.ItprRiskType,
                                Orgin = null
                            };

                            _adatDBContext.EngagementRisks.Add(newRisk);
                        }
                    }
                }
            }

            _adatDBContext.SaveChanges();
        }

        private void AddEngagementUABUP(string EngCode, string ItprocessName, string ProcessId, string QuetionId, string CreatedUserId)
        {
            var masterProcess = _adatDBContext.MasterProcesses.FirstOrDefault(p => p.ProcessId == ProcessId);
            var msterQuestion = _adatDBContext.MasterQuestions.FirstOrDefault(q => q.QuestionId == QuetionId && q.QuestionCategory == ITPRConstant.ItprRiskCategory);
            var newEngagementUABUP = new EngagementUabUp
            {
                EngCode = EngCode,
                ItemId = ItprocessName,
                ItemName = ItprocessName,
                ItemCategory = ITPRConstant.ItprRiskCategory, //RECHECK RiskCategory as PROCESS or Process
                ProcessId = ProcessId,
                ProcessName = masterProcess.ProcessName,
                QuestionId = QuetionId,
                QuestionName = msterQuestion.Question,
                Status = Constants.NotStarted,
                Response = null,
                Orgin = null,
                QuestionCategory = msterQuestion.QuestionCategory,
                CreatedUserId = CreatedUserId,
                CreatedTimestamp = DateTime.UtcNow,
                LastModifiedUserId = CreatedUserId,
                LastModifiedTimestamp = DateTime.UtcNow,
                LastApprovalUserId = null,
                LastApprovalTimestamp = null,
                Attachments = null,
            };

            _adatDBContext.EngagementUabUps.Add(newEngagementUABUP);
            _adatDBContext.SaveChanges();
        }

        private void MoveEngagementRiskStatus(EngagementItprelement element, string CreatedUserId)
        {
            var exitingRiskStatus = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(rs => rs.EngCode == element.Engcode && rs.ItemId == element.ItprocessName
                                                      && rs.ItemName == element.ItprocessName); //NOTDEFINED whether to handel exitingRiskStatus
            if (exitingRiskStatus == null)
            {
                foreach (var riskProcess in ITPRConstant.RiskProcesses)
                {
                    var newRiskStatusEntry = new EngagementRiskStatus
                    {
                        EngCode = element.Engcode,
                        ItemId = element.ItprocessName,
                        ItemName = element.ItprocessName,
                        ItemCategory = ITPRConstant.Itpr,
                        RiskProcess = riskProcess,
                        CreatedUserId = CreatedUserId,
                        CreatedTimestamp = DateTime.UtcNow,
                        LastModifiedUserId = CreatedUserId,
                        LastModifiedTimestamp = DateTime.UtcNow,
                        LastApprovalUserId = null,
                        LastApprovalTimestamp = null,
                        Status = Constants.NotStarted,
                        IsCompletedOnce = false

                    };
                    _adatDBContext.EngagementRiskStatuses.Add(newRiskStatusEntry);
                }
            }

            _adatDBContext.SaveChanges();
        }

        private List<string> GetRiskIdsByITPR(EngagementItprelement ITPRElements, string engCode)
        {
            var properties = GetDetailsForEngamentRiskMovementProperties(engCode);

            List<string> RiskIds = new List<string>();

            string name = ITPRElements.ItprocessName?.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                string[] parts = name.Split(" - ");
                string itDomain = parts[parts.Length - 1];
                string itElement = parts[parts.Length - 2];

                //Here based on itDomain,itElement and AuStd to get the RiskIds
                var allRiskIds = _adatDBContext.MasterMappingRiskAssertions
                              .Where(r => r.Itelement == itElement && r.Itdomain == itDomain && r.AudStd == properties.AudStd)
                              .Select(r => r.RiskId)
                              .ToList();

                RiskIds.AddRange(allRiskIds);
            }

            return RiskIds;
        }

        private RiskMappingInfo GetMappingProcessAndQuestion(string riskId, string engCode)
        {
            var properties = GetDetailsForEngamentRiskMovementProperties(engCode);

            //Get based on leagalcategory,accStd,AudStd ,MajIndCode and MajInd to get the processId
            var processId = _adatDBContext.MasterMappingRisks
                                .Where(p => p.RiskId == riskId && p.AccStd == properties.AccStd && p.AudStd == properties.AudStd
                                 && p.MajIndCode == properties.MajInd && p.LegalCategory.ToLower() == properties.LegCategory.ToLower())
                                .Select(p => p.ProcessId)
                                .FirstOrDefault();

            //Get based on leagalcategory,accStd,AudStd ,MajIndCode ,processid and MajInd  to get the questionId
            var questionId = _adatDBContext.MasterMappingQuestions
                                .Where(q => q.ProcessId == processId && q.QuestionCategory == ITPRConstant.QuestionCategory
                                 && q.AccStd == properties.AccStd && q.AudStd == properties.AudStd
                                 && q.MajIndCode == properties.MajInd && q.LegalCategory.ToLower() == properties.LegCategory.ToLower())
                                .Select(q => q.QuestionId)
                                .FirstOrDefault();

            if (processId != null && questionId != null)
            {
                return new RiskMappingInfo
                {
                    RiskId = riskId,
                    ProcessId = processId,
                    QuestionId = questionId
                };
            }
            else
            {
                return null;
            }
        }

        //Get the properties for the enga risk move 
        private EngamentRiskMovementPropertiesDto GetDetailsForEngamentRiskMovementProperties(string engCode)
        {
            var engDetails = _adatDBContext.EngagementDetails
                                           .Where(x => x.EngagementCode == engCode)
                                           .FirstOrDefault();

            var accStd = _adatDBContext.MasterApplicableAccountingStandards
                         .Where(x => x.Id == engDetails.ApplicableAccountingStandardsId.Value)
                         .FirstOrDefault();

            var audStd = _adatDBContext.MasterApplicableAuditingStandards
                          .Where(x => x.Id == engDetails.ApplicableAuditingStandardsId)
                         .FirstOrDefault();

            var majInd = _adatDBContext.MasterBasePackRuleSets
                         .Where(x => x.BasePackId == engDetails.AuditFileBasePackId
                          && x.AccStdId == accStd.Id && x.AudStdId == audStd.Id).Select(x => x.MajorIndustryId).FirstOrDefault();

            var majIndName = _adatDBContext.MasterMajorIndustries.Where(x => x.Id == majInd).Select(x => x.Acronym)
                             .FirstOrDefault();

            var legStatus = _adatDBContext.MasterLegalStatuses.Where(x => x.Id == engDetails.LegalStatusId.Value)
                            .FirstOrDefault();

            var legCate = _adatDBContext.MasterLegalCompanyCategories
                          .Where(x => x.Id == legStatus.LegalStatusCategory).Select(x => x.FullForm).FirstOrDefault();


            var engamentRiskMovementConditionDtoDetailes = new EngamentRiskMovementPropertiesDto
            {
                AccStd = accStd?.ToString(),
                AudStd = audStd?.ToString(),
                MajInd = majInd?.ToString(),
                LegCategory = legCate
            };
            return engamentRiskMovementConditionDtoDetailes;
        }


        public APIResponseDTO<string> SubmitRAIT(SubmitRait request)
        {
            try
            {
                var response = new APIResponseDTO<string>();

                setOverAllStatus(request.Engcode, request.UserId, request.ItemId, request.ItemCategory, request.RiskStatus, request.currentstatus);//current status can be submit /sendback

                var currentStatus = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == request.Engcode && x.ItemId == request.ItemId && x.ItemCategory == request.ItemCategory && x.RiskProcess == request.RiskStatus).Select(x => x.Status).FirstOrDefault();
                if (currentStatus == Constants.Completed)
                    MoveRisk_ITPR(request.Engcode, request.UserId);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_SubmitUC_Succ, null);

                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }


        private bool setOverAllStatus(string engCode, string userId, string itemId, string itemCategory, string riskProcess, int status)
        {
            try
            {
                var riskstatusupdation = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory.ToLower() == itemCategory.ToLower() && x.RiskProcess.ToLower() == riskProcess.ToLower()).FirstOrDefault();
                if (riskstatusupdation != null)
                {
                    var engDetail = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engCode).FirstOrDefault();

                    if (status == Constants.UISendBack)
                        riskstatusupdation.Status = Constants.IPAR;

                    else if (status == Constants.UISubmit)
                    {
                        if (engDetail != null)
                        {
                            var engSec = _adatDBContext.EngagementAfSectionConfigs.Where(x => x.EngagementDetailsId == engDetail.Id && x.SectionCode == itemId).FirstOrDefault();
                            if (engSec != null)
                            {
                                var engSecAlloation = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngAfsectionConfigId == engSec.Id).OrderBy(m => m.EngagementRoleId).ToList();
                                List<int> EngRoleList = engSecAlloation.Select(x => x.EngagementRoleId.Value).ToList();
                                var currentUser = engSecAlloation.FindLast(x => x.UserId == userId);
                                if (currentUser != null)
                                {
                                    if (currentUser.EngagementRoleId == engSecAlloation[engSecAlloation.Count - 1].EngagementRoleId)
                                    {
                                        riskstatusupdation.Status = Constants.Completed;

                                    }

                                    else
                                    {
                                        int nextRoleId = getNextRole(engSec.Id, currentUser.EngagementRoleId.Value);
                                        switch (nextRoleId)
                                        {
                                            case Constants.PrimaryReviewer:
                                                riskstatusupdation.Status = Constants.PR;
                                                break;
                                            case Constants.Reviewer1:
                                                riskstatusupdation.Status = Constants.R1;
                                                break;
                                            case Constants.Reviewer2:
                                                riskstatusupdation.Status = Constants.R2;
                                                break;
                                            case Constants.Reviewer3:
                                                riskstatusupdation.Status = Constants.R3;
                                                break;
                                            case Constants.Reviewer4:
                                                riskstatusupdation.Status = Constants.R4;
                                                break;
                                            case Constants.EQCR_Reviewer1:
                                                riskstatusupdation.Status = Constants.IPEQCR1;
                                                break;
                                            case Constants.EQCR_Reviewer2:
                                                riskstatusupdation.Status = Constants.IPEQCR2;
                                                break;
                                            case Constants.Completed:
                                                riskstatusupdation.Status = Constants.Completed;
                                                break;
                                            default:
                                                riskstatusupdation.Status = Constants.NotStarted;
                                                break;

                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if (status == Constants.UIInProgress)
                    {
                        if (engDetail != null)
                        {
                            var engSec = _adatDBContext.EngagementAfSectionConfigs.Where(x => x.EngagementDetailsId == engDetail.Id && x.SectionCode == itemId).FirstOrDefault();
                            if (engSec != null)
                            {
                                var engSecAlloation = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngAfsectionConfigId == engSec.Id).OrderBy(m => m.EngagementRoleId).ToList();
                                List<int> EngRoleList = engSecAlloation.Select(x => x.EngagementRoleId.Value).ToList();
                                var currentUser = engSecAlloation.FindLast(x => x.UserId == userId);
                                if (currentUser.EngagementRoleId == Constants.Preparer && riskstatusupdation?.Status == Constants.NotStarted)
                                    riskstatusupdation.Status = Constants.IP;
                                else
                                    riskstatusupdation.Status = riskstatusupdation.Status;
                            }
                        }
                    }


                    if (itemId == Constants.ITPRItemId)
                        setOverallITPR(itemId, engCode, (int)riskstatusupdation.Status);

                    else
                    {
                        if (riskstatusupdation.Status == Constants.Completed)
                            riskstatusupdation.IsCompletedOnce = true;

                        _adatDBContext.EngagementRiskStatuses.Update(riskstatusupdation).Property(p => p.Id).IsModified = false;
                        _adatDBContext.SaveChanges();
                    }

                }

            }
            catch (Exception ex)
            {
                throw ex;//To add error logs into table
            }
            return true;
        }


        private bool setOverallITPR(string ItemID, string EngCode, int status)
        {
            var riskstatusupdation = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == EngCode && x.ItemId == ItemID && x.ItemCategory.ToLower() == Constants.Section.ToLower() && (x.RiskProcess.ToLower() == Constants.UAU.ToLower() || x.RiskProcess.ToLower() == Constants.IKFA.ToLower() || x.RiskProcess.ToLower() == Constants.RAIT.ToLower())).ToList();

            foreach (var item in riskstatusupdation)
            {
                if (status == Constants.Completed)
                    item.IsCompletedOnce = true;

                item.Status = status;

            }
            _adatDBContext.EngagementRiskStatuses.UpdateRange(riskstatusupdation);
            _adatDBContext.SaveChanges();

            return true;
        }
        private int getNextRole(int engSecId, int currentRole)
        {
            int NextRoleId = 0;
            try
            {
                var engSecAlloation = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngAfsectionConfigId == engSecId).OrderBy(m => m.EngagementRoleId).ToList();
                List<int> EngRoleList = engSecAlloation.Select(x => x.EngagementRoleId.Value).ToList();
                int index = EngRoleList.BinarySearch(currentRole);
                if (index >= 0)
                    NextRoleId = EngRoleList[index + 1];

            }
            catch (ArgumentOutOfRangeException agex)
            {
                NextRoleId = Constants.Completed;
            }
            catch (Exception ex)
            {
                throw;
            }
            return NextRoleId;
        }


        public APIResponseDTO<EngagementITRiskProcessResponseDtos> GetAllAppsbyITRiskProcess(string EngCode, string UserId, string RiskProcess)
        {
            var response = new APIResponseDTO<EngagementITRiskProcessResponseDtos>();
            var responsedto = new EngagementITRiskProcessResponseDtos();
            try
            {
                var engagementRiskStatuses = _adatDBContext.EngagementRiskStatuses
                  .FirstOrDefault(x => x.EngCode == EngCode && x.ItemId == Constants.ITPRItemId && x.ItemCategory.ToLower() == Constants.ItemCategory.ToLower() && x.RiskProcess.ToLower() == RiskProcess.ToLower());
                
                if (engagementRiskStatuses != null)
                    if (engagementRiskStatuses.Status == Constants.IP || engagementRiskStatuses.Status == Constants.IPAR)
                        responsedto.TotalStatus = Constants.IP;

                    else
                        responsedto.TotalStatus = engagementRiskStatuses.Status;

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(EngCode, Constants.ITPRItemId, Constants.ItemCategory, UserId, RiskProcess);
                responsedto.canView = riskPermissionDto.canView;
                responsedto.canEdit = riskPermissionDto.canEdit;
                responsedto.canEditReview = riskPermissionDto.canEditReview;
                responsedto.roleId = riskPermissionDto.role;
                responsedto.IsLastReviewer = riskPermissionDto.isLastReviewer;

                if (RiskProcess == Constants.UAU)
                {
                    var engagementRiskUaus = _adatDBContext.EngagementRiskUaus
                   .Where(x => x.EngCode == EngCode)
                   .ToList();
                    var engagementRiskUausbyId = engagementRiskUaus.Select(x => x.Id).ToList();
                    var result = AutoMapping.Mapper.Map<EngagementITRiskProcessResponseDtos>(responsedto);
                    result.EngagementRiskUauDto = AutoMapping.Mapper.Map<List<EngagementRiskUauResponseDto>>(engagementRiskUaus);
                    
                    foreach (var Itprelemnt in result.EngagementRiskUauDto)
                        Itprelemnt.engagementITPRDetailDtos = AutoMapping.Mapper.Map<List<EngagementItprElementDto>>(_adatDBContext.EngagementItprelements.Where(x => x.Engcode == Itprelemnt.EngCode && x.UauappId == Itprelemnt.Id).ToList());
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = result;
                }
                else if (RiskProcess == Constants.IKFA)
                {
                    var result = _adatDBContext.EngagementIkfas.Where(x => x.EngCode == EngCode).ToList();
                    var uauApps = _adatDBContext.EngagementRiskUaus.Where(x => x.EngCode == EngCode).ToList();

                    if (result != null && result.Count > 0)
                    {
                        var ikfaResponseDtoList = AutoMapping.Mapper.Map<EngagementITRiskProcessResponseDtos>(responsedto);
                        ikfaResponseDtoList.IKFAResponseList = AutoMapping.Mapper.Map<List<IKFAResponseDto>>(result);
                        var ikfaList = ikfaResponseDtoList.IKFAResponseList.Select(x => x.Id).ToList();
                        var appBusinessModule = _adatDBContext.EngagementRiskMappedApplicationToBusinesses.Where(x => ikfaList.Contains(x.Ikfaid));
                        
                        foreach (var app in ikfaResponseDtoList.IKFAResponseList)
                        {
                            app.AppDb = uauApps.Where(x => x.Id == app.UAUAppID).Select(x => x.AppDb).FirstOrDefault();
                            app.AppDbdescription = uauApps.Where(x => x.Id == app.UAUAppID).Select(x => x.AppDbdescription).FirstOrDefault();
                            app.engagementRiskMappedApplicationToBusinesses = AutoMapping.Mapper.Map<List<EngagementRiskMappedApplicationToBusinessDto>>(appBusinessModule.Where(x => x.Ikfaid == app.Id));

                        }
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                        response.Result = ikfaResponseDtoList;
                    }
                    else
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, null);
                }
                else
                {
                    var raitList = _adatDBContext.EngagementRaits.Where(x => x.EngCode == EngCode).ToList();
                    var result = AutoMapping.Mapper.Map<EngagementITRiskProcessResponseDtos>(responsedto);
                    result.EngagementRaitDtolist = AutoMapping.Mapper.Map<List<EngagementRaitDto>>(raitList);
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = result;
                }



            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<List<MasterClientBusinessProcessMapping>> GetMasterClientBusinessProcessMappings(int clientId)
        {
            var response = new APIResponseDTO<List<MasterClientBusinessProcessMapping>>();
            try
            {
                var businessProcessMappings = _adatDBContext.MasterClientBusinessProcessMappings.Where(x => x.AuditfirmClientId == clientId).ToList();

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = businessProcessMappings;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<List<MasterRiskItappModulesName>> GetMasterRiskItappModulesName(string AppId, int clientId)
        {
            var response = new APIResponseDTO<List<MasterRiskItappModulesName>>();
            try
            {
                var riskItappModulesNames = _adatDBContext.MasterRiskItappModulesNames.Where(x => x.AppId == AppId && x.AuditfirmClientId == clientId).ToList();

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = riskItappModulesNames;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }



    }
}


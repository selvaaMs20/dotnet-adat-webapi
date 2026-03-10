using ADAT.Application.APIModels;
using ADAT.Application.APIModels.UserOnboarding;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Helper;
using AutoMapper;
using Microsoft.Office.SharePoint.Tools;

namespace ADATAuditProcessApp.Mapper
{

    public static class AutoMapping
    {
        private static readonly Lazy<IMapper> Lazy = new Lazy<IMapper>(() =>
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.ShouldMapProperty = p => p.GetMethod.IsPublic || p.GetMethod.IsAssembly;
                cfg.AddProfile<MappingProfile>();
            });

            var mapper = config.CreateMapper();
            return mapper;
        });

        public static IMapper Mapper => Lazy.Value;
    }

    public class MappingProfile : Profile
    {

        public MappingProfile()
        {

            CreateMap<TandFAdminRequestDto, TandFadminRequest>()
           .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
           .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
            .ForMember(dest => dest.FirmConMailId, opt => opt.MapFrom(opt => opt.FirmConMailId))
           .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
            .ForMember(dest => dest.FirmName, opt => opt.MapFrom(opt => opt.FirmName))
           .ForMember(dest => dest.IsEmailSent, opt => opt.MapFrom(opt => opt.IsEmailSent))
             .ForMember(dest => dest.Urlid, opt => opt.MapFrom(opt => opt.Urlid))
             .ForMember(dest => dest.FirmConUserName, opt => opt.MapFrom(opt => opt.FirmConUserName))
             .ForMember(dest => dest.IsNetworkFirm, opt => opt.MapFrom(opt => opt.IsNetworkFirm))
             .ForMember(dest => dest.IsRequestSubmitted, opt => opt.MapFrom(opt => opt.IsRequestSubmitted))
               .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
               .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(opt => opt.RequestStatus))
               .ForMember(dest => dest.RequestType, opt => opt.MapFrom(opt => opt.RequestType))
                .ForMember(dest => dest.CancellationReason, opt => opt.MapFrom(opt => opt.CancellationReason))
             .ReverseMap();

            CreateMap<EmailNotificationDto, EmailNotification>()
         .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
         .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
          .ForMember(dest => dest.MailCc, opt => opt.MapFrom(opt => opt.MailCc))
         .ForMember(dest => dest.MailBcc, opt => opt.MapFrom(opt => opt.MailBcc))
         .ForMember(dest => dest.IsEmailSent, opt => opt.MapFrom(opt => opt.IsEmailSent))
           .ForMember(dest => dest.MailBody, opt => opt.MapFrom(opt => opt.MailBody))
           .ForMember(dest => dest.MailSubject, opt => opt.MapFrom(opt => opt.MailSubject))
            .ForMember(dest => dest.MailTo, opt => opt.MapFrom(opt => opt.MailTo))
           .ReverseMap();

            CreateMap<AuditFirmRequestDto, AuditFirmRequest>()
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
          .ForMember(dest => dest.AuditFirmRequestId, opt => opt.MapFrom(opt => opt.AuditFirmRequestId))
          .ForMember(dest => dest.StateId, opt => opt.MapFrom(opt => opt.StateId))
           .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
            .ForMember(dest => dest.Address1, opt => opt.MapFrom(opt => opt.Address1))
           .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
            .ForMember(dest => dest.Address2, opt => opt.MapFrom(opt => opt.Address2))
           .ForMember(dest => dest.Aqmmscore, opt => opt.MapFrom(opt => opt.Aqmmscore))
            .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(opt => opt.ZipCode))
            .ForMember(dest => dest.CityId, opt => opt.MapFrom(opt => opt.CityId))
            .ForMember(dest => dest.CountryId, opt => opt.MapFrom(opt => opt.CountryId))
            .ForMember(dest => dest.FirmName, opt => opt.MapFrom(opt => opt.FirmName))
             .ForMember(dest => dest.Service1, opt => opt.MapFrom(opt => opt.Service1))
            .ForMember(dest => dest.Service1RenewalDueDate, opt => opt.MapFrom(opt => opt.Service1RenewalDueDate))
            .ForMember(dest => dest.Service1StartDate, opt => opt.MapFrom(opt => opt.Service1StartDate))
             .ForMember(dest => dest.Service1StatusId, opt => opt.MapFrom(opt => opt.Service1StatusId))
            .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
            .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(opt => opt.LastModifiedTimeStamp))
             .ForMember(dest => dest.Service2, opt => opt.MapFrom(opt => opt.Service2))
            .ForMember(dest => dest.Service2RenewalDueDate, opt => opt.MapFrom(opt => opt.Service2RenewalDueDate))
            .ForMember(dest => dest.Service2StartDate, opt => opt.MapFrom(opt => opt.Service2StartDate))
             .ForMember(dest => dest.Service2StatusId, opt => opt.MapFrom(opt => opt.Service2StatusId))
            .ForMember(dest => dest.Service3, opt => opt.MapFrom(opt => opt.Service3))
            .ForMember(dest => dest.Service3RenewalDueDate, opt => opt.MapFrom(opt => opt.Service3RenewalDueDate))
             .ForMember(dest => dest.Service1StatusId, opt => opt.MapFrom(opt => opt.Service3StatusId))
            .ForMember(dest => dest.Service3StartDate, opt => opt.MapFrom(opt => opt.Service3StartDate))
            .ForMember(dest => dest.Admin1MobileNo, opt => opt.MapFrom(opt => opt.Admin1MobileNo))
             .ForMember(dest => dest.Admin1UserId, opt => opt.MapFrom(opt => opt.Admin1UserId))
            .ForMember(dest => dest.Admin1UserName, opt => opt.MapFrom(opt => opt.Admin1UserName))
            .ForMember(dest => dest.Admin2MobileNo, opt => opt.MapFrom(opt => opt.Admin2MobileNo))
             .ForMember(dest => dest.Admin2UserId, opt => opt.MapFrom(opt => opt.Admin2UserId))
            .ForMember(dest => dest.Admin2UserName, opt => opt.MapFrom(opt => opt.Admin2UserName))
            .ForMember(dest => dest.Admin3MobileNo, opt => opt.MapFrom(opt => opt.Admin3MobileNo))
             .ForMember(dest => dest.Admin3UserId, opt => opt.MapFrom(opt => opt.Admin3UserId))
            .ForMember(dest => dest.Admin3UserName, opt => opt.MapFrom(opt => opt.Admin3UserName))
            .ForMember(dest => dest.IsNetworkFirm, opt => opt.MapFrom(opt => opt.IsNetworkFirm))
             .ForMember(dest => dest.NetworkFirmRegistrationNumber, opt => opt.MapFrom(opt => opt.NetworkFirmRegistrationNumber))
            .ForMember(dest => dest.Admin1DesignationId, opt => opt.MapFrom(opt => opt.Admin1DesignationId))
             .ForMember(dest => dest.Admin2DesignationId, opt => opt.MapFrom(opt => opt.Admin2DesignationId))
            .ForMember(dest => dest.Admin3DesignationId, opt => opt.MapFrom(opt => opt.Admin3DesignationId))
            .ForMember(dest => dest.FirmResgistrationCertificate, opt => opt.MapFrom(opt => opt.FirmResgistrationCertificate))
             .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
            .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
            .ForMember(dest => dest.Pdfurl, opt => opt.MapFrom(opt => opt.Pdfurl))
             .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
              .ForMember(dest => dest.LastApprovalUserName, opt => opt.MapFrom(opt => opt.LastApprovalUserName))
               .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
               .ForMember(dest => dest.RequestorUserId, opt => opt.MapFrom(opt => opt.RequestorUserId))
               .ForMember(dest => dest.RequestorUserName, opt => opt.MapFrom(opt => opt.RequestorUserName))
               .ForMember(dest => dest.IsTermsAndConditionAccepted, opt => opt.MapFrom(opt => opt.IsTermsAndConditionAccepted))
               .ForMember(dest => dest.AfurlId, opt => opt.MapFrom(opt => opt.AfurlId))
            .ReverseMap();


            CreateMap<AuditFirmRequestApprovalDto, AuditFirmRequestApproval>()
         .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
          .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
           .ForMember(dest => dest.ServiceTypeComment, opt => opt.MapFrom(opt => opt.ServiceTypeComment))
          .ForMember(dest => dest.ApprovalUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId))
            .ForMember(dest => dest.ApprovalTimeStamp, opt => opt.MapFrom(opt => opt.ApprovalTimeStamp))
          .ForMember(dest => dest.FirmDetailsComment, opt => opt.MapFrom(opt => opt.FirmDetailsComment))
           .ForMember(dest => dest.InGeneralComment, opt => opt.MapFrom(opt => opt.InGeneralComment))
          .ForMember(dest => dest.RoleComment, opt => opt.MapFrom(opt => opt.RoleComment))
            .ForMember(dest => dest.AuditFirmRequestId, opt => opt.MapFrom(opt => opt.AuditFirmRequestId))
          .ForMember(dest => dest.ServiceTypeComment, opt => opt.MapFrom(opt => opt.ServiceTypeComment))
           .ForMember(dest => dest.Versions, opt => opt.MapFrom(opt => opt.Versions))
           .ForMember(dest => dest.ApprovalUserName, opt => opt.MapFrom(opt => opt.ApprovalUserName))
           .ReverseMap();

            CreateMap<AuditFirmBranchDto, AuditFirmBranch>()
         .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
          .ForMember(dest => dest.StateId, opt => opt.MapFrom(opt => opt.StateId))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
          .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(opt => opt.LastModifiedTimeStamp))
            .ForMember(dest => dest.Address1, opt => opt.MapFrom(opt => opt.Address1))
          .ForMember(dest => dest.Address2, opt => opt.MapFrom(opt => opt.Address2))
           .ForMember(dest => dest.BranchName, opt => opt.MapFrom(opt => opt.BranchName))
          .ForMember(dest => dest.BranchStatusId, opt => opt.MapFrom(opt => opt.BranchStatusId))
            .ForMember(dest => dest.CityId, opt => opt.MapFrom(opt => opt.CityId))
          .ForMember(dest => dest.CountryId, opt => opt.MapFrom(opt => opt.CountryId))
           .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
          .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
            .ForMember(dest => dest.FirmName, opt => opt.MapFrom(opt => opt.FirmName))
          .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
          .ForMember(dest => dest.AuditFirmDetailsId, opt => opt.MapFrom(opt => opt.AuditFirmDetailsId))
          .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(opt => opt.ZipCode))
           .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
           .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
          .ReverseMap();

            CreateMap<AuditFirmServiceDto, AuditFirmService>()
         .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
          .ForMember(dest => dest.MasterServiceId, opt => opt.MapFrom(opt => opt.MasterServiceId))
           .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(opt => opt.LastModifiedTimeStamp))
          .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
          .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
          .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
           .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
          .ForMember(dest => dest.ServiceRenewalDueDate, opt => opt.MapFrom(opt => opt.ServiceRenewalDueDate))
          .ForMember(dest => dest.ServiceStartDate, opt => opt.MapFrom(opt => opt.ServiceStartDate))
          .ForMember(dest => dest.MasterServiceId, opt => opt.MapFrom(opt => opt.MasterServiceId))
           .ForMember(dest => dest.ServiceStatusId, opt => opt.MapFrom(opt => opt.ServiceStatusId))
            .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
            .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
            .ReverseMap();


            CreateMap<AuditFirmDetailDto, AuditFirmDetail>()
                  .ForMember(dest => dest.StateId, opt => opt.MapFrom(opt => opt.StateId))
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
          .ForMember(dest => dest.Address2, opt => opt.MapFrom(opt => opt.Address2))
          .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
              .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
          .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
           .ForMember(dest => dest.Address1, opt => opt.MapFrom(opt => opt.Address1))
          .ForMember(dest => dest.Aqmmscore, opt => opt.MapFrom(opt => opt.Aqmmscore))
          .ForMember(dest => dest.CityId, opt => opt.MapFrom(opt => opt.CityId))
          .ForMember(dest => dest.CountryId, opt => opt.MapFrom(opt => opt.CountryId))
           .ForMember(dest => dest.FirmName, opt => opt.MapFrom(opt => opt.FirmName))
          .ForMember(dest => dest.FirmResgistrationCertificate, opt => opt.MapFrom(opt => opt.FirmResgistrationCertificate))
          .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(opt => opt.ZipCode))
           .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
            .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
            .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
            .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
            .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
                  .ForMember(dest => dest.FirmCode, opt => opt.MapFrom(opt => opt.FirmCode))
           .ReverseMap();

            CreateMap<AuditFirmDetailsReapproval, AuditFirmDetailDto>()
                  .ForMember(dest => dest.StateId, opt => opt.MapFrom(opt => opt.StateId))
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.AuditFirmDetailsId))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId))
          .ForMember(dest => dest.Address2, opt => opt.MapFrom(opt => opt.AddressLine2))
                    .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
           .ForMember(dest => dest.Address1, opt => opt.MapFrom(opt => opt.AddressLine1))
          .ForMember(dest => dest.CityId, opt => opt.MapFrom(opt => opt.CityId))
          .ForMember(dest => dest.CountryId, opt => opt.MapFrom(opt => opt.CountryId))
           .ForMember(dest => dest.FirmName, opt => opt.MapFrom(opt => opt.FirmName))
            .ForMember(dest => dest.Aqmmscore, opt => opt.MapFrom(opt => opt.AqmmScore))
          .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
          .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(opt => opt.Zipcode))
            .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.ApprovalUserName))
            .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId))
            .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.ApprovalTimeStamp))
           .ReverseMap();

            CreateMap<AuditFirmDetailsWithService, AuditFirmDetail>()
                  .ForMember(dest => dest.StateId, opt => opt.MapFrom(opt => opt.StateId))
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
          .ForMember(dest => dest.Address2, opt => opt.MapFrom(opt => opt.Address2))
          .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
              .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
          .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
           .ForMember(dest => dest.Address1, opt => opt.MapFrom(opt => opt.Address1))
          .ForMember(dest => dest.Aqmmscore, opt => opt.MapFrom(opt => opt.Aqmmscore))
          .ForMember(dest => dest.CityId, opt => opt.MapFrom(opt => opt.CityId))
          .ForMember(dest => dest.CountryId, opt => opt.MapFrom(opt => opt.CountryId))
           .ForMember(dest => dest.FirmName, opt => opt.MapFrom(opt => opt.FirmName))
          .ForMember(dest => dest.FirmResgistrationCertificate, opt => opt.MapFrom(opt => opt.FirmResgistrationCertificate))
          .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(opt => opt.ZipCode))
           .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
            .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
            .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
            .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
           .ReverseMap();

            CreateMap<AuditFirmDetailDtoWithServices, AuditFirmDetail>()
                  .ForMember(dest => dest.StateId, opt => opt.MapFrom(opt => opt.StateId))
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
          .ForMember(dest => dest.Address2, opt => opt.MapFrom(opt => opt.Address2))
          .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
              .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
          .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
           .ForMember(dest => dest.Address1, opt => opt.MapFrom(opt => opt.Address1))
          .ForMember(dest => dest.Aqmmscore, opt => opt.MapFrom(opt => opt.Aqmmscore))
          .ForMember(dest => dest.CityId, opt => opt.MapFrom(opt => opt.CityId))
          .ForMember(dest => dest.CountryId, opt => opt.MapFrom(opt => opt.CountryId))
           .ForMember(dest => dest.FirmName, opt => opt.MapFrom(opt => opt.FirmName))
          .ForMember(dest => dest.FirmResgistrationCertificate, opt => opt.MapFrom(opt => opt.FirmResgistrationCertificate))
          .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
          .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
          .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(opt => opt.ZipCode))
           .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
            .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
            .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
            .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
           .ReverseMap();

            CreateMap<AuditFirmDetailsByRegNumberResponse, AuditFirmDetail>()
                  .ForMember(dest => dest.StateId, opt => opt.MapFrom(opt => opt.StateId))
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
          .ForMember(dest => dest.Address2, opt => opt.MapFrom(opt => opt.Address2))
          .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
              .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
          .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
           .ForMember(dest => dest.Address1, opt => opt.MapFrom(opt => opt.Address1))
          .ForMember(dest => dest.Aqmmscore, opt => opt.MapFrom(opt => opt.Aqmmscore))
          .ForMember(dest => dest.CityId, opt => opt.MapFrom(opt => opt.CityId))
          .ForMember(dest => dest.CountryId, opt => opt.MapFrom(opt => opt.CountryId))
           .ForMember(dest => dest.FirmName, opt => opt.MapFrom(opt => opt.FirmName))
          .ForMember(dest => dest.FirmResgistrationCertificate, opt => opt.MapFrom(opt => opt.FirmResgistrationCertificate))
          .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
          .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
          .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(opt => opt.ZipCode))
           .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
            .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
            .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
            .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
           .ReverseMap();


            CreateMap<AuditFirmRequestApprovalDto, AuditFirmRequestApproval>()
                 .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
         .ForMember(dest => dest.ApprovalUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId))
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
         .ForMember(dest => dest.ServiceTypeComment, opt => opt.MapFrom(opt => opt.ServiceTypeComment))
             .ForMember(dest => dest.FirmDetailsComment, opt => opt.MapFrom(opt => opt.FirmDetailsComment))
         .ForMember(dest => dest.Versions, opt => opt.MapFrom(opt => opt.Versions))
          .ForMember(dest => dest.AuditFirmRequestId, opt => opt.MapFrom(opt => opt.AuditFirmRequestId))
          .ForMember(dest => dest.RoleComment, opt => opt.MapFrom(opt => opt.RoleComment))
         .ForMember(dest => dest.InGeneralComment, opt => opt.MapFrom(opt => opt.InGeneralComment))
          .ForMember(dest => dest.ApprovalTimeStamp, opt => opt.MapFrom(opt => opt.ApprovalTimeStamp))
          .ForMember(dest => dest.ApprovalUserName, opt => opt.MapFrom(opt => opt.ApprovalUserName))
           .ForMember(dest => dest.IsSubmitted, opt => opt.MapFrom(opt => opt.IsSubmitted))
            .ForMember(dest => dest.CommentStatus, opt => opt.MapFrom(opt => opt.CommentStatus))
             .ForMember(dest => dest.IsApprover, opt => opt.MapFrom(opt => opt.IsApprover))
          .ReverseMap();

            CreateMap<AuditFirmRequest, AuditFirmDetail>()
                 .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
         .ForMember(dest => dest.StateId, opt => opt.MapFrom(opt => opt.StateId))
          .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
         .ForMember(dest => dest.Address1, opt => opt.MapFrom(opt => opt.Address1))
         .ForMember(dest => dest.Address2, opt => opt.MapFrom(opt => opt.Address2))
             .ForMember(dest => dest.Aqmmscore, opt => opt.MapFrom(opt => opt.Aqmmscore))
         .ForMember(dest => dest.CityId, opt => opt.MapFrom(opt => opt.CityId))
          .ForMember(dest => dest.CountryId, opt => opt.MapFrom(opt => opt.CountryId))
          .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
         .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
         .ForMember(dest => dest.FirmName, opt => opt.MapFrom(opt => opt.FirmName))
          .ForMember(dest => dest.FirmResgistrationCertificate, opt => opt.MapFrom(opt => opt.FirmResgistrationCertificate))
          .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(opt => opt.LastModifiedTimeStamp))
          .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
          .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(opt => opt.ZipCode))
          .ForMember(dest => dest.IsNetworkFirm, opt => opt.MapFrom(opt => opt.IsNetworkFirm))
          .ForMember(dest => dest.NetworkFirmRegistrationNumber, opt => opt.MapFrom(opt => opt.NetworkFirmRegistrationNumber))
           .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
            .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
            .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
            .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
            .ForMember(dest => dest.FirmCode, opt => opt.MapFrom(opt => opt.AuditFirmRequestId))
          .ReverseMap();

            CreateMap<AuditFirmRequest, AuditFirmService>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
        .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
        .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
         .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
          .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
            .AfterMap((src, dest) =>
            {
                dest.LastModifiedTimeStamp = DateTime.UtcNow;
                dest.CreatedTimeStamp = DateTime.UtcNow;

            });

            CreateMap<AuditFirmRequest, UserDetail>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
           //.ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
           //.ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
           // .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
           // .ForMember(dest => dest.IsNetworkFirmRegNumber, opt => opt.MapFrom(opt => opt.IsNetworkFirm))
           //  .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
           //  .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
           .AfterMap((src, dest) =>
           {
               // dest.LastModifiedTimeStamp = DateTime.UtcNow;
               //RECHECK
               // dest.UserStatusId = 1;
               //dest.UserTypeId = 1;
               //dest.CreatedTimeStamp = DateTime.UtcNow;
               //dest.ApprovalStatusId = 1;
           }
           );





            CreateMap<UserPersonaMenuMappingDto, UserPersonaMenuMapping>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
         .ForMember(dest => dest.PrivilegeId, opt => opt.MapFrom(opt => opt.PrivilegeId))
          .ForMember(dest => dest.TopNavigationMenuId, opt => opt.MapFrom(opt => opt.TopNavigationMenuId))
          .ForMember(dest => dest.TopNavigationSubMenuId, opt => opt.MapFrom(opt => opt.TopNavigationSubMenuId))
       .ReverseMap();

            CreateMap<MasterCityDto, MasterCity>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
         .ForMember(dest => dest.StateId, opt => opt.MapFrom(opt => opt.StateId))
          .ForMember(dest => dest.CityName, opt => opt.MapFrom(opt => opt.CityName))
       .ReverseMap();

            CreateMap<MasterUserApprovalStatusDto, MasterUserApprovalStatus>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
         .ForMember(dest => dest.Status, opt => opt.MapFrom(opt => opt.Status))
       .ReverseMap();

            CreateMap<MasterCountryDto, MasterCountry>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
       .ForMember(dest => dest.CountryName, opt => opt.MapFrom(opt => opt.CountryName))
     .ReverseMap();

            CreateMap<MasterStateDto, MasterState>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
       .ForMember(dest => dest.StateName, opt => opt.MapFrom(opt => opt.StateName))
        .ForMember(dest => dest.CountryId, opt => opt.MapFrom(opt => opt.CountryId))
     .ReverseMap();

            CreateMap<ErrorLogsDto, ADATAuditProcessApp.ErrorLogModels.ErrorLog>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
      .ForMember(dest => dest.ErrorMessage, opt => opt.MapFrom(opt => opt.ErrorMessage))
       .ForMember(dest => dest.LogTime, opt => opt.MapFrom(opt => opt.LogTime))
       .ForMember(dest => dest.StackTrace, opt => opt.MapFrom(opt => opt.StackTrace))
       .ForMember(dest => dest.LogTraceId, opt => opt.MapFrom(opt => opt.LogTraceId))
    .ReverseMap();

            CreateMap<TopNavigationMenuItemDto, TopNavigationMenuItem>()
           .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
     .ForMember(dest => dest.UrlLink, opt => opt.MapFrom(opt => opt.UrlLink))
      .ForMember(dest => dest.Title, opt => opt.MapFrom(opt => opt.Title))
       .ForMember(dest => dest.Icon, opt => opt.MapFrom(opt => opt.Icon))
   .ReverseMap();

            CreateMap<TopNavigationSubMenuItemDto, TopNavigationSubMenuItem>()
           .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
     .ForMember(dest => dest.UrlLink, opt => opt.MapFrom(opt => opt.UrlLink))
      .ForMember(dest => dest.Title, opt => opt.MapFrom(opt => opt.Title))
       .ForMember(dest => dest.Icon, opt => opt.MapFrom(opt => opt.Icon))
   .ReverseMap();

            CreateMap<WorkListDto, WorkList>()
         .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
   .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
    .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
     .ForMember(dest => dest.ApprovalStatusId, opt => opt.MapFrom(opt => opt.ApprovalStatusId))
   .ForMember(dest => dest.ApprovalTimeStamp, opt => opt.MapFrom(opt => opt.ApprovalTimeStamp))
    .ForMember(dest => dest.ApprovalUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId))
     .ForMember(dest => dest.Comments, opt => opt.MapFrom(opt => opt.Comments))
     .ForMember(dest => dest.OnBoardingId, opt => opt.MapFrom(opt => opt.OnBoardingId))
   .ForMember(dest => dest.OnBoardingTypeId, opt => opt.MapFrom(opt => opt.OnBoardingTypeId))
    .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
     .ForMember(dest => dest.ApprovalUserName, opt => opt.MapFrom(opt => opt.ApprovalUserName))
 .ReverseMap();


            CreateMap<UserPrivilegesDto, UserPrivilege>()
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
          .ForMember(dest => dest.UserId, opt => opt.MapFrom(opt => opt.UserId))
          .ForMember(dest => dest.PrivilegeId, opt => opt.MapFrom(opt => opt.PrivilegeId))
          .ForMember(des => des.UserStatusId, opt => opt.MapFrom(opt => opt.Status))
          .ReverseMap();

            CreateMap<MasterServiceDto, MasterService>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
      .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(opt => opt.ServiceName))
       .ForMember(dest => dest.Description, opt => opt.MapFrom(opt => opt.Description))
        .ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(opt => opt.DisplayOrder))
    .ReverseMap();

            CreateMap<MasterServiceStatusDto, MasterServiceStatus>()
           .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
     .ForMember(dest => dest.StatusName, opt => opt.MapFrom(opt => opt.StatusName))
     .ForMember(dest => dest.Description, opt => opt.MapFrom(opt => opt.Description))
   .ReverseMap();

            CreateMap<MasterBrancheStatusDto, MasterBranchStatus>()
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
    .ForMember(dest => dest.StatusName, opt => opt.MapFrom(opt => opt.StatusName))
  .ReverseMap();

            CreateMap<MasterDesignationDto, MasterDesignation>()
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
    .ForMember(dest => dest.Designation, opt => opt.MapFrom(opt => opt.Designation))
  .ReverseMap();

            CreateMap<MasterPrivilegeDto, MasterPrivilege>()
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
    .ForMember(dest => dest.Adatprivileges, opt => opt.MapFrom(opt => opt.Adatprivileges))
  .ReverseMap();

            CreateMap<MasterUserStatusDto, MasterUserStatus>()
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
    .ForMember(dest => dest.Status, opt => opt.MapFrom(opt => opt.Status))
  .ReverseMap();

            CreateMap<MasterUserTypeDto, MasterUserType>()
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
    .ForMember(dest => dest.Type, opt => opt.MapFrom(opt => opt.Type))
  .ReverseMap();

            CreateMap<MasterEngagementRoleDto, MasterEngagementRole>()
         .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
   .ForMember(dest => dest.RoleName, opt => opt.MapFrom(opt => opt.RoleName))
 .ReverseMap();

            CreateMap<MasterEngagementCategoryDto, MasterEngagementCategory>()
         .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
   .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(opt => opt.CategoryName))
 .ReverseMap();

            CreateMap<MasterLegalStatusDto, MasterLegalStatus>()
         .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
   .ForMember(dest => dest.StatusName, opt => opt.MapFrom(opt => opt.StatusName))
 .ReverseMap();

            CreateMap<MasterQueryDto, MasterQuery>()
        .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
  .ForMember(dest => dest.QueryCategoryId, opt => opt.MapFrom(opt => opt.QueryCategoryId))
  .ForMember(dest => dest.QueryId, opt => opt.MapFrom(opt => opt.QueryId))
  .ForMember(dest => dest.QueryDescription, opt => opt.MapFrom(opt => opt.QueryDescription))
.ReverseMap();

            CreateMap<EmailNotificationDto, EmailNotification>()
         .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
   .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
   .ForMember(dest => dest.IsEmailSent, opt => opt.MapFrom(opt => opt.IsEmailSent))
   .ForMember(dest => dest.MailSubject, opt => opt.MapFrom(opt => opt.MailSubject))
   .ForMember(dest => dest.MailBcc, opt => opt.MapFrom(opt => opt.MailBcc))
   .ForMember(dest => dest.MailTo, opt => opt.MapFrom(opt => opt.MailTo))
    .ForMember(dest => dest.MailCc, opt => opt.MapFrom(opt => opt.MailCc))
       .ForMember(dest => dest.MailBody, opt => opt.MapFrom(opt => opt.MailBody))
 .ReverseMap();

            CreateMap<EmailTemplate, EmailTemplateDto>()
        .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
  .ForMember(dest => dest.TemplateCode, opt => opt.MapFrom(opt => opt.TemplateCode))
  .ForMember(dest => dest.MailSubjectTemplate, opt => opt.MapFrom(opt => opt.MailSubjectTemplate))
  .ForMember(dest => dest.MailBodyTemplate, opt => opt.MapFrom(opt => opt.MailBodyTemplate))
  .ForMember(dest => dest.TemplateName, opt => opt.MapFrom(opt => opt.TemplateName))
  .ForMember(dest => dest.IsActivated, opt => opt.MapFrom(opt => opt.IsActivated))
.ReverseMap();


            CreateMap<UserDetailDto, UserDetail>()
          .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
    .ForMember(dest => dest.UserMailId, opt => opt.MapFrom(opt => opt.UserMailId))
    .ForMember(dest => dest.UserMailId, opt => opt.MapFrom(opt => opt.UserMailId))
     .AfterMap((dest, src) =>
     {
         dest.FormattedCreatedTimeStamp = Common.ConvertDateToString(dest.CreatedTimeStamp);

     })
     .ReverseMap();

            CreateMap<NetworkFirmRequestApprovalDto, NetworkFirmApproval>()
        .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
         .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
         .ForMember(dest => dest.ApprovalUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId))
           .ForMember(dest => dest.ApprovalTimeStamp, opt => opt.MapFrom(opt => opt.ApprovalTimeStamp))
         .ForMember(dest => dest.NetworkFirmRequestId, opt => opt.MapFrom(opt => opt.NetworkFirmRequestId))
          .ForMember(dest => dest.Versions, opt => opt.MapFrom(opt => opt.Versions))
         .ForMember(dest => dest.Remarks, opt => opt.MapFrom(opt => opt.Remarks))
           .ForMember(dest => dest.CancelationReasonId, opt => opt.MapFrom(opt => opt.CancelationReasonId))
           .ForMember(dest => dest.ApprovalUserName, opt => opt.MapFrom(opt => opt.ApprovalUserName))
          .ReverseMap();

            CreateMap<NetworkFirmRequestDto, NetworkFirmRequest>()
        .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
        .ForMember(dest => dest.NetworkFirmRequestId, opt => opt.MapFrom(opt => opt.NetworkFirmRequestId))
         .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
         .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
           .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
           .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(opt => opt.LastModifiedTimeStamp))
         .ForMember(dest => dest.NetworkFirmName, opt => opt.MapFrom(opt => opt.NetworkFirmName))
           .ForMember(dest => dest.NetworkFirmRegistrationNumber, opt => opt.MapFrom(opt => opt.NetworkFirmRegistrationNumber))
           .ForMember(dest => dest.NetworkFirmRegistrationCertificate, opt => opt.MapFrom(opt => opt.NetworkFirmRegistrationCertificate))
        .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
         .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
          .ForMember(dest => dest.AuditFirmMembershipStatus, opt => opt.MapFrom(opt => opt.AuditFirmMembershipStatus))
         .ForMember(dest => dest.DateOfcessation, opt => opt.MapFrom(opt => opt.DateOfcessation))
         .ForMember(dest => dest.Pdfurl, opt => opt.MapFrom(opt => opt.Pdfurl))
          .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
          .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
           .ForMember(dest => dest.LastApprovalUserName, opt => opt.MapFrom(opt => opt.LastApprovalUserName))
           .ForMember(dest => dest.RequestorUserId, opt => opt.MapFrom(opt => opt.RequestorUserId))
           .ForMember(dest => dest.RequestorUserName, opt => opt.MapFrom(opt => opt.RequestorUserName))
           .ForMember(dest => dest.AfurlId, opt => opt.MapFrom(opt => opt.AfurlId))
          .ReverseMap();

            CreateMap<NetworkFirmRequestDtoWithUserDetails, NetworkFirmRequest>()
        .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
        .ForMember(dest => dest.NetworkFirmRequestId, opt => opt.MapFrom(opt => opt.NetworkFirmRequestId))
         .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
         .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
           .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
           .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(opt => opt.LastModifiedTimeStamp))
         .ForMember(dest => dest.NetworkFirmName, opt => opt.MapFrom(opt => opt.NetworkFirmName))
           .ForMember(dest => dest.NetworkFirmRegistrationNumber, opt => opt.MapFrom(opt => opt.NetworkFirmRegistrationNumber))
           .ForMember(dest => dest.NetworkFirmRegistrationCertificate, opt => opt.MapFrom(opt => opt.NetworkFirmRegistrationCertificate))
        .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
         .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
          .ForMember(dest => dest.AuditFirmMembershipStatus, opt => opt.MapFrom(opt => opt.AuditFirmMembershipStatus))
         .ForMember(dest => dest.DateOfcessation, opt => opt.MapFrom(opt => opt.DateOfcessation))
         .ForMember(dest => dest.Pdfurl, opt => opt.MapFrom(opt => opt.Pdfurl))
          .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
           .ForMember(dest => dest.LastApprovalUserName, opt => opt.MapFrom(opt => opt.LastApprovalUserName))
           .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
           .ForMember(dest => dest.AfurlId, opt => opt.MapFrom(opt => opt.AFUrlId))
           .ReverseMap();


            CreateMap<AuditUserTrialInfoDto, AuditUserTrailInfo>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
         .ForMember(dest => dest.UserId, opt => opt.MapFrom(opt => opt.UserId))
         .ForMember(dest => dest.AuditUserOnboardingId, opt => opt.MapFrom(opt => opt.AuditUserOnboardingId))
           .ForMember(dest => dest.AfterSnapshot, opt => opt.MapFrom(opt => opt.AfterSnapshot))
           .ForMember(dest => dest.BeforeSnapshot, opt => opt.MapFrom(opt => opt.BeforeSnapshot))
           .ForMember(dest => dest.TimeStamp, opt => opt.MapFrom(opt => opt.TimeStamp))
           .ForMember(dest => dest.UserName, opt => opt.MapFrom(opt => opt.UserName))
           .ReverseMap();

            CreateMap<AuditFirmTrialInfoDto, AuditFirmTrialInfo>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
        .ForMember(dest => dest.UserId, opt => opt.MapFrom(opt => opt.UserId))
        .ForMember(dest => dest.AuditFirmOnboardingId, opt => opt.MapFrom(opt => opt.AuditFirmOnboardingId))
          .ForMember(dest => dest.AfterSnapshot, opt => opt.MapFrom(opt => opt.AfterSnapshot))
          .ForMember(dest => dest.BeforeSnapshot, opt => opt.MapFrom(opt => opt.BeforeSnapshot))
          .ForMember(dest => dest.TimeStamp, opt => opt.MapFrom(opt => opt.TimeStamp))
           .ForMember(dest => dest.UserName, opt => opt.MapFrom(opt => opt.UserName))
          .ReverseMap();

            CreateMap<AuditClientTrialInfoDto, AuditClientTrialInfo>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
        .ForMember(dest => dest.UserId, opt => opt.MapFrom(opt => opt.UserId))
        .ForMember(dest => dest.AuditClientOnboardingId, opt => opt.MapFrom(opt => opt.AuditClientOnboardingId))
          .ForMember(dest => dest.AfterSnapshot, opt => opt.MapFrom(opt => opt.AfterSnapshot))
          .ForMember(dest => dest.BeforeSnapshot, opt => opt.MapFrom(opt => opt.BeforeSnapshot))
          .ForMember(dest => dest.TimeStamp, opt => opt.MapFrom(opt => opt.TimeStamp))
          .ForMember(dest => dest.UserName, opt => opt.MapFrom(opt => opt.UserName))
          .ReverseMap();

            CreateMap<NetworkFirmTrialInfoDto, NetworkFirmTrialInfo>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
       .ForMember(dest => dest.UserId, opt => opt.MapFrom(opt => opt.UserId))
       .ForMember(dest => dest.NetworkFirmOnboardingId, opt => opt.MapFrom(opt => opt.NetworkFirmOnboardingId))
         .ForMember(dest => dest.AfterSnapshot, opt => opt.MapFrom(opt => opt.AfterSnapshot))
         .ForMember(dest => dest.BeforeSnapshot, opt => opt.MapFrom(opt => opt.BeforeSnapshot))
         .ForMember(dest => dest.TimeStamp, opt => opt.MapFrom(opt => opt.TimeStamp))
         .ForMember(dest => dest.UserName, opt => opt.MapFrom(opt => opt.UserName))
         .ReverseMap();

            CreateMap<MasterClientApprovalStatusDto, MasterClientApprovalStatus>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
      .ForMember(dest => dest.Status, opt => opt.MapFrom(opt => opt.Status))
        .ReverseMap();

            CreateMap<AuditFirmClientDetailDto, AuditFirmClientDetail>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
              .ForMember(dest => dest.AfclientUpdateUrlId, opt => opt.MapFrom(opt => opt.AfclientUpdateUrlId))
       .ForMember(dest => dest.AddressLine1, opt => opt.MapFrom(opt => opt.AddressLine1))
       .ForMember(dest => dest.AddressLine2, opt => opt.MapFrom(opt => opt.AddressLine2))
         .ForMember(dest => dest.AppointmentCessationFyendForCurrentAppointment, opt => opt.MapFrom(opt => opt.AppointmentCessationFyendForCurrentAppointment))
         .ForMember(dest => dest.ApprovalPartnerId, opt => opt.MapFrom(opt => opt.ApprovalPartnerId))
         .ForMember(dest => dest.ApprovalStatusId, opt => opt.MapFrom(opt => opt.ApprovalStatusId))
         .ForMember(dest => dest.CityId, opt => opt.MapFrom(opt => opt.CityId))
       .ForMember(dest => dest.ClientAppoinmentStatus, opt => opt.MapFrom(opt => opt.ClientAppoinmentStatus))
       .ForMember(dest => dest.StateId, opt => opt.MapFrom(opt => opt.StateId))
         .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
         .ForMember(dest => dest.ListedTypeId, opt => opt.MapFrom(opt => opt.ListedTypeId))
         .ForMember(dest => dest.Pan, opt => opt.MapFrom(opt => opt.Pan))
         .ForMember(dest => dest.PrimaryIndustryOfClientId, opt => opt.MapFrom(opt => opt.PrimaryIndustryOfClientId))
       .ForMember(dest => dest.QualityOrRiskLeaderId, opt => opt.MapFrom(opt => opt.QualityOrRiskLeaderId))
       .ForMember(dest => dest.ClientCode, opt => opt.MapFrom(opt => opt.ClientCode))
         .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(opt => opt.ZipCode))
         .ForMember(dest => dest.ResignationRemarks, opt => opt.MapFrom(opt => opt.ResignationRemarks))
         .ForMember(dest => dest.Remarks, opt => opt.MapFrom(opt => opt.Remarks))
         .ForMember(dest => dest.QualityOrRiskLeaderId, opt => opt.MapFrom(opt => opt.QualityOrRiskLeaderId))
       .ForMember(dest => dest.PrimaryIndustryOfClientId, opt => opt.MapFrom(opt => opt.PrimaryIndustryOfClientId))
       .ForMember(dest => dest.ClientOrganizationName, opt => opt.MapFrom(opt => opt.ClientOrganizationName))
         .ForMember(dest => dest.ClientRegistrationNumber, opt => opt.MapFrom(opt => opt.ClientRegistrationNumber))
         .ForMember(dest => dest.ClientRiskClassification, opt => opt.MapFrom(opt => opt.ClientRiskClassification))
         .ForMember(dest => dest.ClientVersionNo, opt => opt.MapFrom(opt => opt.ClientVersionNo))
       .ForMember(dest => dest.CompanyTypeId, opt => opt.MapFrom(opt => opt.CompanyTypeId))
       .ForMember(dest => dest.IsNewlyIncorporatedCompany, opt => opt.MapFrom(opt => opt.IsNewlyIncorporatedCompany))
         .ForMember(dest => dest.ConcurringPartnerId, opt => opt.MapFrom(opt => opt.ConcurringPartnerId))
         .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
         .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
         .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
       .ForMember(dest => dest.FirstFullFinancialYearEndOfAppointment, opt => opt.MapFrom(opt => opt.FirstFullFinancialYearEndOfAppointment))
       .ForMember(dest => dest.Gstn, opt => opt.MapFrom(opt => opt.Gstn))
         .ForMember(dest => dest.IncorporatedFinancialYearEnd, opt => opt.MapFrom(opt => opt.IncorporatedFinancialYearEnd))
         .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
         .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
         .ForMember(dest => dest.CountryId, opt => opt.MapFrom(opt => opt.CountryId))
       .ForMember(dest => dest.ClientStatusId, opt => opt.MapFrom(opt => opt.ClientStatusId))
        .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
        .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
        .ForMember(dest => dest.LastApprovalUserName, opt => opt.MapFrom(opt => opt.LastApprovalUserName))
         .ReverseMap();

            CreateMap<AuditFirmClientDetailsSecondaryIndustriesDto, AuditFirmClientDetailsSecondaryIndustry>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
       .ForMember(dest => dest.ClientVersionNo, opt => opt.MapFrom(opt => opt.ClientVersionNo))
       .ForMember(dest => dest.ClientCode, opt => opt.MapFrom(opt => opt.ClientCode))
         .ForMember(dest => dest.SecIndustryId, opt => opt.MapFrom(opt => opt.SecIndustryId))
         .ForMember(dest => dest.AuditFirmClientDetailsId, opt => opt.MapFrom(opt => opt.AuditFirmClientDetailsId))
         .ReverseMap();

            CreateMap<MasterClientAppointmentStatusDto, MasterClientAppointmentStatus>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
       .ForMember(dest => dest.Name, opt => opt.MapFrom(opt => opt.Name))
       .ReverseMap();



            CreateMap<MemberAuditFirmDetailDto, MemberAuditFirmDetail>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
       .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(opt => opt.LastModifiedTimeStamp))
       .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
         .ForMember(dest => dest.MemberFirmCertificate, opt => opt.MapFrom(opt => opt.MemberFirmCertificate))
         .ForMember(dest => dest.MemberFirmName, opt => opt.MapFrom(opt => opt.MemberFirmName))
         .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
         .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
         .ForMember(dest => dest.DateOfCessation, opt => opt.MapFrom(opt => opt.DateOfCessation))
          .ForMember(dest => dest.NetworkFirmRegistrationNumber, opt => opt.MapFrom(opt => opt.NetworkFirmRegistrationNumber))
           .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
            .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(opt => opt.LastModifiedUserName))
         .ReverseMap();

            CreateMap<UserDesignationPrivilegeMappingDto, UserDesignationPrivilegeMapping>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
       .ForMember(dest => dest.PrivilegeId, opt => opt.MapFrom(opt => opt.PrivilegeId))
       .ForMember(dest => dest.DesignationId, opt => opt.MapFrom(opt => opt.DesignationId))
        .ReverseMap();

            CreateMap<UserRequestDto, UserRequest>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
              .ForMember(dest => dest.ChildRequestId, opt => opt.MapFrom(opt => opt.ChildRequestId))
       .ForMember(dest => dest.PrivilegeId, opt => opt.MapFrom(opt => opt.PrivilegeId))
       .ForMember(dest => dest.DesignationId, opt => opt.MapFrom(opt => opt.DesignationId))
       .ForMember(dest => dest.UserTypeId, opt => opt.MapFrom(opt => opt.UserTypeId))
       .ForMember(dest => dest.UserName, opt => opt.MapFrom(opt => opt.UserName))
       .ForMember(dest => dest.UserMailId, opt => opt.MapFrom(opt => opt.UserMailId))
       .ForMember(dest => dest.PhoneNo, opt => opt.MapFrom(opt => opt.PhoneNo))
       .ForMember(dest => dest.UserStatusId, opt => opt.MapFrom(opt => opt.UserStatusId))
       .ForMember(dest => dest.FirmDetailsId, opt => opt.MapFrom(opt => opt.FirmDetailsId))
       .ForMember(dest => dest.ApprovalStatusId, opt => opt.MapFrom(opt => opt.ApprovalStatusId))
       .ForMember(dest => dest.ApproverId, opt => opt.MapFrom(opt => opt.ApproverId))
       .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
       .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
       .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
       .ForMember(dest => dest.LastModifieduserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
       .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(opt => opt.LastModifiedTimeStamp))
       .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
       .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
       .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
       .ForMember(dest => dest.ApproverName, opt => opt.MapFrom(opt => opt.ApproverName))
       .ForMember(dest => dest.UserInitials, opt => opt.MapFrom(opt => opt.UserInitials))
       .ForMember(dest => dest.Privilege, opt => opt.MapFrom(opt => opt.Privilege))
       .ForMember(dest => dest.Designation, opt => opt.MapFrom(opt => opt.Designation))
       .ForMember(dest => dest.UserType, opt => opt.MapFrom(opt => opt.UserType))
        .ReverseMap();

            CreateMap<UserDetail, UserRequest>()
       .ForMember(dest => dest.UserMailId, opt => opt.MapFrom(opt => opt.UserMailId))
     .ReverseMap();

            CreateMap<UserRequestApproval, UserRequest>()
           .ForMember(dest => dest.ChildRequestId, opt => opt.MapFrom(opt => opt.ChildRequestId))
           .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId))
           .ReverseMap();


            //TODO
            CreateMap<UserRequest, ExternalUserAzureAdcreation>()
           .ForMember(dest => dest.UserName, opt => opt.MapFrom(opt => opt.UserName))
           .ForMember(dest => dest.UserMailId, opt => opt.MapFrom(opt => opt.UserMailId))
           .AfterMap((src, dest) =>
           {
               dest.AzureAdstatus = "INACTIVE";

           })
           .ReverseMap();

            CreateMap<UserRequestWorkListDto, UserRequestWorkList>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
            .ForMember(dest => dest.TotalEntries, opt => opt.MapFrom(opt => opt.TotalEntries))
            .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
            .ForMember(dest => dest.CreateUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
            .ForMember(dest => dest.RequestType, opt => opt.MapFrom(opt => opt.RequestType))
            .ForMember(dest => dest.RequestId, opt => opt.MapFrom(opt => opt.RequestId))
            .ForMember(dest => dest.RequestAssignedTo, opt => opt.MapFrom(opt => opt.RequestAssignedTo))
            .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
            .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
            .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(opt => opt.LastModifiedTimeStamp))
            .ForMember(dest => dest.ApprovalStatusId, opt => opt.MapFrom(opt => opt.ApprovalStatusId))
            .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(opt => opt.CreatedUserName))
            .ForMember(dest => dest.RequestAssignedToNames, opt => opt.MapFrom(opt => opt.RequestAssignedToNames))
            .ReverseMap();


            CreateMap<UserRequestApprovalDto, UserRequestApproval>()
          .ForMember(dest => dest.ChildRequestId, opt => opt.MapFrom(opt => opt.ChildRequestId))
            .ForMember(dest => dest.ApprovalUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId))
            .ForMember(dest => dest.Comment, opt => opt.MapFrom(opt => opt.Comments))
            .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
            .ForMember(dest => dest.ApprovalUserName, opt => opt.MapFrom(opt => opt.ApprovalUserName))
            .ReverseMap();

            CreateMap<UserRequestApprovalDto, UserRequest>()
          .ForMember(dest => dest.ApprovalStatusId, opt => opt.MapFrom(opt => opt.StatusId))
            .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId)).ReverseMap();

            CreateMap<UserRequest, UserRequestApproval>()
          .ForMember(dest => dest.ApprovalUserId, opt => opt.MapFrom(opt => opt.ApproverId))
            .ForMember(dest => dest.ChildRequestId, opt => opt.MapFrom(opt => opt.ChildRequestId)).ReverseMap();

            CreateMap<UpdateUserRequestBulkDto, UserRequest>()
                  .ForMember(dest => dest.UserName, opt => opt.MapFrom(opt => opt.UserName))
                  .ForMember(dest => dest.UserMailId, opt => opt.MapFrom(opt => opt.UserMailId))
           .ForMember(dest => dest.PhoneNo, opt => opt.MapFrom(opt => opt.PhoneNo))
           .ForMember(dest => dest.UserTypeId, opt => opt.MapFrom(opt => opt.UserTypeId))
           .ForMember(dest => dest.PrivilegeId, opt => opt.MapFrom(opt => opt.PrivilegeId))
           .ForMember(dest => dest.DesignationId, opt => opt.MapFrom(opt => opt.DesignationId))
           .ForMember(dest => dest.LastModifieduserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
           .ForMember(dest => dest.FirmDetailsId, opt => opt.MapFrom(opt => opt.FirmDetailsId))
           .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(opt => opt.FirmRegistrationNumber))
            .ReverseMap();

            CreateMap<UserRequest, UserRequestExcel>()
                 .ForMember(dest => dest.userName, opt => opt.MapFrom(opt => opt.UserName))
                 .ForMember(dest => dest.userMailId, opt => opt.MapFrom(opt => opt.UserMailId))
          .ForMember(dest => dest.phoneNo, opt => opt.MapFrom(opt => opt.PhoneNo))
          .ForMember(dest => dest.userTypeId, opt => opt.MapFrom(opt => opt.UserTypeId))
          .ForMember(dest => dest.privilegeId, opt => opt.MapFrom(opt => opt.PrivilegeId))
          .ForMember(dest => dest.designationId, opt => opt.MapFrom(opt => opt.DesignationId))
           .ReverseMap();

            CreateMap<AuditFirmClientDetailsApprovalDto, AuditFirmClientDetailsApproval>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
                .ForMember(dest => dest.StatusId, opt => opt.MapFrom(opt => opt.StatusId))
         .ForMember(dest => dest.ApprovalUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId))
         .ForMember(dest => dest.AuditFirmClientDetailsId, opt => opt.MapFrom(opt => opt.AuditFirmClientDetailsId))
         .ForMember(dest => dest.ApprovalTimeStamp, opt => opt.MapFrom(opt => opt.ApprovalTimeStamp))
         .ForMember(dest => dest.Level, opt => opt.MapFrom(opt => opt.Level))
         .ForMember(dest => dest.Versions, opt => opt.MapFrom(opt => opt.Versions))
         .ForMember(dest => dest.Comment, opt => opt.MapFrom(opt => opt.Comment))
          .ReverseMap();

            CreateMap<EngagementDetailsWorklistDto, EngagementDetailsWorklist>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
               .ForMember(dest => dest.EngagementDetailsId, opt => opt.MapFrom(opt => opt.EngagementDetailsId))
        .ForMember(dest => dest.ApprovalUserId, opt => opt.MapFrom(opt => opt.ApprovalUserId))
        .ForMember(dest => dest.ApprovalTimeStamp, opt => opt.MapFrom(opt => opt.ApprovalTimeStamp))
        .ForMember(dest => dest.Level, opt => opt.MapFrom(opt => opt.Level))
         .ReverseMap();

            CreateMap<EngagementDetailsDto, EngagementDetailsWorklist>()
             .ForMember(dest => dest.EngagementDetailsId, opt => opt.MapFrom(opt => opt.Id))
       .ReverseMap();

            CreateMap<EngagementDetailsDto, EngagementDetail>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
              .ForMember(dest => dest.ClientVersion, opt => opt.MapFrom(opt => opt.ClientVersion))
              .ForMember(dest => dest.ClientName, opt => opt.MapFrom(opt => opt.ClientName))
              .ForMember(dest => dest.AuditFirmClientDetailsId, opt => opt.MapFrom(opt => opt.AuditFirmClientDetailsId))
               .ForMember(dest => dest.PeriodEnd, opt => opt.MapFrom(opt => opt.PeriodEnd))
                .ForMember(dest => dest.LegalStatusId, opt => opt.MapFrom(opt => opt.LegalStatusId))
               .ForMember(dest => dest.EngagementTypeId, opt => opt.MapFrom(opt => opt.EngagementTypeId))
               .ForMember(dest => dest.EngagementRiskClassificationId, opt => opt.MapFrom(opt => opt.EngagementRiskClassificationId))
               .ForMember(dest => dest.EngagementCode, opt => opt.MapFrom(opt => opt.EngagementCode))
              .ForMember(dest => dest.ApplicableAccountingStandardsId, opt => opt.MapFrom(opt => opt.ApplicableAccountingStandardsId))
       .ForMember(dest => dest.ApplicableAuditingStandardsId, opt => opt.MapFrom(opt => opt.ApplicableAuditingStandardsId))
               .ForMember(dest => dest.FreshAppointmentFlg, opt => opt.MapFrom(opt => opt.FreshAppointmentFlg))
               .ForMember(dest => dest.ArchivalDate, opt => opt.MapFrom(opt => opt.ArchivalDate))
               .ForMember(dest => dest.JointAuditFlg, opt => opt.MapFrom(opt => opt.JointAuditFlg))
       .ForMember(dest => dest.CaroapplicableFlg, opt => opt.MapFrom(opt => opt.CaroapplicableFlg))
       .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(opt => opt.CreatedTimeStamp))
              .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(opt => opt.CreatedUserId))
       .ForMember(dest => dest.AuditFileBasePackId, opt => opt.MapFrom(opt => opt.AuditFileBasePackId))
              .ForMember(dest => dest.BranchDetailsApplicableFlg, opt => opt.MapFrom(opt => opt.BranchDetailsApplicableFlg))
       .ForMember(dest => dest.EngagementApprovalStatusId, opt => opt.MapFrom(opt => opt.EngagementApprovalStatusId))
       .ForMember(dest => dest.EntityClassification, opt => opt.MapFrom(opt => opt.EntityClassification))
       .ForMember(dest => dest.EqcrapplicabiltyFlg, opt => opt.MapFrom(opt => opt.EqcrapplicabiltyFlg))
       .ForMember(dest => dest.IcfrreportingApplicableFlg, opt => opt.MapFrom(opt => opt.IcfrreportingApplicableFlg))
       .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(opt => opt.LastModifiedTimeStamp))
       .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(opt => opt.LastModifiedUserId))
       .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(opt => opt.LastApprovalTimeStamp))
       .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(opt => opt.LastApprovalUserId))
       .ForMember(dest => dest.QandAdetailsJson, opt => opt.MapFrom(opt => opt.QandAdetailsJson))
       .ForMember(dest => dest.ParentEngagementId, opt => opt.MapFrom(opt => opt.ParentEngagementId))
        .ReverseMap();

            CreateMap<EngagementTeamDetailDto, EngagementTeamDetail>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
               .ForMember(dest => dest.EngagementDetailsId, opt => opt.MapFrom(opt => opt.EngagementDetailsId))
        .ForMember(dest => dest.EngagementDesignationId, opt => opt.MapFrom(opt => opt.EngagementDesignationId))
        .ForMember(dest => dest.UserId, opt => opt.MapFrom(opt => opt.UserMailId))
         .ForMember(dest => dest.EngagementCode, opt => opt.MapFrom(opt => opt.EngagementCode))
         .ReverseMap();

            CreateMap<EngBranchDetailDto, EngagementBranchDetail>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(opt => opt.Id))
              .ForMember(dest => dest.EngagementDetailsId, opt => opt.MapFrom(opt => opt.EngagementDetailsId))
       .ForMember(dest => dest.AuditFirmClientDetailsId, opt => opt.MapFrom(opt => opt.AuditFirmClientDetailsId))
       .ForMember(dest => dest.BranchLocation, opt => opt.MapFrom(opt => opt.BranchLocation))
        .ForMember(dest => dest.EngagementCode, opt => opt.MapFrom(opt => opt.EngagementCode))
        .ReverseMap();

            CreateMap<EngagementAuditFileConfigDto, EngagementAuditFileConfig>().ReverseMap();

            CreateMap<FirmUserRequestDto, FirmUserRequest>().ReverseMap();

            CreateMap<FirmUserRequest, UserDetail>().ReverseMap();

            CreateMap<MasterQuery, MasterQueryDto>().ReverseMap();

            CreateMap<MasterBasePackRuleSet, MasterBasePackDto>().ReverseMap();

            CreateMap<MappingAccountingStandardsCountry, MappingAccountingStandardsCountryDto>().ReverseMap();
            CreateMap<MappingLegalStatusAccountingStandard, MappingLegalStatusAccStdDto>().ReverseMap();
            CreateMap<MappingEngagementTypeAccountingStandard, MappingEngTypeAccStdResponseDto>().ReverseMap();
            CreateMap<MappingAuditingStandardsAccountingStandard, MappingAuditingStandardAccountingStdDto>().ReverseMap();

            CreateMap<MasterAfBasePackSectionConfig, MasterAfBasePackSectionConfigDto>().ReverseMap();


            CreateMap<EngagementAfSectionAllocation, EngagementAfSectionAllocationDto>().ReverseMap();

            CreateMap<MasterAfBasePackSectionConfig, EngagementAFSectionConfigDto>()
                 .ForMember(dest => dest.AfBasePackSectionConfigId, opt => opt.MapFrom(opt => opt.Id));

            CreateMap<MasterAfBasePackSectionConfig, EngagementAfSectionConfig>()
                .ForMember(dest => dest.AfBasePackSectionConfigId, opt => opt.MapFrom(opt => opt.Id))
                .ForMember(dest => dest.TbinclusionFlg, opt => opt.MapFrom(opt => opt.TbflgInclusion))
                 .ForMember(dest => dest.InscopeFlg, opt => opt.MapFrom(opt => opt.InscopeFlgInclusion))
                .ForMember(dest => dest.MaterialSignificanceFlg, opt => opt.MapFrom(opt => opt.MaterialSignificanceFlgInclusion))
                 .ForMember(dest => dest.QualitativeSignificanceFlg, opt => opt.MapFrom(opt => opt.QualitativeSignificanceFlgInclusion))
                .ForMember(dest => dest.ControlRelianceFlg, opt => opt.MapFrom(opt => opt.ControlRelianceFlgInclusion))
            .ReverseMap();


            CreateMap<MasterAfBasePackSectionDetailsConfig, MasterAfBasePackSectionDetailDto>().ReverseMap();

            CreateMap<MasterAfBasePackSectionDetailsConfig, EngagementAfSectionDetailsConfig>()
                .ForMember(dest => dest.AfsectionDetailId, opt => opt.MapFrom(opt => opt.Id));

            CreateMap<EngagementAfSectionConfig, EngagementAFSectionConfigDto>().ReverseMap();

            CreateMap<EngagementAfSectionDetailsConfig, EngagementAFSectionDetailConfigDto>().ReverseMap();

            CreateMap<EngagementAfSectionConfig, EngagementAfSectionDetailsDto>()
                .ReverseMap();

            CreateMap<EngagementAfSectionDetailsConfig, EngAfSubSectionsDto>()
                .ReverseMap();

            CreateMap<EngagementActivity, EngagementActivityDto>()
          .ReverseMap();

            CreateMap<EngagementSPActivityDto, EngagementSpActivity>()
          .ReverseMap();

            CreateMap<EngagementActivityDto, EngagementSPActivityDto>()
                .ForMember(dest => dest.EngagementActivityId, opt => opt.MapFrom(opt => opt.Id))
                .ForMember(dest => dest.EngagementActivityType, opt => opt.MapFrom(opt => opt.EngagementActivityType))
                .ForMember(dest => dest.EngagementId, opt => opt.MapFrom(opt => opt.EngagementId))
                .ForMember(dest => dest.EngagementCode, opt => opt.MapFrom(opt => opt.EngagementCode))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(opt => opt.Status))
                .ForMember(dest => dest.Users, opt => opt.MapFrom(opt => opt.Users))
                .ForMember(dest => dest.Partners, opt => opt.MapFrom(opt => opt.Partners))
          .ReverseMap();

            CreateMap<EngagementAfDocAllocationList, EngagementAfDocumentAllocation>()
         .ReverseMap();

            CreateMap<EngagementSpActivity, EngagementSpActivitySiteInfo>()
         .ReverseMap();

            CreateMap<EngagementErrorLogDto, EngagementErrorLog>()
         .ReverseMap();

            CreateMap<EngagementRiskConfiguration, EngagementRiskAbItprDto>()
                .ForMember(dest => dest.ItemId, opt => opt.MapFrom(opt => opt.SectionNo))
                //.ForMember(dest => dest.PackId, opt => opt.MapFrom(opt => opt.PackId))
                .ForMember(dest => dest.Upstatus, opt => opt.MapFrom(opt => opt.Upapplicability))
                .ForMember(dest => dest.Ucstatus, opt => opt.MapFrom(opt => opt.Ucapplicability))
                .ForMember(dest => dest.Apaststatus, opt => opt.MapFrom(opt => opt.Apastapplicability))
                .ForMember(dest => dest.Distatus, opt => opt.MapFrom(opt => opt.Diapplicability))
                .ForMember(dest => dest.Oetstatus, opt => opt.MapFrom(opt => opt.Oetapplicability))
                .ForMember(dest => dest.Ststatus, opt => opt.MapFrom(opt => opt.Stapplicability))
                .ForMember(dest => dest.Apaoestatus, opt => opt.MapFrom(opt => opt.Apaoeapplicability))
                .ForMember(dest => dest.UitlUae, opt => opt.MapFrom(opt => opt.UitlUaeapplicability))
                .ForMember(dest => dest.UitlKfa, opt => opt.MapFrom(opt => opt.UitlKfaapplicability))
                .ForMember(dest => dest.UitlRait, opt => opt.MapFrom(opt => opt.UitlRaitapplicability))
          .ReverseMap();

            CreateMap<EngagementUabUpDto, EngagementUabUp>()
          .ReverseMap();

            CreateMap<EngagementRiskDto, EngagementFsRisk>()
          .ReverseMap();

            CreateMap<EngUabUpResponseDto, EngagementUabUp>()
          .ReverseMap();

            CreateMap<EngUabResponseDto, EngagementUabUp>()
         .ReverseMap();

            CreateMap<EngagementWorkPaperAttachmentDto, EngagementWorkPaperAttachment>().ReverseMap();

            CreateMap<EngagementRiskDetailResponseDto, EngagementFsRisk>().ReverseMap();

            CreateMap<EngFsIUCDto, EngagementFsIuc>().ReverseMap();

            CreateMap<EngFsUcRequestDto, EngagementFsUc>().ReverseMap();

            CreateMap<EngFsIucRequestDto, EngagementFsIuc>().ReverseMap();

            CreateMap<MasterControlDto, MasterControl>().ReverseMap();

            CreateMap<MasterIucDto, MasterIuc>().ReverseMap();

            CreateMap<MasterStDto, MasterSt>().ReverseMap();

            CreateMap<MasterIpeDto, MasterIpe>().ReverseMap();


            CreateMap<EngagementReviewCommentRequest, EngagementReviewCommentRequestDto>()
                .ReverseMap();

            CreateMap<EngagementReviewCommentRequestDto, EngReviewCommentRequestDto>()
                .ReverseMap();

            CreateMap<EngagementReviewCommentResponse, EngagementReviewCommentResponseDto>().ReverseMap();

            CreateMap<EngagementReviewCommentResponse, EngReviewCommentResponseDto>().ReverseMap();

            CreateMap<EngagementRiskDetail, EngagementRiskDetailResponseDto>().ReverseMap();

            CreateMap<EngagementRiskStatusDto, EngagementRiskStatus>().ReverseMap();

            CreateMap<EngagementRiskConfiguration, FsLevelAssignedSectionDto>()
                  .ForMember(dest => dest.ItemId, opt => opt.MapFrom(opt => opt.SectionNo))
                .ReverseMap();
            CreateMap<EngFsRiskRequestDto, EngagementRisk>().ReverseMap();


            CreateMap<EngRiskAssertionsDto, EngagementAssertionMapping>().ReverseMap();

            CreateMap<EngBranchDetailDto, EngagementMappingRiskBranch>().ReverseMap();

            CreateMap<RiskCustomFieldDto, RiskCustomField>().ReverseMap();

            CreateMap<FsProcessDto, MasterMappingQuestion>().ReverseMap();

            CreateMap<EngagementReviewCommentResponseDto, EngReviewCommentResponseDto>().ReverseMap();

            CreateMap<MasterRiskClassificationDto, MasterRiskClassification>().ReverseMap();

            CreateMap<EngagementReviewCommentRequest, CreateEngagementReviewRequestDto>().ReverseMap();

            CreateMap<EngReviewCommentRequestDto, EngagementReviewCommentRequest>().ReverseMap();

            CreateMap<MasterRiskDto, MasterRisk>().ReverseMap();

            CreateMap<MasterMappingRiskAssertionDto, MasterMappingRiskAssertion>().ReverseMap();

            CreateMap<MasterClassificationDto, MasterClassification>().ReverseMap();

            CreateMap<MasterRiskStepStatusDto, MasterRiskStepStatus>().ReverseMap();
            CreateMap<MasterAssertionDto, MasterAssertion>().ReverseMap();
            CreateMap<EngagementControlDto, EngagementControl1>().ReverseMap();
            CreateMap<EngagementItemAssertionMapping, EngagementItemAssertionMappingsDto>().ReverseMap();
            CreateMap<EngagementItemAssertionMapping, EngItemAssertionMappingReqDto>().ReverseMap();
            CreateMap<ToasterMessage, ToasterMessageDto>().ReverseMap();
            CreateMap<MasterItsystem, MasterItSystemDto>().ReverseMap();

            CreateMap<EngagementControlDetail, CreateOrUpdateControlAndIUCDto>().ReverseMap();
            CreateMap<EngagementIucDetail, EngIUCDetailDto>().ReverseMap();
            CreateMap<EngagementIucDetail, CreateEngIUCDto>().ReverseMap();
            CreateMap<EngagementControl, EngagementControlDto>().ReverseMap();
            CreateMap<MasterControlFrequency, MasterControlFrequencyDto>().ReverseMap();

            CreateMap<EngagementDi, EngDIbyCtrlDTO>().ReverseMap();
            CreateMap<EngagementDi, CreateOrUpdateEngDIRequest>().ReverseMap();
            CreateMap<EngagementDi, EngDIDTO>().ReverseMap();
            CreateMap<ConstantMessage, ConstantMessagesDto>().ReverseMap();
            CreateMap<EngagementDetail, EngagementsDetailsDto>()
                .ReverseMap();
            CreateMap<UpdateEngApOeResponseDto, EngagementApOeDetail>().ReverseMap();
            CreateMap<EngAPIPEDto, EngagementApIpedetail>().ReverseMap();
            CreateMap<CreateNewEngAPIPE, EngagementApIpedetail>().ReverseMap();
            CreateMap<EngagementRiskUauResponse, EngagementRiskUau>().ReverseMap();

            CreateMap<EngagementRiskUauDto, EngagementRiskUau>().ReverseMap();

            CreateMap<EngagementItprElementDtoList, EngagementRiskUau>()
    .ForMember(dest => dest.EngagementItprelements, opt => opt.MapFrom(src => src.engagementITPRDetailDtos));



            CreateMap<EngagementItprElementDto, EngagementItprelement>().ReverseMap();
            CreateMap<EngAPOEDTO, EngagementApOeDetail>().ReverseMap();
            CreateMap<APAProcessDto, MasterMappingRisk>().ReverseMap();
            CreateMap<APAIPEDetailsDto, EngagementApIpedetail>().ReverseMap();

            CreateMap<EngagementIkfa, IKFAResponseDto>().ReverseMap();

            CreateMap<EngagementItprElementDto, EngagementItprelement>().ReverseMap();

            CreateMap<EngagementRiskMappedApplicationToBusiness, EngagementRiskMappedApplicationToBusinessDto>().ReverseMap();

            CreateMap<EngagementIkfa, IKFARequesteDto>().ReverseMap();

            CreateMap<IKFAResponseDto, EngagementIkfa>().ReverseMap();
            CreateMap<EngagementRiskMappedApplicationToBusinessDto, EngagementRiskMappedApplicationToBusiness>().ReverseMap();


            CreateMap<MappedApplicationToBusinesses, EngagementRiskMappedApplicationToBusiness>().ReverseMap();

            CreateMap<EngagementItprElementDto, EngagementItprelement>();

            CreateMap<EngagementRiskUau, EngagementRiskUauDto>()
           .ForMember(dest => dest.AppId, opt => opt.MapFrom(src => src.AppId))
           .ForMember(dest => dest.AppDb, opt => opt.MapFrom(src => src.AppDb))
           .ForMember(dest => dest.AppDbdescription, opt => opt.MapFrom(src => src.AppDbdescription))
           .ForMember(dest => dest.Dbdetail, opt => opt.MapFrom(src => src.Dbdetail))
           .ForMember(dest => dest.Osdetail, opt => opt.MapFrom(src => src.Osdetail))
           .ForMember(dest => dest.AuthMechanism, opt => opt.MapFrom(src => src.AuthMechanism))
           .ForMember(dest => dest.Nature, opt => opt.MapFrom(src => src.Nature))
           .ForMember(dest => dest.SourceCode, opt => opt.MapFrom(src => src.SourceCode))
           .ForMember(dest => dest.Dclocation, opt => opt.MapFrom(src => src.Dclocation))
           .ForMember(dest => dest.Cloudvendor, opt => opt.MapFrom(src => src.Cloudvendor))
           .ForMember(dest => dest.IsReportAvailable, opt => opt.MapFrom(src => src.IsReportAvailable))
           .ForMember(dest => dest.IsSystemApp, opt => opt.MapFrom(src => src.IsSystemApp))
           .ForMember(dest => dest.AppInterfaceDetails, opt => opt.MapFrom(src => src.AppInterfaceDetails))
           .ForMember(dest => dest.IsNewDeployment, opt => opt.MapFrom(src => src.IsNewDeployment))
           .ForMember(dest => dest.EngCode, opt => opt.MapFrom(src => src.EngCode))
           .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
           .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(src => src.CreatedUserId))
           .ForMember(dest => dest.CreatedTimestamp, opt => opt.MapFrom(src => src.CreatedTimestamp))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(src => src.LastModifiedUserId))
           .ForMember(dest => dest.LastModifiedTimestamp, opt => opt.MapFrom(src => src.LastModifiedTimestamp))
           .ForMember(dest => dest.HostingDetail, opt => opt.MapFrom(src => src.HostingDetail))


    .ReverseMap();




            CreateMap<EngagementRiskUau, EngagementRiskUauResponseDto>()
           .ForMember(dest => dest.AppId, opt => opt.MapFrom(src => src.AppId))
           .ForMember(dest => dest.AppDb, opt => opt.MapFrom(src => src.AppDb))
           .ForMember(dest => dest.AppDbdescription, opt => opt.MapFrom(src => src.AppDbdescription))
           .ForMember(dest => dest.Dbdetail, opt => opt.MapFrom(src => src.Dbdetail))
           .ForMember(dest => dest.Osdetail, opt => opt.MapFrom(src => src.Osdetail))
           .ForMember(dest => dest.AuthMechanism, opt => opt.MapFrom(src => src.AuthMechanism))
           .ForMember(dest => dest.Nature, opt => opt.MapFrom(src => src.Nature))
           .ForMember(dest => dest.SourceCode, opt => opt.MapFrom(src => src.SourceCode))
           .ForMember(dest => dest.Dclocation, opt => opt.MapFrom(src => src.Dclocation))
           .ForMember(dest => dest.Cloudvendor, opt => opt.MapFrom(src => src.Cloudvendor))
           .ForMember(dest => dest.IsReportAvailable, opt => opt.MapFrom(src => src.IsReportAvailable))
           .ForMember(dest => dest.IsSystemApp, opt => opt.MapFrom(src => src.IsSystemApp))
           .ForMember(dest => dest.AppInterfaceDetails, opt => opt.MapFrom(src => src.AppInterfaceDetails))
           .ForMember(dest => dest.IsNewDeployment, opt => opt.MapFrom(src => src.IsNewDeployment))
           .ForMember(dest => dest.EngCode, opt => opt.MapFrom(src => src.EngCode))
           .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
           .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(src => src.CreatedUserId))
           .ForMember(dest => dest.CreatedTimestamp, opt => opt.MapFrom(src => src.CreatedTimestamp))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(src => src.LastModifiedUserId))
           .ForMember(dest => dest.LastModifiedTimestamp, opt => opt.MapFrom(src => src.LastModifiedTimestamp))
           .ForMember(dest => dest.HostingDetail, opt => opt.MapFrom(src => src.HostingDetail))
           .ReverseMap();

            CreateMap<EngagementItprelement, EngagementItprElementDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            //.ForMember(dest => dest.UauappId, opt => opt.MapFrom(src => src.UauappId))//RECHECK
            .ForMember(dest => dest.ItprocessName, opt => opt.MapFrom(src => src.ItprocessName))
            .ForMember(dest => dest.Engcode, opt => opt.MapFrom(src => src.Engcode))
            .ReverseMap();





            CreateMap<EngagementRiskUauDto, EngagementRiskUau>()
                .ForMember(dest => dest.EngagementItprelements, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<UpdateEngOEResponseDto, EngagementOetDetail>().ReverseMap();

            CreateMap<UpdateEngOEResponseDto, EngagementOetDetail>().ReverseMap();
            CreateMap<UpdateEngStResponseDto, EngagementStdetail>().ReverseMap();

            CreateMap<EngagementRaitResponse, EngagementRait>()
                .ForMember(dest => dest.UauappId, opt => opt.MapFrom(opt => opt.UauappId)).ReverseMap();
            CreateMap<EngagementRaitDto, EngagementRait>().ReverseMap();
            CreateMap<GetPhaseDetailsByEngCodeDto, EngagementAfSectionDetailsConfig>().ReverseMap();
            CreateMap<GetSubSectionDetailsBySectionCodeDto, EngagementAfSectionDetailsConfig>().ReverseMap();
            CreateMap<MasterClientBusinessProcessMapping, ClientBusinessProcessMappingDto>().ReverseMap();
            CreateMap<MasterRiskItappModulesName, RiskITAppModulesNames>().ReverseMap();

            // CreateMap<ClientBusinessProcessMappingDto, MasterClientBusinessProcessMapping>().ReverseMap();
            //CreateMap<RiskITAppModulesNames, MasterRiskItappModulesName>().ReverseMap();


            CreateMap<BusinessProcess, MasterClientBusinessProcessMapping>().ReverseMap();
            CreateMap<ModuleNames, MasterRiskItappModulesName>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id ?? 0))
            .ForMember(dest => dest.ModuleName, opt => opt.MapFrom(src => src.ModuleName));

            CreateMap<MasterRiskItappModulesName, ModuleNames>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ModuleName, opt => opt.MapFrom(src => src.ModuleName));
            CreateMap<EngagementsDetailsDto, EngagementDetailByOnbType>().ReverseMap();


            CreateMap<EngagementDetail, EngagementDetailsResponseDto>()
            .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.PeriodEnd))
            .ForMember(dest => dest.OnboardedOn, opt => opt.MapFrom(src => src.CreatedTimeStamp))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.LastApprovalTimeStamp))
            .ReverseMap();

            CreateMap<AuditFirmClientDetail, AuditFirmClientDetailsByEngagementDetailsIdDto>().ReverseMap();
            CreateMap<AuditFirmClientDetail, AuditFirmClientDetailsWorklist>();
            CreateMap<EngagementDetailsAuditFirmCodeDto, EngagementDetail>().ReverseMap();
            CreateMap<AuditFirmDetailResponseDto, AuditFirmDetail>().ReverseMap();
            CreateMap<PlanChangeRequestsDto, PlanChangeRequest>()
                     .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(opt => opt.RequestedBy))
                     .ForMember(dest => dest.Code, opt => opt.MapFrom(opt => opt.RequestId))
                     .ReverseMap();

            CreateMap<UserPrivilege, UserDetailDto>()
              .ForMember(dest => dest.UserMailId, opt => opt.MapFrom(opt => opt.UserId))
              .ForMember(dest => dest.UserPrivilegesId, opt => opt.MapFrom(opt => opt.PrivilegeId))
              .ReverseMap();

            CreateMap<UserOffBoardedDto, PlanChangeRequest>()
                 .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(opt => opt.RequestedBy))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(opt => opt.RequestId))
                .ReverseMap();



            CreateMap<AuditFirmDetailReapprovaldtos, AuditFirmDetailsReapproval>();
            CreateMap<AuditFirmDetailsReapproval, AuditFirmDetail>();
            CreateMap<AuditFirmDetailReapprovaldtos, AuditFirmDetail>();
            CreateMap<AuditFirmDetailsReApprovalWorklistDto, AuditFirmDetailsReApprovalWorklist>();

            CreateMap<AuditFirmDetailsReapproval, AuditFirmDetailsReapprovalnewDto>();

            CreateMap<AuditFirmDetailsReApprovalWorklist, AuditFirmDetailsReApprovalWorklistDto>();


            CreateMap<AuditFirmClientDetailDto, AuditFirmClientDetailsWorklist>()
                .ForMember(dest => dest.AuditFirmClientId, opt => opt.MapFrom(opt => opt.Id))
                .ReverseMap();

            CreateMap<AuditFirmDetailsReApprovalWorklist, AuditFirmClientDetailDto>().ReverseMap();

            CreateMap<AuditFirmDetailsReapproval, AuditFirmDetailDto>();

            CreateMap<AuditFirmDetail, AuditFirmDetailDto>().ReverseMap();

            CreateMap<AuditFirmDetailsReapproval, AuditFirmDetailsReapprovalDto>().ReverseMap();

            CreateMap<PlanchangerequestApprovalDto, PlanchangeRequestApproval>().ReverseMap();


            CreateMap<EngagementDetail, EngagementDetailsAuditFirmCodeDto>()
           .ForMember(dest => dest.OnboardedOn, opt => opt.MapFrom(src => src.CreatedTimeStamp))
           .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.LastApprovalTimeStamp))
           .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.PeriodEnd))
           .ForMember(dest => dest.EngagementPartner, opt => opt.Ignore());




            CreateMap<AuditFirmClientDetail, AuditFirmClientDetailsByEngagementDetailsIdDto>().ReverseMap();

            CreateMap<AuditFirmClientDetail, AuditFirmClientDetailsByEngagementDetailsIdDto>()
           .ForMember(dest => dest.ClientOrganizationName, opt => opt.MapFrom(src => src.ClientOrganizationName))
           .ForMember(dest => dest.ClientRegistrationNumber, opt => opt.MapFrom(src => src.ClientRegistrationNumber))
           .ForMember(dest => dest.Pan, opt => opt.MapFrom(src => src.Pan))
           .ForMember(dest => dest.Gstn, opt => opt.MapFrom(src => src.Gstn))
           .ForMember(dest => dest.ListedTypeId, opt => opt.MapFrom(src => src.ListedTypeId))
           .ForMember(dest => dest.CompanyTypeId, opt => opt.MapFrom(src => src.CompanyTypeId))
           .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CityId))
           .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(src => src.ZipCode))
           .ForMember(dest => dest.StateId, opt => opt.MapFrom(src => src.StateId))
           .ForMember(dest => dest.CountryId, opt => opt.MapFrom(src => src.CountryId))
           .ForMember(dest => dest.ClientRiskClassification, opt => opt.MapFrom(src => src.ClientRiskClassification))
           .ForMember(dest => dest.IsNewlyIncorporatedCompany, opt => opt.MapFrom(src => src.IsNewlyIncorporatedCompany))
           .ForMember(dest => dest.ApprovalPartnerId, opt => opt.MapFrom(src => src.ApprovalPartnerId))
           .ForMember(dest => dest.ConcurringPartnerId, opt => opt.MapFrom(src => src.ConcurringPartnerId))
           .ForMember(dest => dest.QualityOrRiskLeaderId, opt => opt.MapFrom(src => src.QualityOrRiskLeaderId))
           .ForMember(dest => dest.Remarks, opt => opt.MapFrom(src => src.Remarks))
           .ForMember(dest => dest.ClientStatusId, opt => opt.MapFrom(src => src.ClientStatusId))
           .ForMember(dest => dest.ApprovalStatusId, opt => opt.MapFrom(src => src.ApprovalStatusId))
           .ForMember(dest => dest.ResignationRemarks, opt => opt.MapFrom(src => src.ResignationRemarks))
           .ForMember(dest => dest.CreatedTimeStamp, opt => opt.MapFrom(src => src.CreatedTimeStamp))
           .ForMember(dest => dest.LastModifiedTimeStamp, opt => opt.MapFrom(src => src.LastModifiedTimeStamp))
           .ForMember(dest => dest.LastApprovalTimeStamp, opt => opt.MapFrom(src => src.LastApprovalTimeStamp))
           .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(src => src.CreatedUserName))
           .ForMember(dest => dest.LastApprovalUserName, opt => opt.MapFrom(src => src.LastApprovalUserName))
           .ForMember(dest => dest.LastModifiedUserName, opt => opt.MapFrom(src => src.LastModifiedUserName))
           .ForMember(dest => dest.ClientCode, opt => opt.MapFrom(src => src.ClientCode))
           .ForMember(dest => dest.ClientVersionNo, opt => opt.MapFrom(src => src.ClientVersionNo))
           .ForMember(dest => dest.AddressLine1, opt => opt.MapFrom(src => src.AddressLine1))
           .ForMember(dest => dest.AddressLine2, opt => opt.MapFrom(src => src.AddressLine2))
           .ForMember(dest => dest.IncorporatedFinancialYearEnd, opt => opt.MapFrom(src => src.IncorporatedFinancialYearEnd))
           .ForMember(dest => dest.FirstFullFinancialYearEndOfAppointment, opt => opt.MapFrom(src => src.FirstFullFinancialYearEndOfAppointment))
           .ForMember(dest => dest.AppointmentCessationFyendForCurrentAppointment, opt => opt.MapFrom(src => src.AppointmentCessationFyendForCurrentAppointment))
           .ForMember(dest => dest.ClientAppoinmentStatus, opt => opt.MapFrom(src => src.ClientAppoinmentStatus))
           .ForMember(dest => dest.FirmRegistrationNumber, opt => opt.MapFrom(src => src.FirmRegistrationNumber))
           .ForMember(dest => dest.FirmDetailsId, opt => opt.MapFrom(src => src.FirmDetailsId))
           .ForMember(dest => dest.CreatedUserId, opt => opt.MapFrom(src => src.CreatedUserId))
           .ForMember(dest => dest.LastModifiedUserId, opt => opt.MapFrom(src => src.LastModifiedUserId))
           .ForMember(dest => dest.LastApprovalUserId, opt => opt.MapFrom(src => src.LastApprovalUserId))
           .ForMember(dest => dest.AfclientUpdateUrlId, opt => opt.MapFrom(src => src.AfclientUpdateUrlId))
           .ForMember(dest => dest.AuditClientRequestId, opt => opt.MapFrom(src => src.AuditClientRequestId))
           .ForMember(dest => dest.ApproverList, opt => opt.MapFrom(src => src.ApproverList))
           .ForMember(dest => dest.CurrentLevel, opt => opt.MapFrom(src => src.CurrentLevel))
           .ForMember(dest => dest.ClientAcronym, opt => opt.MapFrom(src => src.ClientAcronym))
           .ReverseMap();

        }
    }


}

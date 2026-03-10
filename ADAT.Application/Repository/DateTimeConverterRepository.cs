using ADAT.Application.APIModels;
using ADAT.Application.Repository.Definitions;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helper.Interface;
using ADATAuditProcessApp.Helpers;

namespace ADAT.Application.Repository
{
    public class DateTimeConverterRepository : IDateTimeConverterRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly ICommonService _commonService;

        public DateTimeConverterRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, ICommonService commonService)
        {
            _adatDBContext = adatDBContext;
            _aPIErrorHelper = aPIErrorHelper;
            _commonService = commonService;
        }


        public  APIResponseDTO<DateTime?> ConvertLocalTimeToUTC(DateTime? localTime, string timeZone)
        {
            var response = new APIResponseDTO<DateTime?>();
            try
            {
                if (localTime.HasValue)
                {
                    TimeZoneInfo timeZoneInfo;
                    DateTime utcTime = new DateTime();

                    if (!string.IsNullOrEmpty(timeZone))
                    {
                        var normalizedTimeZone = timeZone.ToLower();

                        if (normalizedTimeZone == TimeZoneConstants.MEXICO_STANDARD_TIME)
                            timeZone = TimeZoneConstants.CENTRAL_STANDARD_TIME;
                        else if (normalizedTimeZone == TimeZoneConstants.MEXICO_STANDARD_TIME2)
                            timeZone = TimeZoneConstants.MOUNTAIN_STANDARD_TIME;
                        else if (normalizedTimeZone == TimeZoneConstants.GMT_STANDARD_TIME)
                            utcTime = localTime.Value;

                        // For any other time zones, convert the local time to UTC using the specified time zone.
                        else
                        {
                            timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
                            utcTime = TimeZoneInfo.ConvertTimeToUtc(localTime.Value, timeZoneInfo);
                        }

                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null,MessageConstant.ConvertionSuccessfull);
                        response.Result = utcTime;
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

        public APIResponseDTO<DateTime?> ConvertUtcToLocal(DateTime? utcTime, string timeZone)
        {
            var response = new APIResponseDTO<DateTime?>();
            try
            {
                TimeZoneInfo timeZoneInfo;
                DateTime? localTime;

                if (!string.IsNullOrEmpty(timeZone))
                {
                    if (timeZone.ToLower() == TimeZoneConstants.GMT_STANDARD_TIME)
                        localTime = utcTime;
                    else
                    {
                        timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
                        localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime.Value, timeZoneInfo);
                    }
                }
                else
                {
                    //timezone is null,Passing current date and time
                    localTime = DateTime.Now;
                }
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, MessageConstant.ConvertionSuccessfull);
                response.Result = localTime;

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


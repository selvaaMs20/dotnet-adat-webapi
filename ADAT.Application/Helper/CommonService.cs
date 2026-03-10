using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Helper.Interface;
using Microsoft.IdentityModel.Tokens;
using System.Windows.Input;

namespace ADATAuditProcessApp.Helper
{
    public class CommonService : ICommonService
    {
        private readonly ADATDBContext _adatDBContext;
        public CommonService(ADATDBContext adatDBContext)
        {
            this._adatDBContext = adatDBContext;
        }
        public APIResponseDTO<T> FrameSuccessOrBadRequestAPIResponse<T>(APIResponseDTO<T> apiResponseDto, int ResponseCode, string? ToasterKey, string ErrorMsg)
        {
            apiResponseDto.HasError = ResponseCode == 200 ? false : true;
            apiResponseDto.ResponseCode = ResponseCode;
           
            if (!string.IsNullOrEmpty(ToasterKey))
            {
                //apiResponseDto.ResponseMessage = _adatDBContext.ToasterMessages.FirstOrDefault(x => x.ToasterKey == ToasterKey)?.ToasterMessage1;

                var ToasterMessages = _adatDBContext.ToasterMessages.FirstOrDefault(x => x.ToasterKey == ToasterKey);
                apiResponseDto.ResponseMessage = ToasterMessages?.ToasterMessage1;
                apiResponseDto.ResponseHeaderMessage = ToasterMessages?.ToasterHeaderMessage;
                apiResponseDto.ResponseSubMessage = ToasterMessages?.ToasterSubMesage;

            }
            else if (!string.IsNullOrEmpty(ErrorMsg))
            {
                apiResponseDto.ResponseMessage = ErrorMsg;
            }

            return apiResponseDto;
        }
    }
}

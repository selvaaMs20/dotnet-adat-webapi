using ADAT.Application.APIModels;

namespace ADATAuditProcessApp.Helper.Interface
{
    public interface ICommonService
    {
        public APIResponseDTO<T> FrameSuccessOrBadRequestAPIResponse<T>(APIResponseDTO<T> apiResponseDto, int ResponseCode, string? Success_FailureCode, string? ErrorMsg);

    }
}

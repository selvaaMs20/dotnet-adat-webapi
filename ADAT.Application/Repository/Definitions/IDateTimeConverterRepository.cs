using ADAT.Application.APIModels;

namespace ADAT.Application.Repository.Definitions
{
    public interface IDateTimeConverterRepository
    {
        public APIResponseDTO<DateTime?> ConvertLocalTimeToUTC(DateTime? localTime, string timeZone);
        public APIResponseDTO<DateTime?> ConvertUtcToLocal(DateTime? utcTime, string timeZone);
    }
}

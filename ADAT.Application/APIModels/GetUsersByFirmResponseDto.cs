namespace ADAT.Application.APIModels
{
    public class GetUsersByFirmResponseDto :ErrorResponse
    {
        public List<UserPrivilegesDto> userPrivileges { get; set; }
        public bool IsPlanChange { get; set; }
        public List<ServiceDto> serviceDtos { get; set; }

    }
}

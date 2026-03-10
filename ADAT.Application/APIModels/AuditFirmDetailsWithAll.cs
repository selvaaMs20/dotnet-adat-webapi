namespace ADAT.Application.APIModels
{
    public class AuditFirmById
    {
        public List<AuditFirmDetailDto> AuditFirmDetailDtos { get; set; }
        public List<AuditFirmBranchDto> AuditFirmBranchDtos { get;set; }
        public List<AuditFirmServiceDto> AuditFirmServiceDtos { get; set; }
        public List<UserDetailDto> UserDetailDtos { get; set; }
    }

    public class AuditFirmByUserId
    {
        public List<AuditFirmDetailDto> AuditFirmDetailDtos { get; set; }
        public List<AuditFirmBranchDto> AuditFirmBranchDtos { get; set; }
        public List<AuditFirmServiceDto> AuditFirmServiceDtos { get; set; }
        public List<UserDetailDto> UserDetailDtos { get; set; }
    }
}

using ADAT.Domain.DBModels;
using ADATAuditProcessApp.DBModels;
using System.ComponentModel.DataAnnotations;

namespace ADAT.Application.APIModels
{
    public class UserRequestDto
    {
        public int Id { get; set; }
        public string ChildRequestId { get; set; }
        public string? UserName { get; set; }
        public string UserMailId { get; set; }
        public string? PhoneNo { get; set; }
        public int? UserTypeId { get; set; }
        public string? UserTypeName { get; set; }
        public int PrivilegeId { get; set; }
        public string PrivilegeName { get; set; }
        public int? DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public string? ApproverId { get; set; }
        public int? UserStatusId { get; set; }
        public string FirmRegistrationNumber { get; set; }
        public int? FirmDetailsId { get; set; }
        public int? ApprovalStatusId { get; set; }
        public string CreatedUserId { get; set; }
        public DateTime? CreatedTimeStamp { get; set; }
        public string? LastModifiedUserId { get; set; }
        public DateTime? LastModifiedTimeStamp { get; set; }
        public string? LastApprovalUserId { get; set; }
        public DateTime? LastApprovalTimeStamp { get; set; }
        public string ApproverName { get; set; }
        public string CreatedUserName { get; set; }
        public string? UserInitials { get; set; }
        public int serviceId { get; set; }
        public string? serviceName { get; set; }
        public List<UserRequestApprovalDto> UserRequestApprovals { get; set; }
        public MasterPrivilege? Privilege { get; set; }
        public MasterDesignation? Designation { get; set; }
        public MasterUserType? UserType { get; set; }
    }


    public partial class UserRequestApprovalDto

    {
        public string ChildRequestId { get; set; }
        public string ApprovalUserId { get; set; }
        public string? Comments { get; set; }
        public int StatusId { get; set; }
        public string ApprovalUserName { get; set; }  
    }

    

    public class IsValidUserRequest
    {
        public bool isValid { get; set; }
        public string ValidMessage { get; set; }
        public List<string> InvalidCells { get; set; }
        public List<UserRequestExcel>? UserRequestExcel { get; set; }
    }
    public class base64Dto
    {
        public string base64String { get; set; }
    }

    public class UpdateUserRequestBulkDto
    {
        public string? ChildRequestId { get; set; }
        public string? UserName { get; set; }
        public string? UserMailId { get; set; }
        public string? PhoneNo { get; set; }
        public int? UserTypeId { get; set; }
        public int? PrivilegeId { get; set; }
        public int? DesignationId { get; set; }
        public string? LastModifiedUserId { get; set; }
        public string? FirmRegistrationNumber { get; set; }
        public int? FirmDetailsId { get; set; }
        public string? Comment { get; set; }
    }

    public partial class CreateUserRequestDto
    {
        public string? RequestType { get; set; }
        public int? TotalEntries { get; set; }
        public string? CreatedUserId { get; set; }
        public string? RequestAssignedTo { get; set; }
        public List<UserRequestExcel>? userRequests { get; set; }
        public string? base64String { get; set; }
        public string CreatedUserName { get; set; }
        public string RequestAssignedToNames { get; set; }
        public int FirmDetailId { get; set; }
    }
}
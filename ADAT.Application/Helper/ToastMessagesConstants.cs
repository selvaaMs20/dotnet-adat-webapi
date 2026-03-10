using Microsoft.Graph;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.Helper
{
    public class ToastMessagesConstants
    {
        public class CreateAuditFirmRequest
        {
            public const string AFR_Create_Suc = "AFR_Create_Suc";
            public const string AFR_Create_Info_Fail = "AFR_Create_Info_Fail";
            public const string AFR_Create_AlreadyExist_Fail = "AFR_Create_Exist_Fail";
            public const string AFR_Create_Url_Fail = "AFR_Create_Url_Fail";
            public const string Clients_Not_Found = "Clients_Not_Found";
            public const string AF_ServiceLimit = "AF-ServiceLimit";
            public const string AF_Reapproval_Success = "AFS_Create_AF_ReAppr_Suc";
            public const string AF_Reapproval_Fail = "AFS_Create_AF_ReAppr_Fail";
        }
        public class CreateAuditFirmDetailsReapprovalWorklist
        {
            public const string AFD_Create_ReApprWork_Suc = "AFD_Create_ReApprWork_Suc";
            public const string AFD_Create_Pend_Fail = "AFD_Create_Pend_Fail";
            public const string AFD_Create_ReApprWork_App_Suc = "AFD_Create_ReApprWork_App_Suc";
        }

        public class TrialBalance
        {
            public const string SetupSave = "TB_Save_Details_Updated_Succ";
            public const string SetupSubmit = "TB_Submit_Succ";
            public const string Consolidate_Not_Found = "Consolidate_Type_Not_Found";
            public const string SAJobSumbitSucc = "SA_Job_Sumbit_Succ";
            public const string CFSJobSumbitSucc = "CFS_Job_Sumbit_Succ";
        }

        public class TbNotification
        {
            public const string TbCreSucc = "Successful TB Creation";
            public const string TbCreUnSucc = "Unsuccessful TB Creation";
            public const string ProcessSucc = "Process Completed";
            public const string ProcessUnSucc = "Process Unsuccessful";
            public const string SAConsolidationSucc = "SA Consolidation Completed";
            public const string SAConsolidationUnSucc = "SA Consolidation Unsuccessful";
            public const string CFSConsolidationSucc = "CFS Consolidation Completed";
            public const string CFSConsolidationUnSuccl = "CFS Consolidation Unsuccessful";
            public const string IsTBSetUpLabel = "Is TB SetUp";
            public const string ProcessStatusLabel = "Process Status";
            public const string UnknownStep = "Unknown Step Status";
        }

        public class CreateFirmRequestApprovalBulk
        {
            public const string AFRA_Create_Suc = "AFRA_Create_Suc";
            public const string AFRA_Create_Info_Fail = "AFRA_Create_Info_Fail";
            public const string AFRA_Create_Pend_App_Fail = "AFRA_Create_Pend_App_Fail";
            public const string AFRA_Create_NotFound_Fail = "AFRA_Create_NotFound_Fail";
            public const string NFR_Create_Notfound_Fail = "NFR_Create_Notfound_Fail";
            public const string NFR_Create_Suc = "NFR_Create_Suc";
            public const string NFR_Create_Info_Fail = "NFR_Create_Info_Fail";
            public const string AFRA_Create_NoEntry_Fail = "AFRA_Create_NoEntry_Fail";
        }
        public class Branch
        {
            public const string InvalidBranchType = "Invalid branch type provided.";
            public const string NoValidBranchRecordsToUpdateOrCreate = "No valid branch records found to update or create.";
            public const string NoValidSubRecordsToUpdateOrCreate = "No valid subsidary records found to update or create.";
            public const string NoValidRecordsToUpdateOrCreate = "No valid  records found to update or create.";
            public const string NoValidExistingRecordWithDocumentCode = "No valid existing record with a non-null document code found.";
            public const string RecordNotFoundOrDocumentCodeSet = "Record does not exist or document code is already set.";
            public const string HeadOfficeEntryRequired = "Head office entry is mandatory.";
            public const string NoValidBranchRecordFound = "No valid branch record found for the given engagement details.";
            public const string NoValidSubsidaryRecordFound = "No valid subsidary record found for the given engagement details.";
            public const string NoSectionDetailsFound = "No section details found for the given criteria.";
            public const string TbProcessDone = "TB process is completed for one or more branches. Cannot perform delete operation.";
            public const string NoOperationExcuted = "Operation cannot be performed because risk step UC is completed for the given engagement code.";

        }

        public class GetAllUsersDetailsByFirmId
        {
            public const string UOB_UserDet_NotFound_Fail = "UOB_UserDet_NotFound_Fail";
            public const string UOB_UserDet_Suc = "UOB_UserDet_Suc";
        }

        public class UpdateUserDetails
        {
            public const string UOB_Upd_UserDet_Succ = "UOB_Upd_UserDet_Succ";
            public const string UOB_Upd_UserDet_Fail = "UOB_Upd_UserDet_Fail";
        }
        public class CreateOrUpdatePlanChangeRequestApproval
        {
            public const string UOB_Planchan_Req_Suc = "UOB_Planchan_Req_Suc";
            public const string UOB_Planchan_Req_Fail = "UOB_Planchan_Req_Fail";
            public const string UOB_Off_Succ = "UOB_Off_Succ";
            public const string UOB_Plan_Succ = "UOB_Plan_Succ";
        }
        public class IsUserReqListValid
        {
            public const string UOB_IsUserReq_Invalid = "UOB_IsUserReq_Invalid";
            public const string UOB_IsUserReq_AInvalid = "UOB_IsUserReq_AInvalid";
            public const string UOB_IsUserReq_BInvalid = "UOB_IsUserReq_BInvalid";
            public const string UOB_IsUserreq_Valid = "UOB_IsUserreq_Valid";
        }
        public class IsvalidExcelForCreateUserRequestBulk
        {
            public const string UserReqBulkExcel_BlankRows_Fail = "UserReqBulkExcel_BlankRows_Fail";
            public const string UserReqBulkExcel_Blankcells_Fail = "UserReqBulkExcel_Blankcells_Fail";
            public const string UserReqBulkExcel_Duprows_Fail = "UserReqBulkExcel_Duprows_Fail";
            public const string UserReqBulkExcel_Suc = "UserReqBulkExcel_Suc";
            public const string UOB_IsUserReq_Conlim_exc_Fail = "UOB_IsUserReq_Conlim_exc_Fail";
        }
        public class CreateUserDetails
        {
            public const string User_Create_Mail_Exist_Fail = "User_Create_Mail_Exist_Fail";
            public const string User_Create_Suc = "User_Create_Suc";
            public const string User_Create_Info_Fail = "User_Create_Info_Fail";
        }
        public class CreateAuditFirmClientDetailsApproval
        {
            public const string ACO_Cretae_App_Suc = "ACO_Cretae_App_Suc";

        }
        public class CreateOrUpdateAuditFirmClientDetail
        {
            public const string ACO_CreateAndUpdate_Suc = "ACO_CreateAndUpdate_Suc";
            public const string ACO_CreateAndUpdate_status_Suc = "ACO_CreateAndUpdate_status_Suc";
            public const string ACO_Cretae_App_Suc = "ACO_Cretae_Appr_Suc";
            public const string ACO_Cretae_App_SentBack_Suc = "ACO_Cretae_App_SentBack_Suc";
            public const string ACO_Cretae_App_Cancel_Suc = "ACO_Cretae_App_Cancel_Suc";
        }
        public class RiskSumbit
        {
            public const string RiskUpSumbitFail = "Risk_Up_Sumbit_Fail";
        }

        public class EngActivity
        {
            public const string EngActivitySave = "List Created";
            public const string EngActivityExist = "Record already exists";
        }

        public class TandFAdmin
        {
            public const string CloseAuditFirmRequestSuccess = "Aduit firm request successfully closed";
            public const string FirmNotFound = "No Firm";
        }
        public class UserOnboardChangRequest
        {
            public const string PrivilegeNotFound = "Privilege_not_found.";
            public const string Cancelled = "ChangeRequest_Cancelled_Successfully";
            public const string Pending = "ChangeRequest_Status_Pending_Successfully";
            public const string SentBack = "ChangeRequest_Status_SentBack_Successfully";
            public const string Approved = "ChangeRequest_Status_Approved_Successfully";
            public const string Invalid = "Invalid_Approval_Status";
            
        }
    }
}

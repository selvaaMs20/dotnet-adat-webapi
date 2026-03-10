using ADAT.Domain.DBModels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ADATAuditProcessApp.Helper
{
    public class MessageConstant
    {
        #region Client-Onboarding
        //Create - Success
        public const string CreateAuditFirmClientApprovalSuccess = "Audit firm client details approval created successfully. ";
        public const string CreateAuditFirmClientDetailSuccess = "Audit firm client details created successfully. ";
        public const string CreateAuditFirmClientDetailsSecondaryIndustriesSuccess = "Audit firm client details created successfully. ";
        public const string CreateMasterAuditFirmClientStatusSuccess = "Master audit firm client status created successfully.";

        //Update - Success
        public const string UpdateMasterAuditFirmClientStatusSuccess = "Master audit firm client status updated successfully.";
        public const string UpdateAuditFirmClientDetailsSuccess = "Audit firm client details updated successfully. ";


        //Update - Failure
        public const string UpdateMasterAuditFirmClientStatusFailure = "Master audit firm client status updation Failed";
        #endregion

        #region Trial
        //Create - Success
        public const string CreateAuditUserTrialInfoSuccess = "Audit user trial info added successfully.";
        public const string CreateAuditFirmTrialInfoSuccess = "Audit firm trial info added successfully.";
        public const string CreateAuditNetworkTrialInfoSuccess = "Audit network trial info added successfully.";
        public const string CreateAuditClientTrialInfoSuccess = "Audit client trial info added successfully.";
        #endregion

        #region Network
        //Create - Success
        public const string CreateNetworkFirmRequestMissingValue = "MemberFirmRegistrationNumber is missing.";
        public const string CreateNetworkFirmRequestExist = "Network Firm Onboarding Request already exist.";
        public const string CreateNetworkFirmRequestNumberMissing = "NetworkFirmRegistrationNumber is missing";
        public const string CreateNetworkFirmRequestInfoMissing = "Info is not sufficient to create network firm request";
        public const string CreateNetworkFirmApprovalNoData = "There is no network request approval data found to create.";
        public const string CreateNetworkFirmApprovalInfoMissing = "Info is not sufficient to create NetworkFirm request approval";
        public const string CreateMemberAuditFirmDetailsSuccess = "Member audit firm details added successfully.";
        public const string CreateMemberAuditFirmDetailsInfoMissing = "Info not sufficient to create the member audit.";

        //Update - Success
        public const string UpdateMemberAuditFirmDetailsSuccess = "Member audit firm details updated successfully.";
        public const string UpdateMemberAuditFirmDetailsInfoMissing = "Info not sufficient to update the member audit.";
        public const string UpdateNetworkFirmRequestApprovalSuccess = "NetworkFirm request approval updated successfully.";
        public const string UpdateNetworkFirmRequestApprovalInfoMissing = "Info is not sufficient to createNetwork Firm request";
        public const string UpdateNetworkFirmRequestSuccess = "There is no network request or network approval data found to update.";
        public const string UpdateNetworkFirmRequestInfoMissing = "Info is not sufficient to create NetworkFirm request";
        #endregion

        #region UserOnboarding
        //Create - Success
        public const string CreateBlukUserRequestSuccess = "User change request created successfully.";


        //Update - Success
        public const string UpdateBlukUserRequestSuccess = "User change request updated successfully.";

        //Not Found
        public const string UserChangeRequestNotFound = "User change request not found.";
        public const string PlanChangeRequesNotFound = "Plan change request not found.";
        public const string NoServiceLimitFoundForFirmId = "The given Firm Id there is no Service Limit to be found.";

        //Invaild
        public const string InvalidAuditFirmDetailsId = "Invalid AuditFirmDetailsId.";
        public const string UsersAlreadyExist = "User(s) already exists";
        public const string RequestIdOrCreatedUserIdEmpty = "Requiest Id or CreatedUserId is empty.";
        public const string NoDataInExcelMessage = "There is no data in the given excel";
        public const string InvalidHeaderFormat = "Invalid header format. Please ensure that the Excel file contains the correct headers.";
        public const string MissingWorksheet = "The uploaded Excel file does not contain the expected worksheet.";
        public const string ExcelFileEmptyOrNoData = "The uploaded Excel file is empty or does not contain data beyond headers.";

        #endregion

        #region AuditFirm
        //Create - Success
        public const string WorklistExists = "Audit firm details reapproval already exists.";
        public const string WorklistCreatedSuccessful = "Worklist added successfully.";
        public const string AuditFirmServiceCreated = "Audit Firm service created successfully.";
        public const string AuditFirmDetailsCreated = "AuditFirm details created successfully.";
        public const string RequestCreatedSuccessfully = "TandF Request Created Successfully";


        //Update - Success
        public const string AuditFirmBranchUpdateSuccessMessage = "AuditFirm branch updated successfully.";
        public const string AuditFirmRequestApprovalUpdated = "Audit Firm request approval updated successfully.";
        public const string WorklistUpdateSuccessful = "Worklist updated successfully.";
        public const string AuditFirmDetailsReapprovalUpdated = "Audit Firm Details Reapproval updated successfully.";
        public const string TandFRequestUpdated = "TandF Request Updated Successfully";
        public const string AuditFirmServiceUpdated = "Audit Firm service updated successfully.";

        //Create - Fail
        public const string WorklistCreatedFail = "Info is not sufficient to create onboard request form approval.";
        public const string RequestCreationFailed = "TandF Request Creation Failed";

        //Update - Fail 
        public const string AuditFirmBranchUpdateFailMessage = "AuditFirm branch updated failed.";
        public const string TandFRequestUpdateFailed = "TandF Request Updation Failed";


        //InfoNotSufficient
        public const string InsufficientInfoToCreateAuditFirmBranch = "Info is not sufficient to create audit firm branch.";
        public const string InsufficientInfoToCreateAuditFirmService = "Info is not sufficient to create audit firm service.";
        public const string InsufficientInfoToCreateAuditFirmDetails = "Info is not sufficient to create audit firm details.";
        public const string PendingApproval = "There is a pending approval for this audit firm request.";
        public const string NoRequestFound = "There is no audit firm request found for approval.";
        public const string InsufficientInfoAuditFirmRequestApproval = "Info is not sufficient to create audit firm request form approval.";
        public const string NoNetworkRequestData = "There is no network request data found to update.";
        public const string InsufficientInfoNetworkFirmRequest = "Info is not sufficient to create NetworkFirm request.";
        public const string InsufficientInfoUpdateAuditFirmRequestApproval = "Info is not sufficient to update audit firm request form approval.";
        public const string InsufficientInfoToCreateOnboardRequest = "Info is not sufficient to create onboard request form approval.";
        public const string InsufficientInfoToUpdateReapproval = "Info is not sufficient to update audit firm details reapproval.";
        public const string InsufficientInfoToUpdateBranch = "Info is not sufficient to update audit firm branch.";
        public const string InsufficientInfoToUpdateService = "Info is not sufficient to update audit firm service.";

        #endregion

        #region DataSeeding
        //Success
        public const string BulkInsertSuccessMessage = "Data inserted successfully. Total rows inserted: {0}.";
        public const string BatchBulkInsertdSuccessMessage = "Data inserted successfully. Total rows processed: {0}.";
        public const string DataRetrievedSuccessMessage = "Data retrieved successfully.";


        //Invaild
        public const string InvalidTableNameErrorMessage = "Invalid table name.";

        #endregion

        #region DateTimeConvertor
        //Success
        public const string ConvertionSuccessfull = " Date time conversion successful.";

        //Failed
        public const string ConvertionFailed = " Date time conversion failed.";
        public const string ConversionToUtcFailed = "Conversion to UTC failed.";

        #endregion

        #region ExcelCreation

        public const string FileLockedError = "Please close the Excel file to proceed with updating.";
        public const string FileLocked = "is locked for shared use";

        #endregion


    }
}

using Microsoft.ProjectServer.Client;
using Microsoft.SharePoint.Client;
using Microsoft.VisualBasic;
using System.Net;
using System.Security;


namespace ADATAuditProcessApp.Helper
{
    public class Constants
    {
        public const string CAROQUERY = "CARO_QID_005";
        public const string EmailSentPending = "Pending";

        public const int NetworkPrivilegeId = 8;

        //Master Eng Roles for Tb mail notific
        public const int EngagementManager = 9;
        public const int EngagementPartner = 1;


        public const int Pending = 1;
        public const int Draft = 7;

        public const int Approved = 3;
        public const int Closed = 6;

        public const int Initiated = 9;
        public const int Cancelled = 5;
        public const int Rejected = 4;

        public const int Internal = 1;

        //Accounting Standard
        public const int IndAs = 2;
        public const int AS = 1;

        //Eng type
        public const int SA = 1;
        public const int LR = 2;
        public const int QA = 3;
        public const int Tax = 4;
        public const int Certification = 5;
        public const int SPA = 6;



        //LegalStatus
        public const int Bank = 1;
        public const int NBFC = 2;
        public const int OnePerson = 5;
        public const int Small = 6;
        public const int ListedCompany = 8;
        public const int UnlistedPublicCompany = 9;
        public const int Private = 10;
        public const int LLP = 11;
        public const int Trust = 12;
        public const int OtherThanCorporate = 13;
        public const int AnyOther = 14;

        //LegalCategory
        public const int Category_CO = 1;
        //Category

        public const int EQCRCategory = 6;

        public const int SaveAsDraft = 7;

        public const int PIE = 1;
        public const int nonPIESmall = 2;
        public const int nonPIENormal = 3;
        public const int NonPIESMedium = 4;

        //Engagement Activity Type
        public const string Creation = "Creation";
        public const string Updation = "Updation";
        public const string Deletion = "Deletion";
        public const string Retrival = "Retrival";
        public const string Archival = "Archival";



        //Engagement Activity Status 
        public const string New = "New";
        public const string InProgress = "Inprogress";
        public const string Close = "Closed";

        //Section Category
        public const string part1 = "Part 1";
        public const string part2 = "Part 2";
        public const string Mandatory = "Mandatory";

        // Section Type
        public const string Document = "Document";
        public const string Database = "Part 1";

        //Risk Configurations
        public const string Add = "Add";
        public const string Update = "Update";

        //User Rights
        public const int Edit = 1;
        public const int Read = 2;

        //EngagementAuditFileConfigRoles
        public const int Preparer = 1;
        public const int PrimaryReviewer = 2;
        public const int Reviewer1 = 3;
        public const int Reviewer2 = 4;
        public const int Reviewer3 = 5;
        public const int Reviewer4 = 6;
        public const int EQCR_Reviewer1 = 7;
        public const int EQCR_Reviewer2 = 8;

        //UI Status

        public const int UIInProgress = 1;
        public const int UISubmit = 2;
        public const int UISendBack = 3;

        //RiskStep Status
        public const int NotStarted = 1;
        public const int IP = 2;
        public const int PR = 3;
        public const int R1 = 4;
        public const int R2 = 5;
        public const int R3 = 6;
        public const int R4 = 7;
        public const int IPEQCR1 = 8;
        public const int IPEQCR2 = 9;
        public const int Done = 10;
        public const int Completed = 11;
        public const int NotApplicable = 12;
        public const int Applicable = 13;
        public const int IPAR = 14;
        public const int Assign = 15;
        public const int Inprogress = 16;

        //category
        public const string Section = "Section";
        public const string ITPR = "ITPR";

        public const string Question = "Question";
        public const string Process = "Process";
        public const string AB = "AB";
        public const string QuestionTypeOriginating = "Originating";

        public const string EngBranchMappingRiskCategory = "Risk";

        //Review Request 
        public const string UAB = "UAB";
        public const string UP = "UP";
        public const string UC = "UC";
        public const string DI = "DI";
        public const string APAST = "APAST";
        public const string OET = "OE";
        public const string STA = "ST";
        public const string APA = "APA";
        public const string RAP = "RAP";
        public const string APAOE = "APAOE";
        public const string Risk = "Risk";
        public const string CHECKLIST = "CHECKLIST";
        public const string Checklist = "Checklist";
        public const string ASM = "ASMRC";

        public const string UAU = "UAU";
        public const string IKFA = "IKFA";
        public const string RAIT = "RAIT";

        public const string D_I = "D&I";

        public const string UitlUauapplicability = "UitlUauapplicability";
        public const string UitlKfaapplicability = "UitlKfaapplicability";
        public const string UitlRaitapplicability = "UitlRaitapplicability";

        public const string UIL = "UIL";

        // Custom Field Name
        public const string QuestionField = "Question";
        public const string ProcessField = "Process";
        public const string RiskField = "Risk";
        public const string ControlField = "Control";
        public const string IUCField = "IUC";
        public const string STField = "ST";
        public const string IPEField = "IPE";
        public const string ITPRUAUAField = "Understanding Application Universe";
        public const string ITPRIKFAField = "Identification of key Financial Application";
        public const string ITPRRAITField = "Risk Arising due to IT";

        // St conclusion 
        public const string Misstated = "Misstated";
        public const string NotMisstated = "NotMisstated";

        // Custom Field Action Type
        public const string Save = "Save";
        public const string Cancel = "Cancel";

        // Delete EngagementReviews Type
        public const string Request = "Request";
        public const string Response = "Response";

        // Review Comment Status
        public const int Open = 1;
        public const int close = 2;

        public const int Addressed = 4;
        public const int ReOpen = 5;
        public const int Verified = 6;

        //Origin
        public const string ADAT = "ADAT";

        public const string CHKLT = "CHKLT";

        //Risk Type 
        public const string Originated = "Originating";
        public const string Linked = "Linked";

        //Toast Messages
        public const int SuccessCode = 200;
        public const int BadRequestCode = 400;
        public const int InternalServerErrorCode = 500;
        public const int NotFoundCode = 404;



        //UpdateAuditFirmRequest
        public const string AFR_Update_Suc = "AFR_Update_Suc";
        public const string AFR_Update_Req_Notfound_Fail = "AFR_Update_Req_Notfound_Fail";
        public const string AFR_Update_Info_Fail = "AFR_Update_Info_Fail";
        public const string AFR_Update_Pending_Fail = "AFR_Update_Pend_Fail";
        public const string AFR_Update_No_Req_App_Fail = "AFR_Update_No_Req_Fail";
        public const string AFR_Update_Mail_Fail = "AFR_Update_Mail_Fail";



        //UpdateNetworkFirmRequest
        public const string NFR_Update_Notfound_Fail = "NFR_Update_Notfound_Fail";
        public const string NFR_Update_Info_Fail = "NFR_Update_Info_Fail";
        public const string NFR_Update_Suc = "NFR_Update_Suc";


        //CreateNetworkFirmRequest
        public const string NF_Create_Exist_Fail = "NF_Create_Exist_Fail";

        //CreateNetworkFirmRequestApproval
        public const string NFA_Create_Suc = "NFA_Create_Suc";
        public const string NFA_Create_Notfound_Fail = "NFA_Create_Notfound_Fail";
        public const string NFA_Create_Info_Fail = "NFA_Create_Info_Fail";


        //CreateUserRequestApprovalBulk
        public const string UserReq_Create_Req_Suc = "UserReq_Create_Req_Suc";

        //UpdateAuditFirmClientDetails
        public const string ACO_Update_Pend_Fail = "ACO_Update_Pend_Fail";
        public const string ACO_Update_Suc = "ACO_Update_Suc";

        //UpdateAuditFirmDetails
        public const string AFD_Update_ReAppr_Suc = "AFD_Update_ReAppr_Suc";
        public const string AFD_Update_Pend_Fail = "AFD_Update_Pend_Fail";
        public const string AFD_Update_Info_Fail = "AFD_Update_Info_Fail";

        //UpdateAuditFirmBranchesBulk
        public const string AFB_Update_Suc = "AFB_Update_Suc";
        public const string AFB_Update_Info_Fail = "AFB_Update_Info_Fail";

        //CreateAndUpdateAuditFirmServicesBulk
        public const string AFS_CreateAndUpdate_Upsert_Suc = "AFB_Update_Suc";
        public const string AFS_CreateAndUpdate_Info_Fail = "AFB_Update_Info_Fail";

        //CreateUserRequestBulk
        public const string UserReq_Create_Suc = "UserReq_Create_Suc";
        public const string UserReq_Create_Fail = "UserReq_Create_Fail";

        //UpdateUserRequestBulk
        public const string UserReq_Update_Req_Suc = "UserReq_Update_Req_Suc";

        //CreateOrUpdateAuditFirmClientDetail
        public const string ACO_CreateAndUpdate_Suc = "ACO_CreateAndUpdate_Suc";

        ////createOrUpdateEngagementDetails
        //public const string EOB_Create_Exist_Fail = "EOB_Create_Exist_Fail";
        //public const string EOB_Create_Pend_Fail = "EOB_Create_Pend_Fail";
        //public const string EOB_Create_Fail = "EOB_Create_Fail";

        //CreateEngagementDetailsWorklist
        public const string EOB_TA_AFCR_Create_Suc = "EOB_TA_AFCR_Create_Suc";
        public const string EOBR_Create_Suc = "EOBR_Create_Suc";
        public const string EOB_Create_Appr_Fail = "EOB_Create_Appr_Fail";

        //CreateOrUpdateEngReviewCommentRequest
        public const string EngRisk_Cre_Upd_Rev_Com_Req_Succ = "EngRisk_Cre_Upd_Rev_Com_Req_Succ";
        public const string EngRisk_Cre_Upd_Rev_Com_Req_Id_Miss_Fail = "EngRisk_Cre_Upd_Rev_Com_Req_Id_Miss_Fail";
        public const string EngRisk_Cre_Upd_Rev_Com_Req_Update_Succ = "EngRisk_Cre_Upd_Rev_Com_Req_Update_Succ";

        //CreateOrUpdateEngReviewCommentResponse

        public const string EngRisk_Cre_Upd_Rev_Com_Res_Succ = "EngRisk_Cre_Upd_Rev_Com_Res_Succ";
        public const string EngRisk_Cre_Upd_Rev_Com_Res_Update_Succ = "EngRisk_Cre_Upd_Rev_Com_Res_Update_Succ";

        //CreateOrUpdateRiskDetails

        public const string EngRisk_Cre_Upd_RiskDet_RiskId_Requ_Succ = "EngRisk_Cre_Upd_RiskDet_RiskId_Requ_Succ";
        public const string EngRisk_Cre_Upd_RiskDet_ProcessId_Requ_Succ = "EngRisk_Cre_Upd_RiskDet_ProcessId_Requ_Succ";
        public const string EngRisk_Cre_Upd_RommFlag_Cannot_Edit_Fail = "EngRisk_Cre_Upd_RommFlag_Cannot_Edit_Fail";

        //CreateEngagementAttachment
        public const string EngRisk_Cre_EngAttach_Cre_Workpaper_Succ = "EngRisk_Cre_EngAttach_Cre_Workpaper_Succ";

        public const string EngRisk_Cre_EngAttach_Cre_Workpaper_Fail = "EngRisk_Cre_EngAttach_Cre_Workpaper_Fail";



        //UpdateEngItemAssertionMapping

        public const string EngRisk_Upd_EngItemAsserMapp_Succ = "EngRisk_Upd_EngItemAsserMapp_Succ";
        public const string EngRisk_Upd_EngItemAsserMapp_Fail = "EngRisk_Upd_EngItemAsserMapp_Fail";

        //CreateEngIUC

        public const string EngRisk_Cre_IUC_Succ = "EngRisk_Cre_IUC_Succ";
        public const string EngRisk_Cre_IUC_Fail = "EngRisk_Cre_IUC_Fail";

        //CreateOrUpdateControlDetails

        public const string EngRisk_Cre_Upd_CtrlDet_Fail = "EngRisk_Cre_Upd_CtrlDet_Fail";

        //UpdateEngUab
        public const string EngRisk_Upd_EngUab_Fail = "EngRisk_Upd_EngUab_Fail";
        public const string EngRisk_Upd_EngUab_Error = "EngRisk_Upd_EngUab_Error";

        //UpdateEngUp

        public const string EngRisk_Upd_EngUp_Error = "EngRisk_Upd_EngUp_Error";
        public const string EngRisk_Upd_EngUp_Fail = "EngRisk_Upd_EngUp_Fail";

        //UpdateUCControlsStatus

        public const string EngRisk_Upd_UC_CtrlStatus_Succ = "EngRisk_Upd_UC_CtrlStatus_Succ";
        public const string EngRisk_Upd_UC_CtrlStatus_Fail = "EngRisk_Upd_UC_CtrlStatus_Fail";

        //SubmitUC

        public const string EngRisk_SubmitUC_Succ = "EngRisk_SubmitUC_Succ";

        //SubmitDI

        public const string EngRisk_SubmitDI_Succ = "EngRisk_SubmitDI_Succ";

        //UpdateStStatus

        public const string EngRisk_Upd_St_Status_Succ = "EngRisk_Upd_St_Status_Succ";
        public const string EngRisk_Upd_St_Status_Fail = "EngRisk_Upd_St_Status_Fail";
        //SubmitAPOE

        public const string EngRisk_SubmitAPOE_Succ = "EngRisk_SubmitAPOE_Succ";

        //SubmitAPST

        public const string EngRisk_SubmitAPST_Succ = "EngRisk_SubmitAPST_Succ";

        //  Sumbit APA 

        public const string EngRisk_SubmitAPA_Succ = "EngRisk_SubmitAPA_Succ";
        public const string EngRisk_SubmitAPA_Fail = "EngRisk_SubmitAPA_Fail";

        // Submit OE
        public const string EngRisk_SubmitOE_Succ = "EngRisk_SubmitOE_Succ";

        //Submit ST
        public const string EngRisk_SubmitST_Succ = "EngRisk_SubmitST_Succ";

        //CreateOrUpdateEngDI

        public const string EngRisk_Cre_Upd_EngDI_Fail = "EngRisk_Cre_Upd_EngDI_Fail";
        public const string EngRisk_Cre_Upd_EngDI_Complete_Success = "EngRisk_Cre_Upd_EngDI_Complete_Success";
        public const string EngRisk_Cre_Upd_EngDI_InProg_Success = "EngRisk_Cre_Upd_EngDI_InProg_Success";


        //ViewWorkPaper

        public const string EngRisk_View_Workpaper_Fail = "EngRisk_View_Workpaper_Fail";

        //UpdateEngApOE

        public const string EngRisk_Upd_APOE_Success = "EngRisk_Upd_APOE_Success";
        public const string EngRisk_Upd_APOE_Fail = "EngRisk_Upd_APOE_Fail";

        //UpdateEngApST

        public const string EngRisk_Upd_APST_Success = "EngRisk_Upd_APST_Success";
        public const string EngRisk_Upd_APST_Fail = "EngRisk_Upd_APST_Fail";


        //CreateEngIPE

        public const string EngRisk_Cre_IPE_Succ = "EngRisk_Cre_IPE_Succ";
        public const string EngRisk_Cre_IPE_Fail = "EngRisk_Cre_IPE_Fail";

        //UpdateEngApIPE

        public const string EngRisk_Upd_APIPE_Fail = "EngRisk_Upd_APIPE_Fail";
        public const string EngRisk_Upd_APIPE_Success = "EngRisk_Upd_APIPE_Success";

        //Submit APA ST

        public const string EngRisk_Submit_APAST_Fail = "EngRisk_Submit_APAST_Fail";

        // Design and Implementation Testing
        public const string Effective = "Effective";
        public const string NotEffective = "Not Effective";

        //Branch Types

        public const int HeadOffice = 1;
        public const int Branch_Division = 2;
        public const int Subsidiary = 3;
        public const int SAType = 4;
        public const int CFSType = 5;
        public const string SACType = "Standalone Consolidation";
        public const string CFSCType = "Consolidation Finacial Statment";

        //UpsertEngagementBranchDetails

        public const string EOB_Upsert_Branch_Fail = "EOB_Upsert_Branch_Fail";
        public const string EOB_Upsert_Branch_Add_Succ = "EOB_Upsert_Branch_Add_Succ";
        public const string EOB_Upsert_Branch_Upd_Succ = "EOB_Upsert_Branch_Upd_Succ";
        public const string EOB_Upsert_Branch_Rem_Succ = "EOB_Upsert_Branch_Rem_Succ";
        public const string EOB_Upsert_Branch_Succ = "EOB_Upsert_Branch_Succ";


        //UpdateEngOE

        public const string EngRisk_Upd_OE_Success = "EngRisk_Upd_OE_Success";
        public const string EngRisk_Upd_OE_Fail = "EngRisk_Upd_OE_Fail";

        // UpdateEngST
        public const string EngRisk_Upd_ST_Success = "EngRisk_Upd_ST_Success";
        public const string EngRisk_Upd_ST_Fail = "EngRisk_Upd_ST_Fail";

        // Review comments deletion

        public const string EngRisk_Rev_com_delete_succ = "EngRisk_Rev_com_delete_succ";
        public const string EngRisk_Rev_com_delete_fail = "EngRisk_Rev_com_delete_fail";
        public const string EngRisk_Rev_com_Status_succ = "EngRisk_Rev_com_Status_succ";
        public const string EngRisk_Rev_com_Status_fail = "EngRisk_Rev_com_Status_fail";

        //Not Found Eng Details 

        public const string Eng_Details_Not_Found = "Eng_Details_Not_Found";
        public const int NoStatus = 0;

        //createOrUpdateEngagementDetails
        public const string EOB_Create_Exist_Fail = "EOB_Create_Exist_Fail";
        public const string EOB_Create_Pend_Fail = "EOB_Create_Pend_Fail";
        public const string EOB_Create_Fail = "EOB_Create_Fail";
        public const string EOB_Create_Suc = "EOB_Create_Suc";
        public const string EOB_Create_Sub_Suc = "EOB_Create_Sub_Suc";
        public const string EOB_Create_Cancel_Suc = "EOB_Create_Can_Suc";
        public const string EOB_Create_SendBack_Suc = "EOB_Create_SendBack_Suc";
        public const string EOB_Create_Drafted_Suc = "EOB_Create_Drafted_Suc";


        //constants for UITL ItemID and ItemCategory
        public const string ITItemCategory = "ITPR";
        public const string ItemCategory = "Section";
        public const string ITPRItemId = "1800000";


        //ITPR 

        public const string ITPR_UAU_Sav_Succ = "ITPR_UAU_Sav_Succ";
        public const string ITPR_MoveIKFA_Succ = "ITPR_MoveIKFA_Succ";



        //TB
        public const string TB_Setup_Status = "SETUP";
        public const string TB_Process_Status = "PROCESS";
        public const string TB_SA_Status = "SA";
        public const string TB_CFS_Status = "CFS";
        public const string TB_TestingSheetGenerated_Status = "TSG";
        public const string TB_PAPGenerated_Status = "PAP";
        public const string TB_CAPGenerated_Status = "CAP";


        //TB Master Status
        public const int TBNotStarted = 1;
        public const int TBInProgress = 2;
        public const int TBCompleted = 3;

        public const string TBStatusNotStarted = "Not Started";
        public const string TBStatusINProgress = "In Progress";
        public const string TBStatusCompleted = "Completed";

        // Risk Classification
        public const int Normal = 1;
        public const int SignificantMedium = 2;
        public const int SignificantHigh = 3;

        //Client Version 
        public const int VersionOne = 1;

        // DateFormat
        public const string FormattedDateString = "dd-MM-yyyy";

        public const string ClientreqId = "CT4400001";



        public const string AdatOrgin = "ADAT";
        public const string Null = "NULL";

        public const string Pan = "pan";
        public const string GSTN = "gstn";
        public const string RegNum = "regnum";
        public const string ChangeRequest = "ChangeRequest";

        //Risk process 
        public const string ALLUPC100 = "ALL-UPC-100";
    }

    public class EngagementOnbTypes
    {
        public const int Rollforward = 2;
        public const int Remediation = 3;
        public const int Restatement = 4;
    }

    public class EngagementTeamUsersStatus
    {
        public const int Active = 1;
        public const int InActive = 2;
    }

    public class ClientOnBoardingConstant
    {
        public const string EmailSentPending = "Pending";
        public const int NetworkPrivilegeId = 8;
    }

    public class NetworkConstant
    {
        public const string NetworkFirmRequestId = "NF11000001";
    }

    public class ITPRConstant
    {
        //IT Element 
        public const string Application = "Application";
        public const string Database = "Database";
        public const string Network = "Network";
        public const string OperatingSystem = "Operating System";
        public const string PhysicalSecurity = "PhysicalSecurity";

        //IT Doamin  
        public const string AccessSecurity = "Access Security";
        public const string ProgramChanges = "Program Changes";
        public const string ProgramDevelopment = "Program Development";
        public const string DCNetworkOperations = "Data Center and Network Operations";

        //MoveITPR
        public const string Itpr = "ITPR";
        public const string ItprRiskCategory = "Process";
        public const string ItprRiskType = "Originating";
        public const string IsEngeRiskExists = "Existing Engagement Risk found.";
        public const string QuestionCategory = "PROCESS";
        public static readonly string[] RiskProcesses = { "UP", "UC", "DI", "APAOE", "APA", "OE" };
    }
    public class EngagementPlaceHolders
    {
        public const string EngagementCode = "{EngagementCode}";
        public const string BranchCode = "{BranchCode}";
        public const string FirmCode = "{firmCode}";
        public const string AuditRequestId = "{auditRequestId}";
        public const string RequestId = "{requestid}";
        public const string Status = "{status}";
        public const string Email_RequestId = "*RequestID*";
        public const string Success = "success";
        public const string App_Status = "{StatusName}";
        public const string CellAddress = "{cell.Address}";
        public const string ExceedPlan = "{exceededPlan}";
        public const string AuditClientRequestId = "{AuditClientRequestId}";
        public const string Auditclientreq = "{auditclientreq}";
        public const string AuditFirmCode = "{AuditFirmCode}";
        public const string ContactPersonName = "{ContactPersonName}";
    }

    public class DocumentType
    {
        public const string TBBR = "TBBR";
        public const string TBSACONS = "TBSACONS";
        public const string TBSACAP = "TBSACAP";
        public const string TBSUB = "TBSUB";
        public const string TBCFS = "TBCFS";
        public const string TBCFSCAP = "TBCFSCAP";
        public const string TBHO = "TBHO";
        public const string TBPAP = "TBPAP";
        public const string TBST = "TBST";
    }

    public class SaConficDetailsRiskStep
    {
        public const string PAP = "PAP";
        public const string ST = "ST";
        public const string BR = "BR";
        public const string SUB = "SUB";
        public const string SACONS = "SACONS";
        public const string CFS = "CFS";
    }
    public class ConsolidationConstants
    {
        // File names
        public const string SAFileName = "Concluding analytical procedures Standalone.xlsx";
        public const string CFSFileName = "Consolidated_Trial Balance(CFS).xlsx";
        public const string ConsSAFileName = "Trial Balance - Consolidated - SA.xlsx";
        public const string SABranchLocation = "Standalone Consolidation - Trial Balance ";
        public const string CFSBranchLocation = "Consolidation Financial Statements(CFS) - Trial Balance";

        // Messages
        public const string SuccessTrigger = "Success: ";
        public const string FailureTrigger = "Failure: ";
        public const string Exception = "Exception:";
        public const string SuccessStaus = "Success";
        public const string ConsolidationURLNotProvided = "Consolidation URL not provided";

        // Response status
        public const string ResSuccess = "success";

        // Error messages
        public const string BranchDetailsNotFound = "Branch details not found for branch code: ";
        public const string InvalidBranchCodeForFile = "Invalid branch code for file: ";
        public const string HeadOfficeNotFound = "Head office branch code not found for the given engagement code:{EngagementCode}";

    }
    public class RealTimeRequetsTypeConstants
    {
        //RealTime Requets Type
        public const string USOB = "USOB";
        public const string USOBPLG = "USOBPLG";
        public const string USOFF = "USOFF";
        public const string AFO = "AFO";
        public const string AFOUP = "AFOUP";
        public const string AFCO = "AFCO";
    }


    public class StatusConstants
    {
        public const string NewState = "New";
        public const string PendingState = "Pending";
        public const string CompletedState = "Completed";
        public const string ErrorState = "Error";
    }
    public class CustomFieldEndName
    {
        public const string Control = "C";
        public const string Risk = "R";
    }

    public class AuditfirmStatusConstants
    {
        //AuditfirmStatus
        public const int Onboarding = 1;
        public const int Offboarded = 2;

    }
    public class AdminIdConstants
    {
        public const int FirmAdminId = 2;
        public const int AuditFirmUserAdmin = 3;
        public const int ClientEngagementAdmin = 5;

    }
    public class Designation
    {
        public const int Partner = 2; //ApprovalPartner
        public const int Manager = 2;
        public const int Managing_partner = 1;

    }

    public class User_status
    {
        //User_status
        public const int Active = 1;
        public const int Inactive = 2;
        public const int Mark_for_Changes = 3;
        public const int Mark_for_Offboarding = 4;
        public const int Offboarded = 5;

        public const int Pending = 1;
        public const int Draft = 7;
        public const int Approved = 3;
        public const int Closed = 8;
        public const int Initiated = 9;
        public const int Cancelled = 5;
        public const int Rejected = 4;
        public const int Internal = 1;
        public const int Expired = 4;
        public const int Expiring_Soon = 5;

    }
    public class CreateUserRequestApprovalBulkConstants
    {
        public const string User = "User";
        public const string AF = "AF";
        public const string Bulk = "Bulk";
        public const int FirmAdmin = 2;
        public const int ClientandEngagementAdmin = 5;
        public const string NF = "NF";
    }

    public class ServiceIdConstants
    {
        public const int PlanAServiceId = 1;
        public const int PlanBServiceId = 2;
        public const int PlanCServiceId = 3;
    }
    public class CreateOrUpdatePlanChangeRequestApprovalConstants
    {
        public const string Offboarding = "Offboarding";
        public const string Planchangerequest = "Planchangerequest";
        public const string OffBoard = "OffBoard";
        public const string ChangeRequest = "ChangeRequest";
    }
    public class PlansConstants
    {
        public const string PlanA_PlanB = "Plan A and Plan B";
        public const string Planc = "Plan C";
        public const string PlanA = "Plan A";
        public const string PlanB = "Plan B";
        public const string ADAT = "ADAT";
    }
    public class Approval_Status
    {
        public const int Pending = 1;
        public const int SentBack = 2;
        public const int Approved = 3;
        public const int Rejected = 4;
        public const int Cancelled = 5;
        public const int OnHold = 6;
        public const int Draft = 7;
        public const int Closed = 8;
        public const int Initiated = 9;
        public const int Last_Approval_Status = 2;
    }
    public class EngagementConstants
    {
        public const string ListUpdateSuccess = "List Updated";
        public const string ListUpdateFailure = "List Updation failed";
    }
    public class RiskConstants
    {
        public const string EngRisk_UC_Ctr_Not_Found = "Minimum one control is required to proceed";
        public const string EngRisk_UC_Ctr_Status_Fail = "Control status should be either not applicable or assign";
        public const string EngRisk_UC_Iuc_Not_Found = "Minimum one iuc is required to proceed";
        public const string EngRisk_UC_Iuc_Status_Fail = "IUC status should be either not applicable or assign";
        public const string EngRisk_ST_Ipe_Not_Found = "Minimum one IPE is required to proceed";
        public const string Risk_Ctr_All_Assign = "All the branches should be mapped atleast one assignable control";
    }
    public class StConstants
    {
        public const string EngRisk_ST_Not_Found = "Minimum one ST is required to proceed";
        public const string EngRisk_ST_Status_Fail = "ST status should be either not applicable or assign";
    }
    public class UpdateAuditFirmClientSetUpConstants
    {
        public const string Spec_client = "Specified client is not found";
        public const string Spec_firm = "Specified firm is not found";

    }

    public class ExcelColorDesign
    {
        public const string FontName = "Verdana";
        public const string CellsBgColor = "#002C6E";
        public const string CellsFontColor = "#FFFFFF";
        public const string BorderColor = "#000000";
        public const int FontSize = 9;
    }

    public class ExcelBulkValidation
    {
        public const string RowNo = "RowNo";
        public const string FieldName = "FieldName";
        public const string FieldValue = "FieldValue";
        public const string Discrepancy = "Discrepancy";
    }
    public class ExcelDiscrepancy
    {
        public const string EmptyRows = "Empty row(s) exists";
        public const string EmptyCells = "Empty cell(s) found";
        public const string DuplicateEmailinExcel = "Duplicate Email in Excel";
        public const string DuplicateEmailinDB = "Duplicate Email in DB";
        public const string DuplicateEmailinUserreq = "Duplicate Email in User Requests";
        public const string DuplicatePhoneinExcel = "Duplicate Phone in Excel";
        public const string DuplicatePhoneinDB = "Duplicate Phone in DB";
        public const string DuplicatePhoneinUserreq = "Duplicate Phone in User Requests";
        public const string DuplicateInitialinExcel = "Duplicate Initials in Excel";
        public const string DuplicateInitialinDB = "Duplicate Initials in DB";
        public const string DuplicateInitialinUserreq = "Duplicate Initials in User Requests";
        public const string HeaderFormatInvalId = "Invalid header format.";

    }
    public class ExcelConstants
    {
        public const string RowFieldName = "Entire Row";
        public const string EmailFieldName = "Email";
        public const string PhoneFieldName = "Phone";
        public const string InitialFieldName = "Initials";
        public const string HeaderFieldName = "Header";
    }

    public class SignOffConstants
    {
        public const int StatusOpenComment = 0;
        public const int StatusClosedComment = 1;
    }

    public class SectionRules
    {
        public const string Rule = "rule";
        public const string RuleCaro = "CARO";
        public const string RuleComAct = "COM_ACT";
        public const string RuleEqcr = "EQCR";
        public const string RuleFa = "FA";
        public const string RuleIcfr = "ICFR";
        public const string RuleJa = "JA";
        public const string RuleMar = "MAR";
        public const string RuleOET = "OE_SCOPE";
    }

    public class TandFAdminStausConstants
    {

        public const int Closed = 8;
    }
    public class PlanChangeConstants
    {
        public const string Offboarding = "Offboarding";
        public const string Planchangerequest = "Planchangerequest";
        public const string OffBoard = "OffBoard";
        public const string ChangeRequest = "ChangeRequest";
    }

    public class SharePointConstants
    {
        public const string UserplanchangeURL = "UserplanchangeURL";
    }

    public class LevelConstants
    {
        public const int Level1 = 1;
        public const int Level2 = 2;
    }


    public class ReviewCommentsModuleKey
    {
        public const string AB = "AB";
        public const string RiskAB = "RiskUab"; // Risk associated with AB
        public const string Process = "Process";
        public const string RiskProcess = "RiskUp"; // Risk associated with the process
        public const string Controls = "Controls"; // Controls
        public const string IUC = "IUC"; // Controle sub module values
        public const string DI = "DI";
        public const string OE = "OE";
        public const string ST = "ST";
        public const string APAOE = "APAOE";
        public const string APAST = "APAST";
        public const string IPE = "IPE";
        public const string ABModuleName = "AB Questions"; // AB Module Display Name
        public const string RiskName = "Risks"; // Risk Display Name
        public const string ProcessModuleName = "Process"; // Process Module Display Name
        public const string ControlsModuleName = "Controls"; // Controls Module Display Name
        public const string IUCModuleName = "IUCs"; // IUC - UC Submodule Display Name
        public const string STPModuleName = "STPs"; // APAST - STP Main Module Display Name
        public const string IPESubModuleName = "IPEs"; // APAST -IPE Submodule Display Name
    }


    public class EngagementPage
    {
        public const int EngagementBranch = 4;
        public const int EngagementTeam = 5;
        public const int EngagementAFC = 6;
        public const int EngagementReviewPage = 7;

    }
    public class EngagementApprovalLevel
    {
        public const int Level1 = 1;
        public const int Level2 = 2;
    }

    public class FirmIdentifiers
    {
        public const string AuditFirmId = "AF1100001";
        public const string NetworkFirmId = "NF1100001";
    }

    public class UserOnBoardIdentifiers
    {
        public const string UserRequestId = "UR3300001";
    }

    public class FirmMasterService
    {
        public const int ADAT = 1;
    }
    public class EngagementSTAdditionFactor
    {
        public const int NA = 1;
        public const int EOMP = 2;
        public const int TCWG = 3;
    }
    public class ASMExcelConstants
    {
        public const string ASMControls = "ASM - Controls";
        public const string ASMMisstatements = "ASM - Misstatements";
        public const string ASMTCWGCommunication = "ASM - TCWG Communication";
        public const string ASMEmphasisofMatter = "ASM - Emphasis of Matter";

        //Headline
        public const string ASMHeading1 = "ASM Section Heading - Deficiencies noted in Internal Control in the audit process,also required to be communicated to the Management/ TCWG :";
        public const string ASMHeading2 = "ASM Section Heading - Misstatements noted when performing substantive testing procedures :";
        public const string ASMHeading3 = "ASM Section Heading - Items identified for communication to TCWG when performing substantive testing:";
        public const string ASMHeading4 = "ASM Section Heading - Items identified for Emphasis of Matter when performing substantive testing :";

        //Sheet type
        public const int StMisstated = 1;
        public const int StTCWG = 2;
        public const int StEOP = 3;

        //Font details
        public const string FontName = "Verdana";
        public const string HeaderCellBgColor = "#0070C0";
        public const string HeaderCellFontColor = "#FFFFFF";
        public const string HeaderCellBorderColor = "#000000";
        public const string CellBgColor = "#D9D9D9";
        public const string HeadlineFontColor = "#0070C0";
        //public const string CellBorderColor = "#000000";

        //Header names
        public const string Title = "Title";
        public const string RiskDescription = "Description of risk of material misstatement";
        public const string AccountBalance = "Account balance";
        public const string Assertions = "Assertions";
        public const string Fraud = "Due to Fraud";
        public const string UpWorkpaper = "WP Reference for UP";
        public const string ControlName = "Name";
        public const string ControlDescription = "Description of control activity";
        public const string ControlOwner = "Control performed by";
        public const string Automated = "Automated";
        public const string Frequency = "Frequency";
        public const string RiskAssociated = "Risk Associated with control";
        public const string DiConclusion = "Conclusion on Testing D&I (Effective / InEffective)";
        public const string DiWorkpaper = "WP Reference for D&I";
        public const string OEConclusion = "Conclusion on Testing Operating effectiveness of controls (Effective / InEffective)";
        public const string OEWorkpaper = "WP Reference for OE";
        public const string STDescription = "Substantive testing procedure";
        public const string STWorkpaper = "WP Document Reference for ST";
        public const string STConclusion = "\"Conclusion on substantive testing\\r\\n(Misstated / Not Misstated (with option :  \\\"To consider for communication with Management / TCWG\\\" /\\\"To consider for inclusion as an Emphasis of Matter in the Audit Report\\\"/ \\\"No further action required for substantive testing\\\"))\"";

        public const string FileName = "Audit Summary Memerandum.xlsx";
    }

    public class DataSeedingConstants
    {
        public const string BasePackSectionConfigTable = "Master_AF_BasePackSectionConfig";
        public const string ConSectionExclusionConfigTable = "Master_AF_ConSectionExclusionConfig";
        public const string GenSectionExclusionConfigTable = "Master_AF_GenSectionExclusionConfig";
        public const string BasepackSectionDetailsConfigTable = "Master_AF_BasepackSectionDetailsConfig";
        public const string DataSeedSuccessStatus = "Success";
    }

    public class Consumptionlimit
    {
        public const int NoServiceLimitFound = 0;
        public const int limitexceeded = 1;
        public const int limitswithinbounds = 2;
    }

    public class SPWorkPaperColumns
    {
        public const string Section = "Section";
        public const string SubSection = "SubSection";
        public const string DocumentNumber = "Document_x0020_Number";
    }
    public class UCExcelConstants
    {
        public const string UAB = "Understanding account balance";
        public const string UPUC = "Understanding process & control";
        public const string EngCode = "Engagement code:";
        public const string AuditEndYear = "Audit for the year ended ";

        //font
        public const string Verdana = "Verdana";
        public const string CellFontColor = "#0070C0";
        public const string SectionName = "Section Name:";
        public const string UABStep = "Step: Understanding the account balance";
        public const string AuditorMisstatements = "The auditor is required to assess the risk of material misstatements when performing their audits. In identifying the risk of material misstatements, the auditor understands the account balance and the internal control process relating to such account balance to identify risk factors that may be noted when gaining such understanding. For the identified risk factors, the auditor shall identify the risk of material misstatement, the account balances and assertions impacted by such risk and plan and perform control testing and substantive procedures to mitigate such risk. The auditor is required to document the response given for each of the understanding below. The auditor can also add any additional questions relating to understanding the account balance, add risks that are not previously identified below, based on the facts and circumstances applicable to the audit engagement.";
        public const string AuditorMisstatementNotes = "\r\n Note- Confirm the summary of the discussion of understanding of the account balance along with the process and controls in writing (via e-mail) with the Entity personnel by sharing the details of such discussion with them and include the e-mail copy as an audit evidence for the discussions held. In case the process notes are provided by the Entity, in such case minutes of discussion of the account balance should be maintained as part of audit documentation along with copies of such process notes.";
        public const string AuditorMisstatementCellBgColor = "#D9D9D9";
        public const string AuditorMisstatementBorderColor = "#000000";
        public const string ProcessID = "Process ID";
        public const string ProcessName = "Process Name";
        public const string ProcessIDFontColor = "#FFFFFF";
        public const string ProcessIDBgColor = "#73AF00";

        public const string RiskId = "Risk ID";
        public const string RiskDescription = "Description of risk";
        public const string FSLevelItem = "FS Level assigned to (GL Description/FS Notes/FS Lines)";
        public const string Branch = "Branch/ Division/Unit \r\n(applicable to HO, if left blank or unless stated otherwise)";
        public const string Assertion = "Assertion Classification List";
        public const string RiskMisstatement = "Whether risk of material misstatement (Yes/No)";
        public const string Justification = "Justification if the risk is not a risk of material misstatement";
        public const string Fraud = "Due to Fraud";
        public const string ControlID = "Control ID";
        public const string ControlDes = "Control activity identified";
        public const string Nature = "Nature of Control (Manual/ Review / Automated/ Semi-Automated)";
        public const string Automate = "Relevant IT System\r\n(Automated/ Semi-automated Controls)";
        public const string Frequency = "Control frequency";
        public const string Owner = "Control performed by\r\n(Name and designation all - preparer, reviewer/ approver)";
        public const string IUCID = "IUC ID";
        public const string IUCDes = "Information Used In Control (IUC)";
        public const string IUCSource = "Whether IUC is system generated or manual";

        public const string RiskBgColor = "#002C6E";
        public const string QuestionID = "Question ID";
        public const string QuestionName = "Question Name";

    }

    public class TimeZoneConstants
    {
        public const string GMT_STANDARD_TIME = "gmt standard time";
        public const string CENTRAL_STANDARD_TIME = "central standard time";
        public const string MOUNTAIN_STANDARD_TIME = "mountain standard time";
        public const string EASTERN_STANDARD_TIME = "eastern standard time";
        public const string MEXICO_STANDARD_TIME = "mexico standard time";
        public const string INDIA_STANDARD_TIME = "india standard time";
        public const string MEXICO_STANDARD_TIME2 = "mexico standard time 2";
    }

}

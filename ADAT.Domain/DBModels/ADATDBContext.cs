using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ADAT.Domain.DBModels;

public partial class ADATDBContext : DbContext
{
    public ADATDBContext(DbContextOptions<ADATDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdatdesignationPrivilege> AdatdesignationPrivileges { get; set; }

    public virtual DbSet<AggregateView> AggregateViews { get; set; }

    public virtual DbSet<Aptickmark> Aptickmarks { get; set; }

    public virtual DbSet<AuditClientTrialInfo> AuditClientTrialInfos { get; set; }

    public virtual DbSet<AuditEngagementTrialInfo> AuditEngagementTrialInfos { get; set; }

    public virtual DbSet<AuditFirmBranch> AuditFirmBranches { get; set; }

    public virtual DbSet<AuditFirmClientDetail> AuditFirmClientDetails { get; set; }

    public virtual DbSet<AuditFirmClientDetailsApproval> AuditFirmClientDetailsApprovals { get; set; }

    public virtual DbSet<AuditFirmClientDetailsSecondaryIndustry> AuditFirmClientDetailsSecondaryIndustries { get; set; }

    public virtual DbSet<AuditFirmClientDetailsWorklist> AuditFirmClientDetailsWorklists { get; set; }

    public virtual DbSet<AuditFirmDetail> AuditFirmDetails { get; set; }

    public virtual DbSet<AuditFirmDetailsReApprovalWorklist> AuditFirmDetailsReApprovalWorklists { get; set; }

    public virtual DbSet<AuditFirmDetailsReapproval> AuditFirmDetailsReapprovals { get; set; }

    public virtual DbSet<AuditFirmRequest> AuditFirmRequests { get; set; }

    public virtual DbSet<AuditFirmRequestApproval> AuditFirmRequestApprovals { get; set; }

    public virtual DbSet<AuditFirmService> AuditFirmServices { get; set; }

    public virtual DbSet<AuditFirmTrialInfo> AuditFirmTrialInfos { get; set; }

    public virtual DbSet<AuditUserTrailInfo> AuditUserTrailInfos { get; set; }

    public virtual DbSet<Captickmark> Captickmarks { get; set; }

    public virtual DbSet<ConsolidatedView> ConsolidatedViews { get; set; }

    public virtual DbSet<DataSeedLog> DataSeedLogs { get; set; }

    public virtual DbSet<DetailsView> DetailsViews { get; set; }

    public virtual DbSet<EmailNotification> EmailNotifications { get; set; }

    public virtual DbSet<EmailTemplate> EmailTemplates { get; set; }

    public virtual DbSet<EngTbmapping> EngTbmappings { get; set; }

    public virtual DbSet<EngagementActivity> EngagementActivities { get; set; }

    public virtual DbSet<EngagementAfDocumentAccess> EngagementAfDocumentAccesses { get; set; }

    public virtual DbSet<EngagementAfDocumentAllocation> EngagementAfDocumentAllocations { get; set; }

    public virtual DbSet<EngagementAfSectionAllocation> EngagementAfSectionAllocations { get; set; }

    public virtual DbSet<EngagementAfSectionConfig> EngagementAfSectionConfigs { get; set; }

    public virtual DbSet<EngagementAfSectionDetailsAllocation> EngagementAfSectionDetailsAllocations { get; set; }

    public virtual DbSet<EngagementAfSectionDetailsConfig> EngagementAfSectionDetailsConfigs { get; set; }

    public virtual DbSet<EngagementAfSignOffDetail> EngagementAfSignOffDetails { get; set; }

    public virtual DbSet<EngagementAfSignOffDiscrepancy> EngagementAfSignOffDiscrepancies { get; set; }

    public virtual DbSet<EngagementAfSingOffClosedComment> EngagementAfSingOffClosedComments { get; set; }

    public virtual DbSet<EngagementAfSingOffOpenComment> EngagementAfSingOffOpenComments { get; set; }

    public virtual DbSet<EngagementApIpe> EngagementApIpes { get; set; }

    public virtual DbSet<EngagementApIpedetail> EngagementApIpedetails { get; set; }

    public virtual DbSet<EngagementApOeDetail> EngagementApOeDetails { get; set; }

    public virtual DbSet<EngagementApSt> EngagementApSts { get; set; }

    public virtual DbSet<EngagementApStDetail> EngagementApStDetails { get; set; }

    public virtual DbSet<EngagementAssertionMapping> EngagementAssertionMappings { get; set; }

    public virtual DbSet<EngagementBranchDetail> EngagementBranchDetails { get; set; }

    public virtual DbSet<EngagementBranchMapping> EngagementBranchMappings { get; set; }

    public virtual DbSet<EngagementChecklistResponse> EngagementChecklistResponses { get; set; }

    public virtual DbSet<EngagementChecklistStatus> EngagementChecklistStatuses { get; set; }

    public virtual DbSet<EngagementControl> EngagementControls { get; set; }

    public virtual DbSet<EngagementControlDetail> EngagementControlDetails { get; set; }

    public virtual DbSet<EngagementDetail> EngagementDetails { get; set; }

    public virtual DbSet<EngagementDetailsWorklist> EngagementDetailsWorklists { get; set; }

    public virtual DbSet<EngagementDi> EngagementDis { get; set; }

    public virtual DbSet<EngagementErrorLog> EngagementErrorLogs { get; set; }

    public virtual DbSet<EngagementIkfa> EngagementIkfas { get; set; }

    public virtual DbSet<EngagementItemAssertionMapping> EngagementItemAssertionMappings { get; set; }

    public virtual DbSet<EngagementItprelement> EngagementItprelements { get; set; }

    public virtual DbSet<EngagementIuc> EngagementIucs { get; set; }

    public virtual DbSet<EngagementIucDetail> EngagementIucDetails { get; set; }

    public virtual DbSet<EngagementMappingCtrlBranch> EngagementMappingCtrlBranches { get; set; }

    public virtual DbSet<EngagementMappingRiskBranch> EngagementMappingRiskBranches { get; set; }

    public virtual DbSet<EngagementOetDetail> EngagementOetDetails { get; set; }

    public virtual DbSet<EngagementRait> EngagementRaits { get; set; }

    public virtual DbSet<EngagementReviewCommentRequest> EngagementReviewCommentRequests { get; set; }

    public virtual DbSet<EngagementReviewCommentResponse> EngagementReviewCommentResponses { get; set; }

    public virtual DbSet<EngagementRisk> EngagementRisks { get; set; }

    public virtual DbSet<EngagementRiskConfiguration> EngagementRiskConfigurations { get; set; }

    public virtual DbSet<EngagementRiskControlFrequency> EngagementRiskControlFrequencies { get; set; }

    public virtual DbSet<EngagementRiskDetail> EngagementRiskDetails { get; set; }

    public virtual DbSet<EngagementRiskMappedApplicationToBusiness> EngagementRiskMappedApplicationToBusinesses { get; set; }

    public virtual DbSet<EngagementRiskStatus> EngagementRiskStatuses { get; set; }

    public virtual DbSet<EngagementRiskSubmissionStatus> EngagementRiskSubmissionStatuses { get; set; }

    public virtual DbSet<EngagementRiskUau> EngagementRiskUaus { get; set; }

    public virtual DbSet<EngagementSpActivity> EngagementSpActivities { get; set; }

    public virtual DbSet<EngagementStdetail> EngagementStdetails { get; set; }

    public virtual DbSet<EngagementTeamDetail> EngagementTeamDetails { get; set; }

    public virtual DbSet<EngagementUabUp> EngagementUabUps { get; set; }

    public virtual DbSet<EngagementWorkPaperAttachment> EngagementWorkPaperAttachments { get; set; }

    public virtual DbSet<ErrorLog> ErrorLogs { get; set; }

    public virtual DbSet<ExternalUserAzureAdcreation> ExternalUserAzureAdcreations { get; set; }

    public virtual DbSet<ExternalUserSharePointAccess> ExternalUserSharePointAccesses { get; set; }

    public virtual DbSet<FirmUserRequest> FirmUserRequests { get; set; }

    public virtual DbSet<FslinesView> FslinesViews { get; set; }

    public virtual DbSet<FsnotesView> FsnotesViews { get; set; }

    public virtual DbSet<GroupingView> GroupingViews { get; set; }

    public virtual DbSet<JournalEntry> JournalEntries { get; set; }

    public virtual DbSet<MappingAccountingStandardsCountry> MappingAccountingStandardsCountries { get; set; }

    public virtual DbSet<MappingAuditingStandardsAccountingStandard> MappingAuditingStandardsAccountingStandards { get; set; }

    public virtual DbSet<MappingEngagementRolesDesignation> MappingEngagementRolesDesignations { get; set; }

    public virtual DbSet<MappingEngagementTypeAccountingStandard> MappingEngagementTypeAccountingStandards { get; set; }

    public virtual DbSet<MappingLegalStatusAccountingStandard> MappingLegalStatusAccountingStandards { get; set; }

    public virtual DbSet<MasterAfBasePack> MasterAfBasePacks { get; set; }

    public virtual DbSet<MasterAfBasePackSectionConfig> MasterAfBasePackSectionConfigs { get; set; }

    public virtual DbSet<MasterAfBasePackSectionDetailsConfig> MasterAfBasePackSectionDetailsConfigs { get; set; }

    public virtual DbSet<MasterAfConSectionExclusionConfig> MasterAfConSectionExclusionConfigs { get; set; }

    public virtual DbSet<MasterAfCtrlRelConfig> MasterAfCtrlRelConfigs { get; set; }

    public virtual DbSet<MasterAfExclusionRule> MasterAfExclusionRules { get; set; }

    public virtual DbSet<MasterAfGenSectionExclusionConfig> MasterAfGenSectionExclusionConfigs { get; set; }

    public virtual DbSet<MasterAfSectionRuleType> MasterAfSectionRuleTypes { get; set; }

    public virtual DbSet<MasterApplicableAccountingStandard> MasterApplicableAccountingStandards { get; set; }

    public virtual DbSet<MasterApplicableAuditingStandard> MasterApplicableAuditingStandards { get; set; }

    public virtual DbSet<MasterApprovalStatus> MasterApprovalStatuses { get; set; }

    public virtual DbSet<MasterAssertion> MasterAssertions { get; set; }

    public virtual DbSet<MasterAuditFirmClientStatus> MasterAuditFirmClientStatuses { get; set; }

    public virtual DbSet<MasterAuditfirmStatus> MasterAuditfirmStatuses { get; set; }

    public virtual DbSet<MasterBasePackRuleSet> MasterBasePackRuleSets { get; set; }

    public virtual DbSet<MasterBranchStatus> MasterBranchStatuses { get; set; }

    public virtual DbSet<MasterBranchType> MasterBranchTypes { get; set; }

    public virtual DbSet<MasterChecklist> MasterChecklists { get; set; }

    public virtual DbSet<MasterChecklistAltQuestion> MasterChecklistAltQuestions { get; set; }

    public virtual DbSet<MasterChecklistQuestion> MasterChecklistQuestions { get; set; }

    public virtual DbSet<MasterChecklistType> MasterChecklistTypes { get; set; }

    public virtual DbSet<MasterCity> MasterCities { get; set; }

    public virtual DbSet<MasterClassification> MasterClassifications { get; set; }

    public virtual DbSet<MasterClientAppointmentStatus> MasterClientAppointmentStatuses { get; set; }

    public virtual DbSet<MasterClientBusinessProcessMapping> MasterClientBusinessProcessMappings { get; set; }

    public virtual DbSet<MasterCompanyType> MasterCompanyTypes { get; set; }

    public virtual DbSet<MasterControl> MasterControls { get; set; }

    public virtual DbSet<MasterControlFrequency> MasterControlFrequencies { get; set; }

    public virtual DbSet<MasterCountry> MasterCountries { get; set; }

    public virtual DbSet<MasterDesignAndImplProcedure> MasterDesignAndImplProcedures { get; set; }

    public virtual DbSet<MasterDesignation> MasterDesignations { get; set; }

    public virtual DbSet<MasterDomainApplicability> MasterDomainApplicabilities { get; set; }

    public virtual DbSet<MasterEngagementAuditFileConfigRole> MasterEngagementAuditFileConfigRoles { get; set; }

    public virtual DbSet<MasterEngagementCategory> MasterEngagementCategories { get; set; }

    public virtual DbSet<MasterEngagementOnBoardingType> MasterEngagementOnBoardingTypes { get; set; }

    public virtual DbSet<MasterEngagementRole> MasterEngagementRoles { get; set; }

    public virtual DbSet<MasterEngagementStatus> MasterEngagementStatuses { get; set; }

    public virtual DbSet<MasterEngagementType> MasterEngagementTypes { get; set; }

    public virtual DbSet<MasterEngagementUserStatus> MasterEngagementUserStatuses { get; set; }

    public virtual DbSet<MasterEntityClassification> MasterEntityClassifications { get; set; }

    public virtual DbSet<MasterIndustry> MasterIndustries { get; set; }

    public virtual DbSet<MasterIpe> MasterIpes { get; set; }

    public virtual DbSet<MasterItsystem> MasterItsystems { get; set; }

    public virtual DbSet<MasterIuc> MasterIucs { get; set; }

    public virtual DbSet<MasterLayerApplicability> MasterLayerApplicabilities { get; set; }

    public virtual DbSet<MasterLegalCompanyCategory> MasterLegalCompanyCategories { get; set; }

    public virtual DbSet<MasterLegalStatus> MasterLegalStatuses { get; set; }

    public virtual DbSet<MasterListedType> MasterListedTypes { get; set; }

    public virtual DbSet<MasterMajorIndustry> MasterMajorIndustries { get; set; }

    public virtual DbSet<MasterMappingControl> MasterMappingControls { get; set; }

    public virtual DbSet<MasterMappingIpe> MasterMappingIpes { get; set; }

    public virtual DbSet<MasterMappingItemAssertion> MasterMappingItemAssertions { get; set; }

    public virtual DbSet<MasterMappingIuc> MasterMappingIucs { get; set; }

    public virtual DbSet<MasterMappingLayerDomain> MasterMappingLayerDomains { get; set; }

    public virtual DbSet<MasterMappingOet> MasterMappingOets { get; set; }

    public virtual DbSet<MasterMappingQuestion> MasterMappingQuestions { get; set; }

    public virtual DbSet<MasterMappingRisk> MasterMappingRisks { get; set; }

    public virtual DbSet<MasterMappingRiskAssertion> MasterMappingRiskAssertions { get; set; }

    public virtual DbSet<MasterMappingSt> MasterMappingSts { get; set; }

    public virtual DbSet<MasterNature> MasterNatures { get; set; }

    public virtual DbSet<MasterOe> MasterOes { get; set; }

    public virtual DbSet<MasterOnBoardingType> MasterOnBoardingTypes { get; set; }

    public virtual DbSet<MasterPrivilege> MasterPrivileges { get; set; }

    public virtual DbSet<MasterProcess> MasterProcesses { get; set; }

    public virtual DbSet<MasterProcess1> MasterProcesses1 { get; set; }

    public virtual DbSet<MasterQuery> MasterQueries { get; set; }

    public virtual DbSet<MasterQuestion> MasterQuestions { get; set; }

    public virtual DbSet<MasterReviewStatus> MasterReviewStatuses { get; set; }

    public virtual DbSet<MasterRisk> MasterRisks { get; set; }

    public virtual DbSet<MasterRiskAssociationWithControl> MasterRiskAssociationWithControls { get; set; }

    public virtual DbSet<MasterRiskClassification> MasterRiskClassifications { get; set; }

    public virtual DbSet<MasterRiskItappModulesName> MasterRiskItappModulesNames { get; set; }

    public virtual DbSet<MasterRiskStep> MasterRiskSteps { get; set; }

    public virtual DbSet<MasterRiskStepStatus> MasterRiskStepStatuses { get; set; }

    public virtual DbSet<MasterRiskType> MasterRiskTypes { get; set; }

    public virtual DbSet<MasterSectionAcronym> MasterSectionAcronyms { get; set; }

    public virtual DbSet<MasterService> MasterServices { get; set; }

    public virtual DbSet<MasterServiceStatus> MasterServiceStatuses { get; set; }

    public virtual DbSet<MasterSt> MasterSts { get; set; }

    public virtual DbSet<MasterStAdditionalFactor> MasterStAdditionalFactors { get; set; }

    public virtual DbSet<MasterState> MasterStates { get; set; }

    public virtual DbSet<MasterTableName> MasterTableNames { get; set; }

    public virtual DbSet<MasterTbStatus> MasterTbStatuses { get; set; }

    public virtual DbSet<MasterUserStatus> MasterUserStatuses { get; set; }

    public virtual DbSet<MasterUserType> MasterUserTypes { get; set; }

    public virtual DbSet<MasterWorklistStatus> MasterWorklistStatuses { get; set; }

    public virtual DbSet<MemberAuditFirmDetail> MemberAuditFirmDetails { get; set; }

    public virtual DbSet<NetworkFirmApproval> NetworkFirmApprovals { get; set; }

    public virtual DbSet<NetworkFirmRequest> NetworkFirmRequests { get; set; }

    public virtual DbSet<NetworkFirmTrialInfo> NetworkFirmTrialInfos { get; set; }

    public virtual DbSet<PlanChangeRequest> PlanChangeRequests { get; set; }

    public virtual DbSet<PlanchangeRequestApproval> PlanchangeRequestApprovals { get; set; }

    public virtual DbSet<RealtimeRequest> RealtimeRequests { get; set; }

    public virtual DbSet<RiskCustomField> RiskCustomFields { get; set; }

    public virtual DbSet<SampleMappingQuestion> SampleMappingQuestions { get; set; }

    public virtual DbSet<TandFadminRequest> TandFadminRequests { get; set; }

    public virtual DbSet<TbauditLog> TbauditLogs { get; set; }

    public virtual DbSet<Tbdetail> Tbdetails { get; set; }

    public virtual DbSet<Tbmapping> Tbmappings { get; set; }

    public virtual DbSet<Tbsignoff> Tbsignoffs { get; set; }

    public virtual DbSet<Tbtickmark> Tbtickmarks { get; set; }

    public virtual DbSet<TestingSheetTickmark> TestingSheetTickmarks { get; set; }

    public virtual DbSet<ToasterMessage> ToasterMessages { get; set; }

    public virtual DbSet<TopNavigationMenuItem> TopNavigationMenuItems { get; set; }

    public virtual DbSet<TopNavigationSubMenuItem> TopNavigationSubMenuItems { get; set; }

    public virtual DbSet<TrialBalance> TrialBalances { get; set; }

    public virtual DbSet<UserChangeRequest> UserChangeRequests { get; set; }

    public virtual DbSet<UserDesignationPrivilegeMapping> UserDesignationPrivilegeMappings { get; set; }

    public virtual DbSet<UserDetail> UserDetails { get; set; }

    public virtual DbSet<UserPersonaMenuMapping> UserPersonaMenuMappings { get; set; }

    public virtual DbSet<UserPlanChangeList> UserPlanChangeLists { get; set; }

    public virtual DbSet<UserPrivilege> UserPrivileges { get; set; }

    public virtual DbSet<UserRequest> UserRequests { get; set; }

    public virtual DbSet<UserRequestApproval> UserRequestApprovals { get; set; }

    public virtual DbSet<UserRequestWorkList> UserRequestWorkLists { get; set; }

    public virtual DbSet<WorkList> WorkLists { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdatdesignationPrivilege>(entity =>
        {
            entity.ToTable("ADATDesignationPrivileges");

            entity.HasOne(d => d.Designation).WithMany(p => p.AdatdesignationPrivileges)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ADATDesignationPrivileges__DesignationId");

            entity.HasOne(d => d.Privilege).WithMany(p => p.AdatdesignationPrivileges)
                .HasForeignKey(d => d.PrivilegeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ADATDesignationPrivileges__PrivilegeId");
        });

        modelBuilder.Entity<AggregateView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AggregateView");

            entity.Property(e => e.Aggregate).HasMaxLength(300);
            entity.Property(e => e.Aggregates).HasMaxLength(300);
            entity.Property(e => e.Cjetotal).HasColumnName("CJETotal");
            entity.Property(e => e.Gjetotal).HasColumnName("GJETotal");
            entity.Property(e => e.Pfy).HasColumnName("PFY");
        });

        modelBuilder.Entity<Aptickmark>(entity =>
        {
            entity.ToTable("APTickmarks");

            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Dt");
            entity.Property(e => e.ExplanationType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Fsnote)
                .HasMaxLength(300)
                .HasColumnName("FSNote");
            entity.Property(e => e.Tmcode)
                .HasMaxLength(10)
                .HasColumnName("TMCode");
            entity.Property(e => e.Tmtype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TMType");
        });

        modelBuilder.Entity<AuditClientTrialInfo>(entity =>
        {
            entity.ToTable("AuditClientTrialInfo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AuditEngagementTrialInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditEng__3214EC07A0959FC8");

            entity.ToTable("AuditEngagementTrialInfo");

            entity.Property(e => e.AfterSnapshot).IsUnicode(false);
            entity.Property(e => e.BeforeSnapshot).IsUnicode(false);
            entity.Property(e => e.TimeStamp).HasColumnType("datetime");
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.EngagementDetails).WithMany(p => p.AuditEngagementTrialInfos)
                .HasForeignKey(d => d.EngagementDetailsId)
                .HasConstraintName("FK__AuditEnga__Engag__0FEC5ADD");
        });

        modelBuilder.Entity<AuditFirmBranch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditFir__3214EC073DA48703");

            entity.Property(e => e.Address1).IsUnicode(false);
            entity.Property(e => e.Address2).IsUnicode(false);
            entity.Property(e => e.BranchName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirmName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirmRegistrationNumber)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ZipCode)
                .HasMaxLength(6)
                .IsUnicode(false);

            entity.HasOne(d => d.AuditFirmDetails).WithMany(p => p.AuditFirmBranches)
                .HasForeignKey(d => d.AuditFirmDetailsId)
                .HasConstraintName("FK__AuditFirm__Audit__4E53A1AA");

            entity.HasOne(d => d.BranchStatus).WithMany(p => p.AuditFirmBranches)
                .HasForeignKey(d => d.BranchStatusId)
                .HasConstraintName("FK__AuditFirm__Branc__4D5F7D71");

            entity.HasOne(d => d.City).WithMany(p => p.AuditFirmBranches)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK__AuditFirm__CityI__4A8310C6");

            entity.HasOne(d => d.Country).WithMany(p => p.AuditFirmBranches)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("FK__AuditFirm__Count__4C6B5938");

            entity.HasOne(d => d.State).WithMany(p => p.AuditFirmBranches)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK__AuditFirm__State__4B7734FF");
        });

        modelBuilder.Entity<AuditFirmClientDetail>(entity =>
        {
            entity.Property(e => e.AddressLine1)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.AddressLine2)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.AfclientUpdateUrlId)
                .HasMaxLength(36)
                .IsUnicode(false)
                .HasColumnName("AFClientUpdateUrlId");
            entity.Property(e => e.AppointmentCessationFyendForCurrentAppointment)
                .HasColumnType("datetime")
                .HasColumnName("AppointmentCessationFYEndForCurrentAppointment");
            entity.Property(e => e.ApprovalPartnerId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ApproverList).IsUnicode(false);
            entity.Property(e => e.AuditClientRequestId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ClientAcronym)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.ClientCode).HasComputedColumnSql("((100000)+[Id])", false);
            entity.Property(e => e.ClientOrganizationName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ClientRegistrationNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CompanyTypeId).HasColumnName("CompanyTypeID");
            entity.Property(e => e.ConcurringPartnerId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CoveredByNfra).HasColumnName("CoveredByNFRA");
            entity.Property(e => e.CreatedTimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CurrentLevel)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FirmRegistrationNumber)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirstFullFinancialYearEndOfAppointment).HasColumnType("datetime");
            entity.Property(e => e.Gstn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GSTN");
            entity.Property(e => e.IncorporatedFinancialYearEnd).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalTimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastApprovalUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Pan)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PAN");
            entity.Property(e => e.QualityOrRiskLeaderId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).IsUnicode(false);
            entity.Property(e => e.ResignationDate).HasColumnType("datetime");
            entity.Property(e => e.ResignationRemarks).IsUnicode(false);
            entity.Property(e => e.ZipCode)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.ApprovalStatus).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.ApprovalStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalStatusId");

            entity.HasOne(d => d.City).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AuditFirm__CityI__51300E55");

            entity.HasOne(d => d.ClientAppoinmentStatusNavigation).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.ClientAppoinmentStatus)
                .HasConstraintName("FK__AuditFirm__Clien__22401542");

            entity.HasOne(d => d.ClientRiskClassificationNavigation).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.ClientRiskClassification)
                .HasConstraintName("FK__AuditFirm__Clien__540C7B00");

            entity.HasOne(d => d.ClientStatus).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.ClientStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AuditFirm__Clien__55F4C372");

            entity.HasOne(d => d.CompanyType).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.CompanyTypeId)
                .HasConstraintName("FK__AuditFirm__Compa__503BEA1C");

            entity.HasOne(d => d.Country).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AuditFirm__Count__5224328E");

            entity.HasOne(d => d.FirmDetails).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.FirmDetailsId)
                .HasConstraintName("FK__AuditFirm__FirmD__2610A626");

            entity.HasOne(d => d.ListedType).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.ListedTypeId)
                .HasConstraintName("FK__AuditFirm__Liste__4F47C5E3");

            entity.HasOne(d => d.PrimaryIndustryOfClient).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.PrimaryIndustryOfClientId)
                .HasConstraintName("FK__AuditFirm__Prima__55009F39");

            entity.HasOne(d => d.State).WithMany(p => p.AuditFirmClientDetails)
                .HasForeignKey(d => d.StateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AuditFirm__State__531856C7");
        });

        modelBuilder.Entity<AuditFirmClientDetailsApproval>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditFir__3214EC07D82169F6");

            entity.ToTable("AuditFirmClientDetailsApproval");

            entity.Property(e => e.ApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.ApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Comment).IsUnicode(false);

            entity.HasOne(d => d.AuditFirmClientDetails).WithMany(p => p.AuditFirmClientDetailsApprovals)
                .HasForeignKey(d => d.AuditFirmClientDetailsId)
                .HasConstraintName("FK__AuditFirm__Audit__2DB1C7EE");

            entity.HasOne(d => d.Status).WithMany(p => p.AuditFirmClientDetailsApprovals)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK__AuditFirm__Statu__2EA5EC27");
        });

        modelBuilder.Entity<AuditFirmClientDetailsSecondaryIndustry>(entity =>
        {
            entity.HasOne(d => d.AuditFirmClientDetails).WithMany(p => p.AuditFirmClientDetailsSecondaryIndustries)
                .HasForeignKey(d => d.AuditFirmClientDetailsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AuditFirm__Audit__5AB9788F");

            entity.HasOne(d => d.SecIndustry).WithMany(p => p.AuditFirmClientDetailsSecondaryIndustries)
                .HasForeignKey(d => d.SecIndustryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AuditFirmClientDetailsSecondaryIndustries__SecIndustryId");
        });

        modelBuilder.Entity<AuditFirmClientDetailsWorklist>(entity =>
        {
            entity.ToTable("AuditFirmClientDetailsWorklist");

            entity.Property(e => e.AddressLine1)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.AddressLine2)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.AfclientUpdateUrlId)
                .HasMaxLength(36)
                .IsUnicode(false)
                .HasColumnName("AFClientUpdateUrlId");
            entity.Property(e => e.AppointmentCessationFyendForCurrentAppointment)
                .HasColumnType("datetime")
                .HasColumnName("AppointmentCessationFYEndForCurrentAppointment");
            entity.Property(e => e.ApprovalPartnerId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ApproverList).IsUnicode(false);
            entity.Property(e => e.AuditClientRequestId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ClientAcronym)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.ClientOrganizationName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CompanyTypeId).HasColumnName("CompanyTypeID");
            entity.Property(e => e.ConcurringPartnerId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CoveredByNfra).HasColumnName("CoveredByNFRA");
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CurrentLevel)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FirmRegistrationNumber)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirstFullFinancialYearEndOfAppointment).HasColumnType("datetime");
            entity.Property(e => e.Gstn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GSTN");
            entity.Property(e => e.IncorporatedFinancialYearEnd).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastApprovalUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Pan)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PAN");
            entity.Property(e => e.QualityOrRiskLeaderId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).IsUnicode(false);
            entity.Property(e => e.ResignationDate).HasColumnType("datetime");
            entity.Property(e => e.ResignationRemarks).IsUnicode(false);
            entity.Property(e => e.ZipCode)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.ApprovalStatus).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.ApprovalStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClientApprovalStatusid");

            entity.HasOne(d => d.AuditFirmClient).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.AuditFirmClientId)
                .HasConstraintName("FK_AuditFirmClientWorklistAuditFirmClientId");

            entity.HasOne(d => d.City).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClientCityid");

            entity.HasOne(d => d.ClientAppoinmentStatusNavigation).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.ClientAppoinmentStatus)
                .HasConstraintName("FK_ClientAppoinmentstatus");

            entity.HasOne(d => d.ClientRiskClassificationNavigation).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.ClientRiskClassification)
                .HasConstraintName("FK_ClientRiskClassifications");

            entity.HasOne(d => d.ClientStatus).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.ClientStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClientStatusid");

            entity.HasOne(d => d.CompanyType).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.CompanyTypeId)
                .HasConstraintName("FK_ClientCompanyTypeid");

            entity.HasOne(d => d.Country).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClientCountryid");

            entity.HasOne(d => d.FirmDetails).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.FirmDetailsId)
                .HasConstraintName("FK_FirmDetailsid");

            entity.HasOne(d => d.ListedType).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.ListedTypeId)
                .HasConstraintName("FK_ListTypeid");

            entity.HasOne(d => d.PrimaryIndustryOfClient).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.PrimaryIndustryOfClientId)
                .HasConstraintName("FK_Clientprimaryindustryid");

            entity.HasOne(d => d.State).WithMany(p => p.AuditFirmClientDetailsWorklists)
                .HasForeignKey(d => d.StateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClientStateid");
        });

        modelBuilder.Entity<AuditFirmDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditFir__3214EC07840C1DCD");

            entity.Property(e => e.Address1).IsUnicode(false);
            entity.Property(e => e.Address2).IsUnicode(false);
            entity.Property(e => e.Aqmmscore).HasColumnName("AQMMScore");
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirmCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FirmName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirmRegistrationNumber)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.FirmResgistrationCertificate)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.IsNetworkFirm)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.LastApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NetworkFirmRegistrationNumber)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ZipCode)
                .HasMaxLength(6)
                .IsUnicode(false);

            entity.HasOne(d => d.AuditfirmStatus).WithMany(p => p.AuditFirmDetails)
                .HasForeignKey(d => d.AuditfirmStatusId)
                .HasConstraintName("FK_AuditfirmStatusId");

            entity.HasOne(d => d.City).WithMany(p => p.AuditFirmDetails)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK__AuditFirm__CityI__5D95E53A");

            entity.HasOne(d => d.Country).WithMany(p => p.AuditFirmDetails)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("FK__AuditFirm__Count__5BAD9CC8");

            entity.HasOne(d => d.State).WithMany(p => p.AuditFirmDetails)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK__AuditFirm__State__5E8A0973");

            entity.HasOne(d => d.Status).WithMany(p => p.AuditFirmDetails)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK_AudFirmDetailToApprovalStatusId");
        });

        modelBuilder.Entity<AuditFirmDetailsReApprovalWorklist>(entity =>
        {
            entity.ToTable("AuditFirmDetailsReApprovalWorklist");

            entity.Property(e => e.ApporvalTimestamp).HasColumnType("datetime");
            entity.Property(e => e.ApprovalUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ApprovalUserName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Comments).IsUnicode(false);

            entity.HasOne(d => d.AuditFirmDetailsReapproval).WithMany(p => p.AuditFirmDetailsReApprovalWorklists)
                .HasForeignKey(d => d.AuditFirmDetailsReapprovalId)
                .HasConstraintName("FK_ReapprovalId");
        });

        modelBuilder.Entity<AuditFirmDetailsReapproval>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditFir__3214EC0790482D94");

            entity.ToTable("AuditFirmDetailsReapproval");

            entity.Property(e => e.AddressLine1)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.AddressLine2)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.ApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.ApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ApprovalUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirmName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirmRegistrationNumber)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Zipcode)
                .HasMaxLength(6)
                .IsUnicode(false);

            entity.HasOne(d => d.AuditFirmDetails).WithMany(p => p.AuditFirmDetailsReapprovals)
                .HasForeignKey(d => d.AuditFirmDetailsId)
                .HasConstraintName("FK__AuditFirm__Audit__634EBE90");

            entity.HasOne(d => d.City).WithMany(p => p.AuditFirmDetailsReapprovals)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK__AuditFirm__CityI__5F7E2DAC");

            entity.HasOne(d => d.Country).WithMany(p => p.AuditFirmDetailsReapprovals)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("FK__AuditFirm__Count__6166761E");

            entity.HasOne(d => d.State).WithMany(p => p.AuditFirmDetailsReapprovals)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK__AuditFirm__State__607251E5");

            entity.HasOne(d => d.Status).WithMany(p => p.AuditFirmDetailsReapprovals)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK_AudFirmDetailsReApprovalToApprovalStatusId");
        });

        modelBuilder.Entity<AuditFirmRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditFir__3214EC0765F51CA9");

            entity.ToTable("AuditFirmRequest");

            entity.Property(e => e.Address1).IsUnicode(false);
            entity.Property(e => e.Address2).IsUnicode(false);
            entity.Property(e => e.Admin1MobileNo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Admin1UserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Admin1UserInitial)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Admin1UserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Admin2MobileNo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Admin2UserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Admin2UserInitial)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Admin2UserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Admin3MobileNo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Admin3UserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Admin3UserInitial)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Admin3UserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.AfurlId).HasColumnName("AFUrlId");
            entity.Property(e => e.Aqmmscore).HasColumnName("AQMMScore");
            entity.Property(e => e.AuditFirmPdfurl)
                .IsUnicode(false)
                .HasColumnName("AuditFirmPDFUrl");
            entity.Property(e => e.AuditFirmRequestId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirmName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirmRegistrationNumber)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.FirmResgistrationCertificate).IsUnicode(false);
            entity.Property(e => e.IsNetworkFirm)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.LastApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastApprovalUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NetworkFirmRegistrationNumber)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Pdfurl)
                .IsUnicode(false)
                .HasColumnName("PDFUrl");
            entity.Property(e => e.RequestorUserId)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RequestorUserName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Service1RenewalDueDate).HasColumnType("datetime");
            entity.Property(e => e.Service1StartDate).HasColumnType("datetime");
            entity.Property(e => e.Service2RenewalDueDate).HasColumnType("datetime");
            entity.Property(e => e.Service2StartDate).HasColumnType("datetime");
            entity.Property(e => e.Service3RenewalDueDate).HasColumnType("datetime");
            entity.Property(e => e.Service3StartDate).HasColumnType("datetime");
            entity.Property(e => e.TftimeStamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("TFTimeStamp");
            entity.Property(e => e.TfuserId)
                .IsUnicode(false)
                .HasColumnName("TFUserId");
            entity.Property(e => e.TfuserName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TFUserName");
            entity.Property(e => e.ZipCode)
                .HasMaxLength(6)
                .IsUnicode(false);

            entity.HasOne(d => d.Admin1Designation).WithMany(p => p.AuditFirmRequestAdmin1Designations)
                .HasForeignKey(d => d.Admin1DesignationId)
                .HasConstraintName("FK__AuditFirm__Admin__671F4F74");

            entity.HasOne(d => d.Admin2Designation).WithMany(p => p.AuditFirmRequestAdmin2Designations)
                .HasForeignKey(d => d.Admin2DesignationId)
                .HasConstraintName("FK__AuditFirm__Admin__681373AD");

            entity.HasOne(d => d.Admin3Designation).WithMany(p => p.AuditFirmRequestAdmin3Designations)
                .HasForeignKey(d => d.Admin3DesignationId)
                .HasConstraintName("FK__AuditFirm__Admin__690797E6");

            entity.HasOne(d => d.City).WithMany(p => p.AuditFirmRequests)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK__AuditFirm__CityI__6AEFE058");

            entity.HasOne(d => d.Country).WithMany(p => p.AuditFirmRequests)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("FK__AuditFirm__Count__6CD828CA");

            entity.HasOne(d => d.Service1Navigation).WithMany(p => p.AuditFirmRequestService1Navigations)
                .HasForeignKey(d => d.Service1)
                .HasConstraintName("FK__AuditFirm__Servi__6DCC4D03");

            entity.HasOne(d => d.Service1Status).WithMany(p => p.AuditFirmRequestService1Statuses)
                .HasForeignKey(d => d.Service1StatusId)
                .HasConstraintName("FK__AuditFirm__Servi__662B2B3B");

            entity.HasOne(d => d.Service2Navigation).WithMany(p => p.AuditFirmRequestService2Navigations)
                .HasForeignKey(d => d.Service2)
                .HasConstraintName("FK__AuditFirm__Servi__6EC0713C");

            entity.HasOne(d => d.Service2Status).WithMany(p => p.AuditFirmRequestService2Statuses)
                .HasForeignKey(d => d.Service2StatusId)
                .HasConstraintName("FK__AuditFirm__Servi__65370702");

            entity.HasOne(d => d.Service3Navigation).WithMany(p => p.AuditFirmRequestService3Navigations)
                .HasForeignKey(d => d.Service3)
                .HasConstraintName("FK__AuditFirm__Servi__6FB49575");

            entity.HasOne(d => d.Service3Status).WithMany(p => p.AuditFirmRequestService3Statuses)
                .HasForeignKey(d => d.Service3StatusId)
                .HasConstraintName("FK__AuditFirm__Servi__6442E2C9");

            entity.HasOne(d => d.State).WithMany(p => p.AuditFirmRequests)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK__AuditFirm__State__6BE40491");

            entity.HasOne(d => d.Status).WithMany(p => p.AuditFirmRequests)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK_AudFirmRequestToApprovalStatusId");
        });

        modelBuilder.Entity<AuditFirmRequestApproval>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditFir__3214EC079A272430");

            entity.ToTable("AuditFirmRequestApproval");

            entity.Property(e => e.ApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.ApprovalUserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ApprovalUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CommentStatus)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirmDetailsComment).IsUnicode(false);
            entity.Property(e => e.InGeneralComment).IsUnicode(false);
            entity.Property(e => e.RoleComment).IsUnicode(false);
            entity.Property(e => e.ServiceTypeComment).IsUnicode(false);

            entity.HasOne(d => d.AuditFirmRequest).WithMany(p => p.AuditFirmRequestApprovals)
                .HasForeignKey(d => d.AuditFirmRequestId)
                .HasConstraintName("FK__AuditFirm__Audit__70A8B9AE");
        });

        modelBuilder.Entity<AuditFirmService>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditFir__3214EC0714568A36");

            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DeActivateReason).IsUnicode(false);
            entity.Property(e => e.FirmRegistrationNumber)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ServiceRenewalDueDate).HasColumnType("datetime");
            entity.Property(e => e.ServiceStartDate).HasColumnType("datetime");

            entity.HasOne(d => d.AuditFirmDetails).WithMany(p => p.AuditFirmServices)
                .HasForeignKey(d => d.AuditFirmDetailsId)
                .HasConstraintName("FK__AuditFirm__Audit__73852659");

            entity.HasOne(d => d.MasterService).WithMany(p => p.AuditFirmServices)
                .HasForeignKey(d => d.MasterServiceId)
                .HasConstraintName("FK__AuditFirm__Maste__719CDDE7");

            entity.HasOne(d => d.ServiceStatus).WithMany(p => p.AuditFirmServices)
                .HasForeignKey(d => d.ServiceStatusId)
                .HasConstraintName("FK__AuditFirm__Servi__72910220");
        });

        modelBuilder.Entity<AuditFirmTrialInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditFir__3214EC07D44DA8AE");

            entity.ToTable("AuditFirmTrialInfo");

            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AuditUserTrailInfo>(entity =>
        {
            entity.ToTable("AuditUserTrailInfo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Captickmark>(entity =>
        {
            entity.ToTable("CAPTickmarks");

            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Dt");
            entity.Property(e => e.SectionCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Tmcode)
                .HasMaxLength(10)
                .HasColumnName("TMCode");
            entity.Property(e => e.UpdatedBy).HasColumnName("Updated_By");
            entity.Property(e => e.UpdatedDt)
                .HasColumnType("datetime")
                .HasColumnName("Updated_Dt");
        });

        modelBuilder.Entity<ConsolidatedView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ConsolidatedView");

            entity.Property(e => e.Accode)
                .HasMaxLength(20)
                .HasColumnName("ACCode");
            entity.Property(e => e.Acname)
                .HasMaxLength(300)
                .HasColumnName("ACName");
            entity.Property(e => e.Cjetotal).HasColumnName("CJETotal");
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Gjetotal).HasColumnName("GJETotal");
            entity.Property(e => e.Pfy).HasColumnName("PFY");
        });

        modelBuilder.Entity<DataSeedLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DataSeed__3214EC079DD9D04D");

            entity.ToTable("DataSeedLog");

            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.TableName).HasMaxLength(255);
            entity.Property(e => e.UploadTime).HasColumnType("datetime");
            entity.Property(e => e.UploadedBy).HasMaxLength(255);
            entity.Property(e => e.UserMailId).HasMaxLength(255);
        });

        modelBuilder.Entity<DetailsView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DetailsView");

            entity.Property(e => e.Accode)
                .HasMaxLength(20)
                .HasColumnName("ACCode");
            entity.Property(e => e.Acname)
                .HasMaxLength(300)
                .HasColumnName("ACName");
            entity.Property(e => e.CjesequenceNo).HasColumnName("CJESequenceNo");
            entity.Property(e => e.Cjetotal).HasColumnName("CJETotal");
            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDt)
                .HasColumnType("datetime")
                .HasColumnName("Created_Dt");
            entity.Property(e => e.GjesequenceNo).HasColumnName("GJESequenceNo");
            entity.Property(e => e.Gjetotal).HasColumnName("GJETotal");
            entity.Property(e => e.Grouping).HasMaxLength(300);
            entity.Property(e => e.Pfy).HasColumnName("PFY");
            entity.Property(e => e.Tbid).HasColumnName("TBId");
            entity.Property(e => e.UpdatedBy).HasColumnName("Updated_By");
            entity.Property(e => e.UpdatedDt)
                .HasColumnType("datetime")
                .HasColumnName("Updated_Dt");
        });

        modelBuilder.Entity<EmailNotification>(entity =>
        {
            entity.ToTable("EmailNotification");

            entity.Property(e => e.CreatedTimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<EmailTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EmailTem__3214EC07B8C4F7AD");

            entity.ToTable("EmailTemplate");

            entity.Property(e => e.IsActivated)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MailBodyTemplate).IsUnicode(false);
            entity.Property(e => e.MailSubjectTemplate).IsUnicode(false);
            entity.Property(e => e.TemplateCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.TemplateName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EngTbmapping>(entity =>
        {
            entity.ToTable("EngTBMapping");

            entity.Property(e => e.AccStd)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Acc_Std");
            entity.Property(e => e.Aggregate).HasMaxLength(300);
            entity.Property(e => e.ApSection)
                .HasMaxLength(300)
                .HasColumnName("AP_Section");
            entity.Property(e => e.EngagmentCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Fsline)
                .HasMaxLength(300)
                .HasColumnName("FSLine");
            entity.Property(e => e.Fsnote)
                .HasMaxLength(300)
                .HasColumnName("FSNote");
            entity.Property(e => e.Grouping).HasMaxLength(300);
            entity.Property(e => e.Section).HasMaxLength(300);
        });

        modelBuilder.Entity<EngagementActivity>(entity =>
        {
            entity.ToTable("EngagementActivity");

            entity.Property(e => e.CreatedTimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EngagementActivityType)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Partners).IsUnicode(false);
            entity.Property(e => e.SiteUrl).IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Users).IsUnicode(false);
        });

        modelBuilder.Entity<EngagementAfDocumentAccess>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Engageme__3214EC071D6626E7");

            entity.ToTable("Engagement_AF_DocumentAccess");

            entity.Property(e => e.DocumentName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EngAfsectionConfigId).HasColumnName("EngAFSectionConfigId");
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.EngAfsectionConfig).WithMany(p => p.EngagementAfDocumentAccesses)
                .HasForeignKey(d => d.EngAfsectionConfigId)
                .HasConstraintName("FK__Engagemen__Engag__0C1BC9F9");

            entity.HasOne(d => d.EngagementDetails).WithMany(p => p.EngagementAfDocumentAccesses)
                .HasForeignKey(d => d.EngagementDetailsId)
                .HasConstraintName("FK__Engagemen__Engag__0B27A5C0");
        });

        modelBuilder.Entity<EngagementAfDocumentAllocation>(entity =>
        {
            entity.ToTable("Engagement_AF_Document_Allocation");

            entity.Property(e => e.DocumentCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SectionCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EngagementAfSectionAllocation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Engageme__3214EC076FF8F8FE");

            entity.ToTable("Engagement_AF_SectionAllocation");

            entity.Property(e => e.EngAfsectionConfigId).HasColumnName("EngAFSectionConfigId");
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.EngAfsectionConfig).WithMany(p => p.EngagementAfSectionAllocations)
                .HasForeignKey(d => d.EngAfsectionConfigId)
                .HasConstraintName("FK__Engagemen__Engag__00AA174D");

            entity.HasOne(d => d.EngagementDetails).WithMany(p => p.EngagementAfSectionAllocations)
                .HasForeignKey(d => d.EngagementDetailsId)
                .HasConstraintName("FK__Engagemen__Engag__038683F8");

            entity.HasOne(d => d.EngagementRole).WithMany(p => p.EngagementAfSectionAllocations)
                .HasForeignKey(d => d.EngagementRoleId)
                .HasConstraintName("FK__Engagemen__Engag__1B5E0D89");
        });

        modelBuilder.Entity<EngagementAfSectionConfig>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Engageme__2FD0EAE7A69E4D5A");

            entity.ToTable("Engagement_AF_SectionConfig");

            entity.Property(e => e.AfBasePackSectionConfigId).HasColumnName("AF_BasePackSectionConfigId");
            entity.Property(e => e.AggregatesMaterialityRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AuditInScope)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EngagementFileId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PreliminaryAmount)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PrimaryChapterNo)
                .HasMaxLength(225)
                .IsUnicode(false);
            entity.Property(e => e.RemFlg).HasDefaultValueSql("((0))");
            entity.Property(e => e.ResFlg).HasDefaultValueSql("((0))");
            entity.Property(e => e.RuleId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RuleID");
            entity.Property(e => e.SecondaryChapterNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SectionCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SectionCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SectionName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SectionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TbinclusionFlg).HasColumnName("TBInclusionFlg");

            entity.HasOne(d => d.AfBasePackSectionConfig).WithMany(p => p.EngagementAfSectionConfigs)
                .HasForeignKey(d => d.AfBasePackSectionConfigId)
                .HasConstraintName("FK__Engagement_AF_SectionConfig__AF_BasePackSectionConfigId");

            entity.HasOne(d => d.EngagementDetails).WithMany(p => p.EngagementAfSectionConfigs)
                .HasForeignKey(d => d.EngagementDetailsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Engagement_AF_SectionConfig__EngagementDetailsId");

        });

        modelBuilder.Entity<EngagementAfSectionDetailsAllocation>(entity =>
        {
            entity.ToTable("Engagement_AF_SectionDetailsAllocation");

            entity.Property(e => e.DesignationId).HasColumnName("DesignationID");
            entity.Property(e => e.EngAfsectionConfigId).HasColumnName("EngAFSectionConfigId");
            entity.Property(e => e.EngAfsectionDetailConfigId).HasColumnName("EngAFSectionDetailConfigId");

            entity.HasOne(d => d.EngAfsectionConfig).WithMany(p => p.EngagementAfSectionDetailsAllocations)
                .HasForeignKey(d => d.EngAfsectionConfigId)
                .HasConstraintName("FK__Engagement_AF_sectiondetailsAllocation__EngAFSectionConfigId");

            entity.HasOne(d => d.EngagementDetails).WithMany(p => p.EngagementAfSectionDetailsAllocations)
                .HasForeignKey(d => d.EngagementDetailsId)
                .HasConstraintName("FK__Engagement_AF_sectiondetailsAllocation__EngagementDetailId");
        });

        modelBuilder.Entity<EngagementAfSectionDetailsConfig>(entity =>
        {
            entity.ToTable("Engagement_AF_SectionDetailsConfig");

            entity.Property(e => e.AfsectionDetailId).HasColumnName("AFSectionDetailId");
            entity.Property(e => e.DocumentCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocumentName).IsUnicode(false);
            entity.Property(e => e.DocumentType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EngAfsectionConfigId).HasColumnName("EngAFSectionConfigId");
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PhaseCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PhaseName).IsUnicode(false);
            entity.Property(e => e.PresenceInSpflg).HasColumnName("PresenceInSPFlg");
            entity.Property(e => e.PrimaryChapterNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskStep)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SecondaryChapterNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SectionCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubSectionCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubSectionName).IsUnicode(false);

            entity.HasOne(d => d.EngAfsectionConfig).WithMany(p => p.EngagementAfSectionDetailsConfigs)
                .HasForeignKey(d => d.EngAfsectionConfigId)
                .HasConstraintName("FK__Engagemen__EngSectionConfig");

            entity.HasOne(d => d.EngagementDetails).WithMany(p => p.EngagementAfSectionDetailsConfigs)
                .HasForeignKey(d => d.EngagementDetailsId)
                .HasConstraintName("FK__Engagemen__EngDetailsId");
        });

        modelBuilder.Entity<EngagementAfSignOffDetail>(entity =>
        {
            entity.ToTable("Engagement_AF_SignOff_Details");

            entity.Property(e => e.DocumentNumber)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.DocumentUrl)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.SignedOffTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.SignedUserMailId)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EngagementAfSignOffDiscrepancy>(entity =>
        {
            entity.HasKey(e => e.DiscrepancyId);

            entity.ToTable("Engagement_AF_SignOff_Discrepancy");

            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.SignOff).WithMany(p => p.EngagementAfSignOffDiscrepancies)
                .HasForeignKey(d => d.SignOffId)
                .HasConstraintName("FK_Engagement_AF_SignOff_Discrepancy_Engagement_AF_SignOff_Details");
        });

        modelBuilder.Entity<EngagementAfSingOffClosedComment>(entity =>
        {
            entity.HasKey(e => e.CommentId);

            entity.ToTable("Engagement_AF_SingOff_Closed_Comments");

            entity.Property(e => e.ResponseThread).IsUnicode(false);
            entity.Property(e => e.ReviewComment).IsUnicode(false);
            entity.Property(e => e.ReviewedByUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ReviewedTimeStamp).HasColumnType("datetime");

            entity.HasOne(d => d.SignOff).WithMany(p => p.EngagementAfSingOffClosedComments)
                .HasForeignKey(d => d.SignOffId)
                .HasConstraintName("FK_Engagement_AF_SingOff_Closed_Comments_Engagement_AF_SignOff_Details");
        });

        modelBuilder.Entity<EngagementAfSingOffOpenComment>(entity =>
        {
            entity.HasKey(e => e.CommentId);

            entity.ToTable("Engagement_AF_SingOff_Open_Comments");

            entity.Property(e => e.ResponseThread).IsUnicode(false);
            entity.Property(e => e.ReviewComment).IsUnicode(false);
            entity.Property(e => e.ReviewedByUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ReviewedTimeStamp).HasColumnType("datetime");

            entity.HasOne(d => d.SignOff).WithMany(p => p.EngagementAfSingOffOpenComments)
                .HasForeignKey(d => d.SignOffId)
                .HasConstraintName("FK_Engagement_AF_SingOff_Open_Comments_Engagement_AF_SignOff_Details");
        });

        modelBuilder.Entity<EngagementApIpe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_ST_IPE");

            entity.ToTable("Engagement_AP_IPE");

            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Ipeid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IPEID");
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Stid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STID");
        });

        modelBuilder.Entity<EngagementApIpedetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_ST_IPEDetails");

            entity.ToTable("Engagement_AP_IPEDetails");

            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Ipedescription)
                .IsUnicode(false)
                .HasColumnName("IPEDescription");
            entity.Property(e => e.Ipeid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IPEID");
            entity.Property(e => e.Ipesource)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IPESource");
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Origin)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Stid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STID");
        });

        modelBuilder.Entity<EngagementApOeDetail>(entity =>
        {
            entity.ToTable("Engagement_AP_OE_Details");

            entity.Property(e => e.ControlId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ControlID");
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasColumnType("text")
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Extent)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LatestModifiedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.LatestModifiedUserId).HasColumnType("text");
            entity.Property(e => e.Oedescription)
                .IsUnicode(false)
                .HasColumnName("OEDescription");
            entity.Property(e => e.Oeid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OEID");
            entity.Property(e => e.Origin)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Status).HasDefaultValueSql("((1))");
            entity.Property(e => e.Timing)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EngagementApSt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_AP_ST_1");

            entity.ToTable("Engagement_AP_ST");

            entity.Property(e => e.CreatedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LastModifiedUserID");
            entity.Property(e => e.RiskId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RiskID");
            entity.Property(e => e.Stid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STID");
        });

        modelBuilder.Entity<EngagementApStDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_AP_ST");

            entity.ToTable("Engagement_AP_ST_Details");

            entity.Property(e => e.Attachment).IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Origin)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.RiskId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Stdescription)
                .IsUnicode(false)
                .HasColumnName("STDescription");
            entity.Property(e => e.Stid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STId");
        });

        modelBuilder.Entity<EngagementAssertionMapping>(entity =>
        {
            entity.ToTable("Engagement_AssertionMapping");

            entity.Property(e => e.AssertionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AssertionID");
            entity.Property(e => e.ClassificationId).HasColumnName("ClassificationID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.RiskId).IsUnicode(false);

            entity.HasOne(d => d.Classification).WithMany(p => p.EngagementAssertionMappings)
                .HasForeignKey(d => d.ClassificationId)
                .HasConstraintName("FK__Eng_AssertionMapping__ClassificationId");
        });

        modelBuilder.Entity<EngagementBranchDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Engageme__3214EC072DD3F70E");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BranchLocation)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CfsStatus).HasColumnName("CFS_Status");
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsCapgenerated).HasColumnName("IsCAPGenerated");
            entity.Property(e => e.IsPapgenerated).HasColumnName("IsPAPGenerated");
            entity.Property(e => e.IsTbsetUp).HasColumnName("IsTBSetUp");
            entity.Property(e => e.ProcessStatus).HasColumnName("Process_Status");
            entity.Property(e => e.SaStatus).HasColumnName("SA_Status");

            entity.HasOne(d => d.AuditFirmClientDetails).WithMany(p => p.EngagementBranchDetails)
                .HasForeignKey(d => d.AuditFirmClientDetailsId)
                .HasConstraintName("FK__Engagemen__Audit__5E54FF49");

            entity.HasOne(d => d.EngagementDetails).WithMany(p => p.EngagementBranchDetails)
                .HasForeignKey(d => d.EngagementDetailsId)
                .HasConstraintName("FK__Engagemen__Engag__5F492382");
        });

        modelBuilder.Entity<EngagementBranchMapping>(entity =>
        {
            entity.ToTable("Engagement_BranchMapping");

            entity.Property(e => e.ItemCategory)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EngagementChecklistResponse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_Checklist_Question1");

            entity.ToTable("Engagement_Checklist_Response");

            entity.Property(e => e.ChecklistId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Checklist_ID");
            entity.Property(e => e.CreatedTimestamp)
                .HasColumnType("datetime")
                .HasColumnName("Created_Timestamp");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Created_UserId");
            entity.Property(e => e.EngId).HasColumnName("Eng_Id");
            entity.Property(e => e.ExpectedResponse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Expected_Response");
            entity.Property(e => e.GuidanceNote)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("Guidance_Note");
            entity.Property(e => e.LastModifiedTimestamp)
                .HasColumnType("datetime")
                .HasColumnName("Last_Modified_Timestamp");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Last_Modified_UserId");
            entity.Property(e => e.Qid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("QID");
            entity.Property(e => e.QuestionDesc)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("Question_Desc");
            entity.Property(e => e.Remarks)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.SelectedResponse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Selected_Response");

            entity.HasOne(d => d.Checklist).WithMany(p => p.EngagementChecklistResponses)
                .HasForeignKey(d => d.ChecklistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Engagement_Checklist_Question1_Master_Checklist");

            entity.HasOne(d => d.Eng).WithMany(p => p.EngagementChecklistResponses)
                .HasForeignKey(d => d.EngId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Engagement_Checklist_Question1_EngagementDetails");
        });

        modelBuilder.Entity<EngagementChecklistStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_Checklist1");

            entity.ToTable("Engagement_Checklist_Status");

            entity.Property(e => e.ChecklistId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Checklist_ID");
            entity.Property(e => e.ChecklistName)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("Checklist_Name");
            entity.Property(e => e.ComplianceStatus).HasColumnName("Compliance_Status");
            entity.Property(e => e.CreatedTimestamp)
                .HasColumnType("datetime")
                .HasColumnName("Created_Timestamp");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Created_UserId");
            entity.Property(e => e.DocId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Doc_Id");
            entity.Property(e => e.EngId).HasColumnName("Eng_Id");
            entity.Property(e => e.LastModifiedTimestamp)
                .HasColumnType("datetime")
                .HasColumnName("Last_Modified_Timestamp");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Last_Modified_UserId");
            entity.Property(e => e.NoAltQuestionsConf).HasColumnName("No_Alt_Questions_Conf");
            entity.Property(e => e.Status).IsUnicode(false);
            entity.Property(e => e.SummaryRemarks)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("Summary_Remarks");

            entity.HasOne(d => d.Checklist).WithMany(p => p.EngagementChecklistStatuses)
                .HasForeignKey(d => d.ChecklistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Engagement_Checklist1_Master_Checklist");

            entity.HasOne(d => d.Eng).WithMany(p => p.EngagementChecklistStatuses)
                .HasForeignKey(d => d.EngId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Engagement_Checklist1_EngagementDetails");
        });

        modelBuilder.Entity<EngagementControl>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_Controls");

            entity.ToTable("Engagement_Control");

            entity.Property(e => e.ControlId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ControlID");
            entity.Property(e => e.CreatedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LastModifiedUserID");
            entity.Property(e => e.RiskId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RiskID");
        });

        modelBuilder.Entity<EngagementControlDetail>(entity =>
        {
            entity.ToTable("Engagement_ControlDetails");

            entity.Property(e => e.Attachment).IsUnicode(false);
            entity.Property(e => e.ControlDescription).IsUnicode(false);
            entity.Property(e => e.ControlId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ControlOwner)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasColumnType("text")
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Itsystem).HasColumnName("ITSystem");
            entity.Property(e => e.LatestModifiedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.LatestModifiedUserId).HasColumnType("text");
            entity.Property(e => e.NatureControl)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Origin)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskId)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.ControlFrequencyNavigation).WithMany(p => p.EngagementControlDetails)
                .HasForeignKey(d => d.ControlFrequency)
                .HasConstraintName("FK__Engagemen__Contr__4EB3945D");

            entity.HasOne(d => d.ItsystemNavigation).WithMany(p => p.EngagementControlDetails)
                .HasForeignKey(d => d.Itsystem)
                .HasConstraintName("FK__Engagemen__ITSys__4DBF7024");
        });

        modelBuilder.Entity<EngagementDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Engageme__3214EC07E048D101");

            entity.Property(e => e.ArchivalDate).HasColumnType("datetime");
            entity.Property(e => e.AuditReportDate).HasColumnType("datetime");
            entity.Property(e => e.CaroapplicableFlg).HasColumnName("CAROApplicableFlg");
            entity.Property(e => e.ClientName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EntitySize)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EqcrapplicabiltyFlg).HasColumnName("EQCRApplicabiltyFlg");
            entity.Property(e => e.IcfrreportingApplicableFlg).HasColumnName("ICFRReportingApplicableFlg");
            entity.Property(e => e.LastApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level1ApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.Level1ApprovalUserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Level2ApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.Level2ApprovalUserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ParentEngagementId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PeriodEnd).HasColumnType("datetime");
            entity.Property(e => e.QandAdetailsJson)
                .IsUnicode(false)
                .HasColumnName("QandADetailsJson");

            entity.HasOne(d => d.ApplicableAccountingStandards).WithMany(p => p.EngagementDetails)
                .HasForeignKey(d => d.ApplicableAccountingStandardsId)
                .HasConstraintName("FK__Engagemen__Appli__59904A2C");

            entity.HasOne(d => d.ApplicableAuditingStandards).WithMany(p => p.EngagementDetails)
                .HasForeignKey(d => d.ApplicableAuditingStandardsId)
                .HasConstraintName("FK__Engagemen__Appli__5A846E65");

            entity.HasOne(d => d.AuditFileBasePack).WithMany(p => p.EngagementDetails)
                .HasForeignKey(d => d.AuditFileBasePackId)
                .HasConstraintName("FK__Engagement__Master_AF_BasePack");

            entity.HasOne(d => d.AuditFirmClientDetails).WithMany(p => p.EngagementDetails)
                .HasForeignKey(d => d.AuditFirmClientDetailsId)
                .HasConstraintName("FK__Engagemen__Audit__55BFB948");

            entity.HasOne(d => d.EngagementApprovalStatus).WithMany(p => p.EngagementDetails)
                .HasForeignKey(d => d.EngagementApprovalStatusId)
                .HasConstraintName("FK__Engagemen__Engag__5B78929E");

            entity.HasOne(d => d.EngagementRiskClassification).WithMany(p => p.EngagementDetails)
                .HasForeignKey(d => d.EngagementRiskClassificationId)
                .HasConstraintName("FK_EngagementRiskClassificationId");

            entity.HasOne(d => d.EngagementStatus).WithMany(p => p.EngagementDetails)
                .HasForeignKey(d => d.EngagementStatusId)
                .HasConstraintName("FK_EngagementStatusId");

            entity.HasOne(d => d.EngagementType).WithMany(p => p.EngagementDetails)
                .HasForeignKey(d => d.EngagementTypeId)
                .HasConstraintName("FK_EngagementTYpeId");

            entity.HasOne(d => d.LegalStatus).WithMany(p => p.EngagementDetails)
                .HasForeignKey(d => d.LegalStatusId)
                .HasConstraintName("FK__Engagemen__Legal__56B3DD81");
        });

        modelBuilder.Entity<EngagementDetailsWorklist>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Engageme__3214EC075C9836CF");

            entity.ToTable("EngagementDetailsWorklist");

            entity.Property(e => e.ApprovalTimeStamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Comment).IsUnicode(false);

            entity.HasOne(d => d.EngagementDetails).WithMany(p => p.EngagementDetailsWorklists)
                .HasForeignKey(d => d.EngagementDetailsId)
                .HasConstraintName("FK__Engagemen__Engag__753864A1");

            entity.HasOne(d => d.Status).WithMany(p => p.EngagementDetailsWorklists)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK__Engagemen__Statu__7AF13DF7");
        });

        modelBuilder.Entity<EngagementDi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_FS_DI");

            entity.ToTable("Engagement_DI");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreatedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.CtrlId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CtrlID");
            entity.Property(e => e.Diattachment)
                .IsUnicode(false)
                .HasColumnName("DIAttachment");
            entity.Property(e => e.DiimplementationProcedure).HasColumnName("DIImplementationProcedure");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Itattachment)
                .IsUnicode(false)
                .HasColumnName("ITAttachment");
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserid)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskId)
                .IsUnicode(false)
                .HasColumnName("RiskID");

            entity.HasOne(d => d.DiimplementationProcedureNavigation).WithMany(p => p.EngagementDis)
                .HasForeignKey(d => d.DiimplementationProcedure)
                .HasConstraintName("FK__Engagement_DI__DIImplementationProcedure");

            entity.HasOne(d => d.RiskAssociateWithControlNavigation).WithMany(p => p.EngagementDis)
                .HasForeignKey(d => d.RiskAssociateWithControl)
                .HasConstraintName("FK__Engagement_DI__RiskAssociatedWithControl");
        });

        modelBuilder.Entity<EngagementErrorLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Engageme__3214EC07372A94FF");

            entity.ToTable("EngagementErrorLog");

            entity.Property(e => e.AuditFirmCode).IsUnicode(false);
            entity.Property(e => e.EngagementCode).IsUnicode(false);
            entity.Property(e => e.Error).IsUnicode(false);
            entity.Property(e => e.Process).IsUnicode(false);

            entity.HasOne(d => d.EngagementDetails).WithMany(p => p.EngagementErrorLogs)
                .HasForeignKey(d => d.EngagementDetailsId)
                .HasConstraintName("FK_EngagementDetailsId");
        });

        modelBuilder.Entity<EngagementIkfa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_FS_IKFA");

            entity.ToTable("Engagement_IKFA");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AccountBalance).IsUnicode(false);
            entity.Property(e => e.AppId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AppID");
            entity.Property(e => e.CreatedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Itgscope).HasColumnName("ITGScope");
            entity.Property(e => e.Justification).IsUnicode(false);
            entity.Property(e => e.LastModifiedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UauappId).HasColumnName("UAUAppId");

            entity.HasOne(d => d.Uauapp).WithMany(p => p.EngagementIkfas)
                .HasForeignKey(d => d.UauappId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UauId");
        });

        modelBuilder.Entity<EngagementItemAssertionMapping>(entity =>
        {
            entity.ToTable("Engagement_Item_Assertion_Mapping");

            entity.Property(e => e.AssertionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AssertionID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.Justification).IsUnicode(false);
        });

        modelBuilder.Entity<EngagementItprelement>(entity =>
        {
            entity.ToTable("Engagement_ITPRElements");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Engcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItprocessName)
                .IsUnicode(false)
                .HasColumnName("ITProcessName");
            entity.Property(e => e.UauappId).HasColumnName("UAUAppID");

            entity.HasOne(d => d.Uauapp).WithMany(p => p.EngagementItprelements)
                .HasForeignKey(d => d.UauappId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UAUAPPId");
        });

        modelBuilder.Entity<EngagementIuc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_FS_IUC");

            entity.ToTable("Engagement_IUC");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreatedTimestamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.CtrlId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Iucid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IUCID");
        });

        modelBuilder.Entity<EngagementIucDetail>(entity =>
        {
            entity.ToTable("Engagement_IUC_Details");

            entity.Property(e => e.CreatedTimeStamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId).HasColumnType("text");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Iucdescription)
                .IsUnicode(false)
                .HasColumnName("IUCDescription");
            entity.Property(e => e.Iucid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IUCID");
            entity.Property(e => e.Iucsource)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IUCSource");
            entity.Property(e => e.LastModifiedTieStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId).HasColumnType("text");
            entity.Property(e => e.Origin)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EngagementMappingCtrlBranch>(entity =>
        {
            entity.ToTable("Engagement_Mapping_Ctrl_Branch");

            entity.Property(e => e.BranchId).HasColumnName("BranchID");
            entity.Property(e => e.CtrlId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CtrlID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RiskID");
        });

        modelBuilder.Entity<EngagementMappingRiskBranch>(entity =>
        {
            entity.ToTable("Engagement_Mapping_Risk_Branch");

            entity.Property(e => e.BranchId).HasColumnName("BranchID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskId)
                .IsUnicode(false)
                .HasColumnName("RiskID");
        });

        modelBuilder.Entity<EngagementOetDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_OET_1");

            entity.ToTable("Engagement_OET_Details");

            entity.Property(e => e.Attachment).IsUnicode(false);
            entity.Property(e => e.ControlId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ControlID");
            entity.Property(e => e.CreatedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ItemID");
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LastModifiedUserID");
            entity.Property(e => e.OeId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OE_ID");
            entity.Property(e => e.Oedescription)
                .IsUnicode(false)
                .HasColumnName("OEDescription");
        });

        modelBuilder.Entity<EngagementRait>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_FS_RAIT");

            entity.ToTable("Engagement_RAIT");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AppId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AppID");
            entity.Property(e => e.AutoControls)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.AutoReports)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Complexity)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DataMig)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EngCode)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Factors)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.HistoryOfErrors)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Itstatus)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ITStatus");
            entity.Property(e => e.LastModifiedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Modification)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NoOfUsers)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Pervasivness)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Raitclassification)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("RAITClassification");
            entity.Property(e => e.SisJobs)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UauappId).HasColumnName("UAUAppId");
            entity.Property(e => e.VolumeTrans)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Uauapp).WithMany(p => p.EngagementRaits)
                .HasForeignKey(d => d.UauappId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Id");
        });

        modelBuilder.Entity<EngagementReviewCommentRequest>(entity =>
        {
            entity.ToTable("Engagement_ReviewCommentRequest");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EngCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ModifiedUserId).IsUnicode(false);
            entity.Property(e => e.ReviewCommentId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ReviewDescription).IsUnicode(false);
            entity.Property(e => e.RiskStepCategory).IsUnicode(false);
            entity.Property(e => e.RiskStepId).HasColumnName("RiskStepID");
        });

        modelBuilder.Entity<EngagementReviewCommentResponse>(entity =>
        {
            entity.ToTable("Engagement_ReviewCommentResponse");

            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Response).IsUnicode(false);
            entity.Property(e => e.ReviewReqId).HasColumnName("ReviewReqID");
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.ReviewReq).WithMany(p => p.EngagementReviewCommentResponses)
                .HasForeignKey(d => d.ReviewReqId)
                .HasConstraintName("FK__Engagement_ReviewCommentResponse__ReviewReqID");
        });

        modelBuilder.Entity<EngagementRisk>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_FS_Risk");

            entity.ToTable("Engagement_Risks");

            entity.HasIndex(e => new { e.EngCode, e.ItemCategory, e.RiskCategory }, "IX_Engagement_Risks");

            entity.Property(e => e.CreatedTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.LastApprovalTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Orgin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("orgin");
            entity.Property(e => e.ProcessId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ProcessID");
            entity.Property(e => e.QuestionId)
                .IsUnicode(false)
                .HasColumnName("QuestionID");
            entity.Property(e => e.RiskCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskDescription).IsUnicode(false);
            entity.Property(e => e.RiskId)
                .IsUnicode(false)
                .HasColumnName("RiskID");
            entity.Property(e => e.RiskType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rommflag).HasColumnName("ROMMFlag");
        });

        modelBuilder.Entity<EngagementRiskConfiguration>(entity =>
        {
            entity.ToTable("Engagement_Risk_Configuration");

            entity.Property(e => e.Apaoeapplicability).HasColumnName("APAOEApplicability");
            entity.Property(e => e.Apastapplicability).HasColumnName("APASTApplicability");
            entity.Property(e => e.Diapplicability).HasColumnName("DIApplicability");
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Oetapplicability).HasColumnName("OETApplicability");
            entity.Property(e => e.Rapapplicability).HasColumnName("RAPApplicability");
            entity.Property(e => e.SectionNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Stapplicability).HasColumnName("STApplicability");
            entity.Property(e => e.Uabapplicability).HasColumnName("UABApplicability");
            entity.Property(e => e.Ucapplicability).HasColumnName("UCApplicability");
            entity.Property(e => e.UitlKfaapplicability).HasColumnName("UITL_KFAApplicability");
            entity.Property(e => e.UitlRaitapplicability).HasColumnName("UITL_RAITApplicability");
            entity.Property(e => e.UitlUaeapplicability).HasColumnName("UITL_UAEApplicability");
            entity.Property(e => e.Upapplicability).HasColumnName("UPApplicability");

            entity.HasOne(d => d.Pack).WithMany(p => p.EngagementRiskConfigurations)
                .HasForeignKey(d => d.PackId)
                .HasConstraintName("FK__Engagemen__BasePack");
        });

        modelBuilder.Entity<EngagementRiskControlFrequency>(entity =>
        {
            entity.ToTable("Engagement_Risk_ControlFrequency");

            entity.Property(e => e.ControlFrequecy)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EngagementRiskDetail>(entity =>
        {
            entity.ToTable("Engagement_RiskDetails");

            entity.Property(e => e.CreatedTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ItemID");
            entity.Property(e => e.Justification).IsUnicode(false);
            entity.Property(e => e.LastApprovalTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Orgin)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProcessId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.QuestionId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskCategory)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RiskDescription).IsUnicode(false);
            entity.Property(e => e.RiskId)
                .IsUnicode(false)
                .HasColumnName("RiskID");
        });

        modelBuilder.Entity<EngagementRiskMappedApplicationToBusiness>(entity =>
        {
            entity.ToTable("EngagementRisk_Mapped_Application_to_Business");

            entity.Property(e => e.ApplicationtoBusinessName).IsUnicode(false);
            entity.Property(e => e.Ikfaid).HasColumnName("IKFAId");

            entity.HasOne(d => d.Ikfa).WithMany(p => p.EngagementRiskMappedApplicationToBusinesses)
                .HasForeignKey(d => d.Ikfaid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IKFAId");
        });

        modelBuilder.Entity<EngagementRiskStatus>(entity =>
        {
            entity.ToTable("Engagement_Risk_Status");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreatedTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.LastApprovalTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskProcess).IsUnicode(false);
        });

        modelBuilder.Entity<EngagementRiskSubmissionStatus>(entity =>
        {
            entity.ToTable("Engagement_Risk_SubmissionStatus");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.RiskProcess)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.SubmissionTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.SubmissionUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EngagementRiskUau>(entity =>
        {
            entity.ToTable("EngagementRisk_UAU");

            entity.Property(e => e.AppDb)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AppDB");
            entity.Property(e => e.AppDbdescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AppDBDescription");
            entity.Property(e => e.AppId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AppID");
            entity.Property(e => e.AppInterfaceDetails).IsUnicode(false);
            entity.Property(e => e.AuthMechanism)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Cloudvendor)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Dbdetail)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DBDetail");
            entity.Property(e => e.Dclocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DCLocation");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.HostingDetail)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nature)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Osdetail)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OSDetail");
            entity.Property(e => e.SourceCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EngagementSpActivity>(entity =>
        {
            entity.ToTable("EngagementSpActivity");

            entity.Property(e => e.CreatedTimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EngagementActivityType)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SiteUrl).IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Users).IsUnicode(false);
        });

        modelBuilder.Entity<EngagementStdetail>(entity =>
        {
            entity.ToTable("Engagement_STDetails");

            entity.Property(e => e.AdditionalFactor).HasColumnName("Additional_Factor");
            entity.Property(e => e.Attachment).IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LastModifiedUserID");
            entity.Property(e => e.Origin)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskId).IsUnicode(false);
            entity.Property(e => e.Stdescription)
                .IsUnicode(false)
                .HasColumnName("STDescription");
            entity.Property(e => e.Stid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STId");
        });

        modelBuilder.Entity<EngagementTeamDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Engageme__3214EC07CA732B4E");

            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.EngagementDesignation).WithMany(p => p.EngagementTeamDetails)
                .HasForeignKey(d => d.EngagementDesignationId)
                .HasConstraintName("FK__Engagemen__Engag__6CA31EA0");

            entity.HasOne(d => d.EngagementDetails).WithMany(p => p.EngagementTeamDetails)
                .HasForeignKey(d => d.EngagementDetailsId)
                .HasConstraintName("FK__Engagemen__Engag__6D9742D9");
        });

        modelBuilder.Entity<EngagementUabUp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Eng_FS_UAB");

            entity.ToTable("Engagement_UAB_UP");

            entity.Property(e => e.Attachments).IsUnicode(false);
            entity.Property(e => e.CreatedTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CreatedUserID");
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.LastApprovalTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Orgin)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProcessId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ProcessID");
            entity.Property(e => e.ProcessName).IsUnicode(false);
            entity.Property(e => e.QuestionCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.QuestionId)
                .IsUnicode(false)
                .HasColumnName("QuestionID");
            entity.Property(e => e.QuestionName).IsUnicode(false);
            entity.Property(e => e.Response).IsUnicode(false);

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.EngagementUabUps)
                .HasForeignKey(d => d.Status)
                .HasConstraintName("FK__Eng_FS_UAB__Status");
        });

        modelBuilder.Entity<EngagementWorkPaperAttachment>(entity =>
        {
            entity.ToTable("Engagement_WorkPaper_Attachment");

            entity.Property(e => e.ControlId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimestamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimestamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskProcess)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Url)
                .IsUnicode(false)
                .HasColumnName("URL");
        });

        modelBuilder.Entity<ErrorLog>(entity =>
        {
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000);
            entity.Property(e => e.LogTime).HasColumnType("datetime");
            entity.Property(e => e.LogTraceId).HasMaxLength(50);
        });

        modelBuilder.Entity<ExternalUserAzureAdcreation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__External__3214EC077E91FF87");

            entity.ToTable("ExternalUserAzureADCreation");

            entity.Property(e => e.AzureAdstatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AzureADStatus");
            entity.Property(e => e.RequestId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RequestType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Url)
                .IsUnicode(false)
                .HasColumnName("URL");
            entity.Property(e => e.UserMailId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UserUniqueId)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ExternalUserSharePointAccess>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__External__3214EC07668C202A");

            entity.ToTable("ExternalUserSharePointAccess");

            entity.Property(e => e.RequestType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SharePointUrl)
                .IsUnicode(false)
                .HasColumnName("SharePointURL");
            entity.Property(e => e.Timestamp).HasColumnType("datetime");
            entity.Property(e => e.UserEmail)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserSharePointStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserUniqueId)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FirmUserRequest>(entity =>
        {
            entity.ToTable("FirmUserRequest");

            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RequestType)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.UserInitials)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.UserMailId).IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Designation).WithMany(p => p.FirmUserRequests)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FirmUserRequest_DesignationId");
        });

        modelBuilder.Entity<FslinesView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("FSLinesView");

            entity.Property(e => e.Aggregate).HasMaxLength(300);
            entity.Property(e => e.Cjetotal).HasColumnName("CJETotal");
            entity.Property(e => e.FsLine)
                .HasMaxLength(300)
                .HasColumnName("FS Line");
            entity.Property(e => e.FsLineCodes).HasMaxLength(300);
            entity.Property(e => e.Gjetotal).HasColumnName("GJETotal");
            entity.Property(e => e.Pfy).HasColumnName("PFY");
        });

        modelBuilder.Entity<FsnotesView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("FSNotesView");

            entity.Property(e => e.Cjetotal).HasColumnName("CJETotal");
            entity.Property(e => e.FsLine)
                .HasMaxLength(300)
                .HasColumnName("FS Line");
            entity.Property(e => e.FsNote)
                .HasMaxLength(300)
                .HasColumnName("FS Note");
            entity.Property(e => e.FsNoteCodes).HasMaxLength(300);
            entity.Property(e => e.Gjetotal).HasColumnName("GJETotal");
            entity.Property(e => e.Pfy).HasColumnName("PFY");
        });

        modelBuilder.Entity<GroupingView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("GroupingView");

            entity.Property(e => e.Cjetotal).HasColumnName("CJETotal");
            entity.Property(e => e.Fsnote)
                .HasMaxLength(300)
                .HasColumnName("FSNote");
            entity.Property(e => e.Gjetotal).HasColumnName("GJETotal");
            entity.Property(e => e.Grouping).HasMaxLength(300);
            entity.Property(e => e.GroupingCode).HasMaxLength(300);
            entity.Property(e => e.Pfy).HasColumnName("PFY");
        });

        modelBuilder.Entity<JournalEntry>(entity =>
        {
            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Dt");
            entity.Property(e => e.IsCje)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IsCJE");
            entity.Property(e => e.JournalCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Narration).HasMaxLength(1000);
            entity.Property(e => e.TbdetailId).HasColumnName("TBDetailId");

            entity.HasOne(d => d.Tbdetail).WithMany(p => p.JournalEntries)
                .HasForeignKey(d => d.TbdetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JournalEntries_TBDetails_Id");
        });

        modelBuilder.Entity<MappingAccountingStandardsCountry>(entity =>
        {
            entity.ToTable("Mapping_AccountingStandards_Countries");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.AccountingStandard).WithMany(p => p.MappingAccountingStandardsCountries)
                .HasForeignKey(d => d.AccountingStandardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccStdId");

            entity.HasOne(d => d.Country).WithMany(p => p.MappingAccountingStandardsCountries)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CountryId");
        });

        modelBuilder.Entity<MappingAuditingStandardsAccountingStandard>(entity =>
        {
            entity.ToTable("Mapping_AuditingStandards_AccountingStandards");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.AccStd).WithMany(p => p.MappingAuditingStandardsAccountingStandards)
                .HasForeignKey(d => d.AccStdId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountStdId");

            entity.HasOne(d => d.AuditStd).WithMany(p => p.MappingAuditingStandardsAccountingStandards)
                .HasForeignKey(d => d.AuditStdId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AuditStdId");
        });

        modelBuilder.Entity<MappingEngagementRolesDesignation>(entity =>
        {
            entity.ToTable("Mapping_EngagementRoles_Designation");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<MappingEngagementTypeAccountingStandard>(entity =>
        {
            entity.ToTable("Mapping_EngagementType_AccountingStandards");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.AccStd).WithMany(p => p.MappingEngagementTypeAccountingStandards)
                .HasForeignKey(d => d.AccStdId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccntStdId");

            entity.HasOne(d => d.EngType).WithMany(p => p.MappingEngagementTypeAccountingStandards)
                .HasForeignKey(d => d.EngTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EngTypeId");
        });

        modelBuilder.Entity<MappingLegalStatusAccountingStandard>(entity =>
        {
            entity.ToTable("Mapping_LegalStatus_AccountingStandards");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.AccStd).WithMany(p => p.MappingLegalStatusAccountingStandards)
                .HasForeignKey(d => d.AccStdId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountStandarddId");

            entity.HasOne(d => d.LegalStatus).WithMany(p => p.MappingLegalStatusAccountingStandards)
                .HasForeignKey(d => d.LegalStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LegalStatusId");
        });

        modelBuilder.Entity<MasterAfBasePack>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_AuditFileBasePack");

            entity.ToTable("Master_AF_BasePack");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BasePackCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BasePackName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterAfBasePackSectionConfig>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_A__3214EC075D77A99C");

            entity.ToTable("Master_AF_BasePackSectionConfig");

            entity.Property(e => e.AuditInScope)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CtrlRelUi).HasColumnName("Ctrl_Rel_UI");
            entity.Property(e => e.ExclusionRuleId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InScopeUi).HasColumnName("InScope_UI");
            entity.Property(e => e.ItctrlsApplicableFlg).HasColumnName("ITCtrlsApplicableFlg");
            entity.Property(e => e.MaterialUi).HasColumnName("Material_UI");
            entity.Property(e => e.PrimaryChapterNo)
                .HasMaxLength(225)
                .IsUnicode(false);
            entity.Property(e => e.QualUi).HasColumnName("Qual_UI");
            entity.Property(e => e.RuleId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RuleID");
            entity.Property(e => e.SecondaryChapterNo)
                .HasMaxLength(225)
                .IsUnicode(false);
            entity.Property(e => e.SectionCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SectionCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SectionName).IsUnicode(false);
            entity.Property(e => e.SectionType)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TbUi).HasColumnName("TB_UI");
            entity.Property(e => e.TbflgInclusion).HasColumnName("TBFlgInclusion");

            entity.HasOne(d => d.Pack).WithMany(p => p.MasterAfBasePackSectionConfigs)
                .HasForeignKey(d => d.PackId)
                .HasConstraintName("FK__Master_AF_BasePackSectionConfig_PackId");
        });

        modelBuilder.Entity<MasterAfBasePackSectionDetailsConfig>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_AF_BasePackSectionDetails");

            entity.ToTable("Master_AF_BasePackSectionDetailsConfig");

            entity.Property(e => e.DocumentCode).IsUnicode(false);
            entity.Property(e => e.DocumentType).IsUnicode(false);
            entity.Property(e => e.PhaseName).IsUnicode(false);
            entity.Property(e => e.PrimaryChapterNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RiskStep)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SecondaryChapterNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SectionCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SubSectionCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterAfConSectionExclusionConfig>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_AF_SectionExclusionConfig");

            entity.ToTable("Master_AF_ConSectionExclusionConfig");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DocCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExclusionRuleId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PrimaryChapNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SecChapNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SecChapNO");
            entity.Property(e => e.SectionCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubSectionCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.ExclusionRule).WithMany(p => p.MasterAfConSectionExclusionConfigs)
                .HasForeignKey(d => d.ExclusionRuleId)
                .HasConstraintName("Master_AF_ConSectionExclusionConfig_ExclusionRuleId");
        });

        modelBuilder.Entity<MasterAfCtrlRelConfig>(entity =>
        {
            entity.ToTable("Master_AF_CtrlRel_Config");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Icfrflg).HasColumnName("ICFRFlg");

            entity.HasOne(d => d.SecRuleType).WithMany(p => p.MasterAfCtrlRelConfigs)
                .HasForeignKey(d => d.SecRuleTypeId)
                .HasConstraintName("FK__Master_AF_CtrlRel_Config__SecRuleTypeId");
        });

        modelBuilder.Entity<MasterAfExclusionRule>(entity =>
        {
            entity.HasKey(e => e.RuleId);

            entity.ToTable("Master_AF_ExclusionRules");

            entity.Property(e => e.RuleId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.RuleDesc)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterAfGenSectionExclusionConfig>(entity =>
        {
            entity.ToTable("Master_AF_GenSectionExclusionConfig");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ExclusionRuleId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RuleDescription)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Rule_Description");
            entity.Property(e => e.SectionCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.ExclusionRule).WithMany(p => p.MasterAfGenSectionExclusionConfigs)
                .HasForeignKey(d => d.ExclusionRuleId)
                .HasConstraintName("Master_AF_GenSectionExclusionConfig_ExclusionRuleId");
        });

        modelBuilder.Entity<MasterAfSectionRuleType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_AF_SectionRuleConfiguration");

            entity.ToTable("Master_AF_SectionRuleType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RuleType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterApplicableAccountingStandard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_A__3214EC077BD1996E");

            entity.ToTable("Master_ApplicableAccountingStandards");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Value)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterApplicableAuditingStandard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_A__3214EC07663D73C0");

            entity.ToTable("Master_ApplicableAuditingStandards");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Acronym)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Value)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterApprovalStatus>(entity =>
        {
            entity.ToTable("Master_ApprovalStatus");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterAssertion>(entity =>
        {
            entity.HasKey(e => e.AssertionId).HasName("PK__Master_A__6BC41F1E9F6D13FB");

            entity.ToTable("Master_Assertions");

            entity.Property(e => e.AssertionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AssertionID");
            entity.Property(e => e.AssertionName).IsUnicode(false);
        });

        modelBuilder.Entity<MasterAuditFirmClientStatus>(entity =>
        {
            entity.ToTable("Master_AuditFirmClientStatus");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterAuditfirmStatus>(entity =>
        {
            entity.ToTable("Master_AuditfirmStatus");

            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterBasePackRuleSet>(entity =>
        {
            entity.ToTable("Master_BasePackRuleSet");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.AccStd).WithMany(p => p.MasterBasePackRuleSets)
                .HasForeignKey(d => d.AccStdId)
                .HasConstraintName("FK_Master_BasePackRuleSet_AccStdId");

            entity.HasOne(d => d.AudStd).WithMany(p => p.MasterBasePackRuleSets)
                .HasForeignKey(d => d.AudStdId)
                .HasConstraintName("FK__Master_BasePackRuleSet_AudStdId");

            entity.HasOne(d => d.BasePack).WithMany(p => p.MasterBasePackRuleSets)
                .HasForeignKey(d => d.BasePackId)
                .HasConstraintName("FK__Master_BasePackRuleSet_PackId");

            entity.HasOne(d => d.Country).WithMany(p => p.MasterBasePackRuleSets)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("FK__Master_BasePackRuleSet_CountryId");

            entity.HasOne(d => d.EngType).WithMany(p => p.MasterBasePackRuleSets)
                .HasForeignKey(d => d.EngTypeId)
                .HasConstraintName("FK__Master_BasePackRuleSet__EngTypeId");

            entity.HasOne(d => d.EntityClass).WithMany(p => p.MasterBasePackRuleSets)
                .HasForeignKey(d => d.EntityClassId)
                .HasConstraintName("FK__Master_BasePackRuleSet__EntityClassId");

            entity.HasOne(d => d.LegalStatus).WithMany(p => p.MasterBasePackRuleSets)
                .HasForeignKey(d => d.LegalStatusId)
                .HasConstraintName("FK__Master_BasePackRuleSet_LegalCompanyCategoryId ");
        });

        modelBuilder.Entity<MasterBranchStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MasterBr__3214EC077A24544C");

            entity.ToTable("MasterBranchStatus");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.StatusName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterBranchType>(entity =>
        {
            entity.ToTable("Master_Branch_Type");

            entity.Property(e => e.BranchType)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterChecklist>(entity =>
        {
            entity.HasKey(e => e.ChecklistId);

            entity.ToTable("Master_Checklist");

            entity.Property(e => e.ChecklistId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Checklist_ID");
            entity.Property(e => e.ChecklistName)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("Checklist_Name");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.NoAltQuestionsConf).HasColumnName("No_Alt_Questions_Conf");
        });

        modelBuilder.Entity<MasterChecklistAltQuestion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_Checklist_Alt_Question1");

            entity.ToTable("Master_Checklist_Alt_Question");

            entity.Property(e => e.AltExpectedResponse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("('No')")
                .HasColumnName("Alt_Expected_Response");
            entity.Property(e => e.AltQuestionDesc).HasColumnName("Alt_Question_Desc");
            entity.Property(e => e.ChecklistId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Checklist_ID");
            entity.Property(e => e.Qid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("QID");

            entity.HasOne(d => d.Checklist).WithMany(p => p.MasterChecklistAltQuestions)
                .HasForeignKey(d => d.ChecklistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Master_Checklist_Alt_Question_Master_Checklist");
        });

        modelBuilder.Entity<MasterChecklistQuestion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_Checklist_Question1");

            entity.ToTable("Master_Checklist_Question");

            entity.Property(e => e.ChecklistId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Checklist_ID");
            entity.Property(e => e.ExpectedResponse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("('Yes')")
                .HasColumnName("Expected_Response");
            entity.Property(e => e.GuidanceNote).HasColumnName("Guidance_Note");
            entity.Property(e => e.Qid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("QID");
            entity.Property(e => e.QuestionDesc).HasColumnName("Question_Desc");

            entity.HasOne(d => d.Checklist).WithMany(p => p.MasterChecklistQuestions)
                .HasForeignKey(d => d.ChecklistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Master_Checklist_Question_Master_Checklist");
        });

        modelBuilder.Entity<MasterChecklistType>(entity =>
        {
            entity.ToTable("Master_Checklist_Type");

            entity.Property(e => e.AccStd)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Acc_Std");
            entity.Property(e => e.AudStd)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Aud_Std");
            entity.Property(e => e.ChecklistId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Checklist_ID");
            entity.Property(e => e.DocId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Doc_Id");
            entity.Property(e => e.LegalStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Legal_Status");
            entity.Property(e => e.PackId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Pack_Id");

            entity.HasOne(d => d.Checklist).WithMany(p => p.MasterChecklistTypes)
                .HasForeignKey(d => d.ChecklistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Master_Checklist_Type_Master_Checklist");
        });

        modelBuilder.Entity<MasterCity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_C__3214EC0781E3AD07");

            entity.ToTable("Master_City");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CityName)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.State).WithMany(p => p.MasterCities)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK__Master_Ci__State__756D6ECB");
        });

        modelBuilder.Entity<MasterClassification>(entity =>
        {
            entity.ToTable("Master_Classification");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Classification)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterClientAppointmentStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_C__3214EC071AD0E606");

            entity.ToTable("Master_ClientAppointmentStatus");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterClientBusinessProcessMapping>(entity =>
        {
            entity.ToTable("Master_ClientBusinessProcessMapping");

            entity.Property(e => e.BusinessName)
                .IsUnicode(false)
                .HasColumnName("Business_name");

            entity.HasOne(d => d.AuditfirmClient).WithMany(p => p.MasterClientBusinessProcessMappings)
                .HasForeignKey(d => d.AuditfirmClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_AuditclientId");
        });

        modelBuilder.Entity<MasterCompanyType>(entity =>
        {
            entity.ToTable("Master_CompanyType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterControl>(entity =>
        {
            entity.HasKey(e => e.ControlId).HasName("PK__Master_C__091D9B15E19BA2DD");

            entity.ToTable("Master_Control");

            entity.Property(e => e.ControlId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ControlID");
            entity.Property(e => e.ControlDescription).IsUnicode(false);
        });

        modelBuilder.Entity<MasterControlFrequency>(entity =>
        {
            entity.ToTable("Master_ControlFrequency");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterCountry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_C__3214EC07FDD4D461");

            entity.ToTable("Master_Country");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CountryName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterDesignAndImplProcedure>(entity =>
        {
            entity.ToTable("Master_DesignAndImplProcedure");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Type).IsUnicode(false);
        });

        modelBuilder.Entity<MasterDesignation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_Designation_1");

            entity.ToTable("Master_Designation");

            entity.Property(e => e.Designation)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterDomainApplicability>(entity =>
        {
            entity.ToTable("Master_DomainApplicability");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterEngagementAuditFileConfigRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_E__3214EC07DD0E67CC");

            entity.ToTable("Master_EngagementAuditFileConfigRoles");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RoleName)
                .HasMaxLength(25)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterEngagementCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_E__3214EC07A1711806");

            entity.ToTable("Master_EngagementCategory");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CategoryName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterEngagementOnBoardingType>(entity =>
        {
            entity.ToTable("Master_Engagement_OnBoardingType");

            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterEngagementRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_E__3214EC07AD207AD1");

            entity.ToTable("Master_EngagementRoles");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RoleName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterEngagementStatus>(entity =>
        {
            entity.ToTable("Master_EngagementStatus");

            entity.Property(e => e.EngagementStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterEngagementType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_E__3214EC0738BEFF3E");

            entity.ToTable("Master_EngagementType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EngType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TypeDescription)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterEngagementUserStatus>(entity =>
        {
            entity.ToTable("Master_EngagementUserStatus");

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterEntityClassification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_E__3214EC07B67D26EE");

            entity.ToTable("Master_EntityClassification");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Value)
                .HasMaxLength(25)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterIndustry>(entity =>
        {
            entity.ToTable("Master_Industry");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterIpe>(entity =>
        {
            entity.HasKey(e => e.Ipeid);

            entity.ToTable("Master_IPE");

            entity.Property(e => e.Ipeid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IPEID");
            entity.Property(e => e.Ipedescription).HasColumnName("IPEDescription");
        });

        modelBuilder.Entity<MasterItsystem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Engagement_Risk_ITSsystem");

            entity.ToTable("Master_ITSystem");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Itsystem)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ITSystem");
        });

        modelBuilder.Entity<MasterIuc>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Master_IUC");

            entity.Property(e => e.IucDescription).HasColumnName("IUC_Description");
            entity.Property(e => e.IucId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IUC_Id");
        });

        modelBuilder.Entity<MasterLayerApplicability>(entity =>
        {
            entity.ToTable("Master_LayerApplicability");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterLegalCompanyCategory>(entity =>
        {
            entity.ToTable("Master_LegalCompanyCategories");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FullForm).HasMaxLength(50);
            entity.Property(e => e.LegalCompanyCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterLegalStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_L__3214EC073D1E4001");

            entity.ToTable("Master_LegalStatus");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.StatusName)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.LegalStatusCategoryNavigation).WithMany(p => p.MasterLegalStatuses)
                .HasForeignKey(d => d.LegalStatusCategory)
                .HasConstraintName("FK_LegalCategoryId");
        });

        modelBuilder.Entity<MasterListedType>(entity =>
        {
            entity.ToTable("Master_ListedType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterMajorIndustry>(entity =>
        {
            entity.ToTable("Master_MajorIndustry");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Acronym)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MajorIndustryName)
                .HasMaxLength(2000)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterMappingControl>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_Mapping_Control");

            entity.ToTable("Master_Mapping_Controls");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ControlId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ControlID");
            entity.Property(e => e.RiskId)
                .IsUnicode(false)
                .HasColumnName("RiskID");
        });

        modelBuilder.Entity<MasterMappingIpe>(entity =>
        {
            entity.ToTable("Master_Mapping_IPE");

            entity.Property(e => e.Ipeid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IPEId");
            entity.Property(e => e.Stid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STId");
        });

        modelBuilder.Entity<MasterMappingItemAssertion>(entity =>
        {
            entity.ToTable("Master_Mapping_ItemAssertions");

            entity.Property(e => e.AccStd)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AssertionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AssertionID");
            entity.Property(e => e.AudStd)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ItemID");
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.LegalCategory)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Assertion).WithMany(p => p.MasterMappingItemAssertions)
                .HasForeignKey(d => d.AssertionId)
                .HasConstraintName("FK_Assertion1Id");
        });

        modelBuilder.Entity<MasterMappingIuc>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Master_Mapping_IUC");

            entity.Property(e => e.ControlId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IucId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("IUC_Id");
        });

        modelBuilder.Entity<MasterMappingLayerDomain>(entity =>
        {
            entity.ToTable("Master_Mapping_LayerDomain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Domain)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterMappingOet>(entity =>
        {
            entity.ToTable("Master_Mapping_OET");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ControlId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Control_ID");
            entity.Property(e => e.OeId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OE_ID");
        });

        modelBuilder.Entity<MasterMappingQuestion>(entity =>
        {
            entity.ToTable("Master_Mapping_Questions");

            entity.Property(e => e.AccStd)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AudStd)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ItemID");
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.LegalCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MajIndCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProcessId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ProcessID");
            entity.Property(e => e.QuestionCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.QuestionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("QuestionID");
            entity.Property(e => e.QuestionType)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Process).WithMany(p => p.MasterMappingQuestions)
                .HasForeignKey(d => d.ProcessId)
                .HasConstraintName("FK__MasterFSQuestions__ProcessId");

            entity.HasOne(d => d.Question).WithMany(p => p.MasterMappingQuestions)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK__MasterFSQuestions__QuestionId");
        });

        modelBuilder.Entity<MasterMappingRisk>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_FS_Risks");

            entity.ToTable("Master_Mapping_Risks");

            entity.Property(e => e.AccStd)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AudStd)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ItemID");
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.LegalCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MajIndCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProcessId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ProcessID");
            entity.Property(e => e.QuestionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("QuestionID");
            entity.Property(e => e.RiskCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RiskID");
            entity.Property(e => e.RiskType)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Process).WithMany(p => p.MasterMappingRisks)
                .HasForeignKey(d => d.ProcessId)
                .HasConstraintName("FK__Master_FSRisks__ProcessId");

            entity.HasOne(d => d.Risk).WithMany(p => p.MasterMappingRisks)
                .HasForeignKey(d => d.RiskId)
                .HasConstraintName("FK__MasterFSControl__riskId");
        });

        modelBuilder.Entity<MasterMappingRiskAssertion>(entity =>
        {
            entity.ToTable("Master_Mapping_RiskAssertion");

            entity.Property(e => e.AssertionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AssertionID");
            entity.Property(e => e.AudStd)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Itdomain)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITDomain");
            entity.Property(e => e.Itelement)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITElement");
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ItemID");
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.RiskId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RiskID");

            entity.HasOne(d => d.Assertion).WithMany(p => p.MasterMappingRiskAssertions)
                .HasForeignKey(d => d.AssertionId)
                .HasConstraintName("FK_AsserionId");

            entity.HasOne(d => d.Risk).WithMany(p => p.MasterMappingRiskAssertions)
                .HasForeignKey(d => d.RiskId)
                .HasConstraintName("FK_RiskId");
        });

        modelBuilder.Entity<MasterMappingSt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master");

            entity.ToTable("Master_Mapping_ST");

            entity.Property(e => e.RiskId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Stid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STId");
        });

        modelBuilder.Entity<MasterNature>(entity =>
        {
            entity.ToTable("Master_Nature");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).IsUnicode(false);
        });

        modelBuilder.Entity<MasterOe>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Master_OE");

            entity.Property(e => e.OeDescription).HasColumnName("OE_Description");
            entity.Property(e => e.OeId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OE_ID");
        });

        modelBuilder.Entity<MasterOnBoardingType>(entity =>
        {
            entity.ToTable("Master_OnBoardingType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Type)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterPrivilege>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_Privileges_1");

            entity.ToTable("Master_Privileges");

            entity.Property(e => e.Adatprivileges)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ADATPrivileges");
        });

        modelBuilder.Entity<MasterProcess>(entity =>
        {
            entity.HasKey(e => e.ProcessId).HasName("PK__Master_P__1B39A9764312E93F");

            entity.ToTable("Master_Process");

            entity.Property(e => e.ProcessId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ProcessID");
        });

        modelBuilder.Entity<MasterProcess1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Master_Process$");

            entity.Property(e => e.ProcessId)
                .HasMaxLength(255)
                .HasColumnName("ProcessID");
            entity.Property(e => e.ProcessName).HasMaxLength(255);
        });

        modelBuilder.Entity<MasterQuery>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_Q__3214EC075C3DE606");

            entity.ToTable("Master_Queries");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.QueryDescription).IsUnicode(false);
            entity.Property(e => e.QueryId)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.QueryCategory).WithMany(p => p.MasterQueries)
                .HasForeignKey(d => d.QueryCategoryId)
                .HasConstraintName("FK__Master_Qu__Query__4589517F");
        });

        modelBuilder.Entity<MasterQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Master_Q__0DC06F8CA573920F");

            entity.ToTable("Master_Question");

            entity.Property(e => e.QuestionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("QuestionID");
            entity.Property(e => e.Question).IsUnicode(false);
            entity.Property(e => e.QuestionCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterReviewStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Review_Status");

            entity.ToTable("Master_Review_Status");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterRisk>(entity =>
        {
            entity.HasKey(e => e.RiskId).HasName("PK__Master_R__435363D67655EB02");

            entity.ToTable("Master_Risk");

            entity.Property(e => e.RiskId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RiskID");
            entity.Property(e => e.RiskCat)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterRiskAssociationWithControl>(entity =>
        {
            entity.ToTable("Master_RiskAssociationWithControl");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Type)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterRiskClassification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_E__3214EC072C3EC3C9");

            entity.ToTable("Master_RiskClassification");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Risk)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterRiskItappModulesName>(entity =>
        {
            entity.ToTable("Master_RiskITAppModulesNames");

            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ModuleName).IsUnicode(false);

            entity.HasOne(d => d.AuditfirmClient).WithMany(p => p.MasterRiskItappModulesNames)
                .HasForeignKey(d => d.AuditfirmClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_AuditfirmclientId");
        });

        modelBuilder.Entity<MasterRiskStep>(entity =>
        {
            entity.ToTable("Master_RiskSteps");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RiskStepName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterRiskStepStatus>(entity =>
        {
            entity.ToTable("Master_RiskStep_Status");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Status).IsUnicode(false);
            entity.Property(e => e.StatusDescription)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterRiskType>(entity =>
        {
            entity.ToTable("Master_RiskType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RiskType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterSectionAcronym>(entity =>
        {
            entity.ToTable("Master_SectionAcronyms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Acronym)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ItemID");
            entity.Property(e => e.ItemName).IsUnicode(false);
        });

        modelBuilder.Entity<MasterService>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_S__3214EC07D1F0580B");

            entity.ToTable("Master_Services");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).IsUnicode(false);
            entity.Property(e => e.ServiceName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SubscriptionApplicablity).HasColumnName("Subscription Applicablity");
        });

        modelBuilder.Entity<MasterServiceStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_S__3214EC079B47F8F0");

            entity.ToTable("Master_ServiceStatus");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).IsUnicode(false);
            entity.Property(e => e.StatusName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterSt>(entity =>
        {
            entity.HasKey(e => e.Stid).HasName("PK__Master_S__A60B1C984A0062E2");

            entity.ToTable("Master_ST");

            entity.Property(e => e.Stid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STID");
            entity.Property(e => e.Stdescription)
                .IsUnicode(false)
                .HasColumnName("STDescription");
        });

        modelBuilder.Entity<MasterStAdditionalFactor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_S__3214EC27776A86CA");

            entity.ToTable("Master_ST_Additional_Factors");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.FactorName)
                .HasMaxLength(255)
                .HasColumnName("Factor_Name");
        });

        modelBuilder.Entity<MasterState>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_S__3214EC07196F0789");

            entity.ToTable("Master_State");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.StateName)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.Country).WithMany(p => p.MasterStates)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("FK__Master_St__Count__76619304");
        });

        modelBuilder.Entity<MasterTableName>(entity =>
        {
            entity.HasKey(e => e.TableName);

            entity.Property(e => e.TableName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterTbStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId);

            entity.ToTable("Master_TB_Status");

            entity.Property(e => e.StatusName).HasMaxLength(50);
        });

        modelBuilder.Entity<MasterUserStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_U__3214EC07CC5B43BC");

            entity.ToTable("Master_UserStatus");

            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterUserType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_U__3214EC07F9A040A8");

            entity.ToTable("Master_UserType");

            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterWorklistStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_W__3214EC076112F1B2");

            entity.ToTable("Master_WorklistStatus");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.StatusName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MemberAuditFirmDetail>(entity =>
        {
            entity.HasKey(e => e.MemberFirmRegistrationNumber).HasName("PK__MemberAu__40C96F359594AD96");

            entity.Property(e => e.MemberFirmRegistrationNumber)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DateOfCessation).HasColumnType("datetime");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MemberFirmCertificate).IsUnicode(false);
            entity.Property(e => e.MemberFirmName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.NetworkFirmRegistrationNumber)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<NetworkFirmApproval>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NetworkF__3214EC074E55CC74");

            entity.ToTable("NetworkFirmApproval");

            entity.Property(e => e.ApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.ApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ApprovalUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).HasMaxLength(200);

            entity.HasOne(d => d.NetworkFirmRequest).WithMany(p => p.NetworkFirmApprovals)
                .HasForeignKey(d => d.NetworkFirmRequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NetworkFi__Netwo__7755B73D");

            entity.HasOne(d => d.Status).WithMany(p => p.NetworkFirmApprovals)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NetworkFirmApprovalToApprovalStatusId");
        });

        modelBuilder.Entity<NetworkFirmRequest>(entity =>
        {
            entity.ToTable("NetworkFirmRequest");

            entity.Property(e => e.AfurlId).HasColumnName("AFUrlId");
            entity.Property(e => e.AuditFirmMembershipStatus).HasMaxLength(50);
            entity.Property(e => e.CreatedTimeStamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DateOfcessation)
                .HasColumnType("datetime")
                .HasColumnName("DateOFCessation");
            entity.Property(e => e.LastApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastApprovalUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NetworkFirmName).HasMaxLength(300);
            entity.Property(e => e.NetworkFirmRegistrationCertificate).IsUnicode(false);
            entity.Property(e => e.NetworkFirmRegistrationNumber)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.NetworkFirmRequestId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Pdfurl)
                .IsUnicode(false)
                .HasColumnName("PDFUrl");
            entity.Property(e => e.RequestorUserId)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RequestorUserName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TftimeStamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("TFTimeStamp");
            entity.Property(e => e.TfuserId)
                .IsUnicode(false)
                .HasColumnName("TFUserId");
            entity.Property(e => e.TfuserName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TFUserName");

            entity.HasOne(d => d.Status).WithMany(p => p.NetworkFirmRequests)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK_NetworkFirmRequestToApprovalStatusId");
        });

        modelBuilder.Entity<NetworkFirmTrialInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NetworkF__3214EC0754FFBAEB");

            entity.ToTable("NetworkFirmTrialInfo");

            entity.Property(e => e.TimeStamp).HasColumnType("datetime");
            entity.Property(e => e.UserId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PlanChangeRequest>(entity =>
        {
            entity.ToTable("PlanChangeRequest");

            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Reason)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PlanchangeRequestApproval>(entity =>
        {
            entity.ToTable("PlanchangeRequestApproval");

            entity.Property(e => e.ApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.ApprovalUserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ApprovalUserName).IsUnicode(false);
            entity.Property(e => e.Comments)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.PlanchangeRequest).WithMany(p => p.PlanchangeRequestApprovals)
                .HasForeignKey(d => d.PlanchangeRequestId)
                .HasConstraintName("FK_PlanChangeReqAppId");
        });

        modelBuilder.Entity<RealtimeRequest>(entity =>
        {
            entity.ToTable("Realtime_Requests");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreatedTime).HasColumnType("datetime");
            entity.Property(e => e.ModifiedTime).HasColumnType("datetime");
            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.RequestType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RiskCustomField>(entity =>
        {
            entity.ToTable("Risk_CustomFields");

            entity.Property(e => e.EngCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FieldName).IsUnicode(false);
        });

        modelBuilder.Entity<SampleMappingQuestion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Master_FS_QuestionsSample");

            entity.Property(e => e.AccStd)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AudStd)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ItemID");
            entity.Property(e => e.ItemName).IsUnicode(false);
            entity.Property(e => e.MajIndCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProcessId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ProcessID");
            entity.Property(e => e.QuestionCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.QuestionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("QuestionID");
        });

        modelBuilder.Entity<TandFadminRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TandFAdm__3214EC079BAB3A17");

            entity.ToTable("TandFAdminRequest");

            entity.Property(e => e.CancellationReason).IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirmConMailId)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirmConUserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirmName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RequestId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RequestStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RequestType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Urlid)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("URLId");
        });

        modelBuilder.Entity<TbauditLog>(entity =>
        {
            entity.ToTable("TBAuditLog");

            entity.Property(e => e.Activity)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Dt");
            entity.Property(e => e.Tbid).HasColumnName("TBId");

            entity.HasOne(d => d.Tb).WithMany(p => p.TbauditLogs)
                .HasForeignKey(d => d.Tbid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TBAuditLog_TrialBalance_Id");
        });

        modelBuilder.Entity<Tbdetail>(entity =>
        {
            entity.ToTable("TBDetails");

            entity.Property(e => e.Accode)
                .HasMaxLength(20)
                .HasColumnName("ACCode");
            entity.Property(e => e.Acname)
                .HasMaxLength(300)
                .HasColumnName("ACName");
            entity.Property(e => e.CjesequenceNo).HasColumnName("CJESequenceNo");
            entity.Property(e => e.Cjetotal).HasColumnName("CJETotal");
            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Dt");
            entity.Property(e => e.GjesequenceNo).HasColumnName("GJESequenceNo");
            entity.Property(e => e.Gjetotal).HasColumnName("GJETotal");
            entity.Property(e => e.Grouping).HasMaxLength(300);
            entity.Property(e => e.Pfy).HasColumnName("PFY");
            entity.Property(e => e.Tbid).HasColumnName("TBId");
            entity.Property(e => e.UpdatedBy).HasColumnName("Updated_By");
            entity.Property(e => e.UpdatedDt)
                .HasColumnType("datetime")
                .HasColumnName("Updated_Dt");

            entity.HasOne(d => d.Tb).WithMany(p => p.Tbdetails)
                .HasForeignKey(d => d.Tbid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TBDetails_TrialBalance_Id");
        });

        modelBuilder.Entity<Tbmapping>(entity =>
        {
            entity.ToTable("TBMapping");

            entity.Property(e => e.AccStd)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Acc_Std");
            entity.Property(e => e.Aggregate).HasMaxLength(300);
            entity.Property(e => e.ApSection)
                .HasMaxLength(300)
                .HasColumnName("AP_Section");
            entity.Property(e => e.Fsline)
                .HasMaxLength(300)
                .HasColumnName("FSLine");
            entity.Property(e => e.Fsnote)
                .HasMaxLength(300)
                .HasColumnName("FSNote");
            entity.Property(e => e.Grouping).HasMaxLength(300);
            entity.Property(e => e.Section).HasMaxLength(300);
        });

        modelBuilder.Entity<Tbsignoff>(entity =>
        {
            entity.ToTable("TBSignoff");

            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Dt");
            entity.Property(e => e.Tbid).HasColumnName("TBId");
            entity.Property(e => e.Type)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Tb).WithMany(p => p.Tbsignoffs)
                .HasForeignKey(d => d.Tbid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TBSignoff_TrialBalance_Id");
        });

        modelBuilder.Entity<Tbtickmark>(entity =>
        {
            entity.ToTable("TBTickmarks");

            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Dt");
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Tbid).HasColumnName("TBId");
            entity.Property(e => e.Tmcode)
                .HasMaxLength(10)
                .HasColumnName("TMCode");
            entity.Property(e => e.Tmdescription)
                .HasMaxLength(1000)
                .HasColumnName("TMDescription");
            entity.Property(e => e.UpdatedBy).HasColumnName("Updated_By");
            entity.Property(e => e.UpdatedDt)
                .HasColumnType("datetime")
                .HasColumnName("Updated_Dt");

            entity.HasOne(d => d.Tb).WithMany(p => p.Tbtickmarks)
                .HasForeignKey(d => d.Tbid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TBTickmarks_TrialBalance_Id");
        });

        modelBuilder.Entity<TestingSheetTickmark>(entity =>
        {
            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Dt");
            entity.Property(e => e.ExplanationType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TbdetailId).HasColumnName("TBDetailId");
            entity.Property(e => e.Tmcode)
                .HasMaxLength(10)
                .HasColumnName("TMCode");
            entity.Property(e => e.Tmtype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TMType");

            entity.HasOne(d => d.Tbdetail).WithMany(p => p.TestingSheetTickmarks)
                .HasForeignKey(d => d.TbdetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TestingSheetTickmarks_TBDetails_Id");
        });

        modelBuilder.Entity<ToasterMessage>(entity =>
        {
            entity.ToTable("ToasterMessage");

            entity.Property(e => e.Module)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ToasterHeaderMessage)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ToasterKey)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ToasterMessage1)
                .IsUnicode(false)
                .HasColumnName("ToasterMessage");
            entity.Property(e => e.ToasterSubMesage).IsUnicode(false);
        });

        modelBuilder.Entity<TopNavigationMenuItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TopNavig__3214EC07419EB3AB");

            entity.Property(e => e.Icon).IsUnicode(false);
            entity.Property(e => e.Title).IsUnicode(false);
            entity.Property(e => e.UrlLink).IsUnicode(false);
        });

        modelBuilder.Entity<TopNavigationSubMenuItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TopNavig__3214EC0757946945");

            entity.Property(e => e.Icon).IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UrlLink).IsUnicode(false);

            entity.HasOne(d => d.Menu).WithMany(p => p.TopNavigationSubMenuItems)
                .HasForeignKey(d => d.MenuId)
                .HasConstraintName("FK__TopNaviga__MenuI__7A3223E8");
        });

        modelBuilder.Entity<TrialBalance>(entity =>
        {
            entity.ToTable("TrialBalance");

            entity.Property(e => e.AccStd)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Acc_Std");
            entity.Property(e => e.ApDt)
                .HasColumnType("datetime")
                .HasColumnName("AP_Dt");
            entity.Property(e => e.BranchSubCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CapDt)
                .HasColumnType("datetime")
                .HasColumnName("CAP_Dt");
            entity.Property(e => e.ConsolidationType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EngagementCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsConsolidated).HasDefaultValueSql("((0))");
            entity.Property(e => e.IsHeadOffice).HasDefaultValueSql("((0))");
            entity.Property(e => e.IsReadOnly).HasDefaultValueSql("((0))");
            entity.Property(e => e.IsSignedOff).HasDefaultValueSql("((0))");
            entity.Property(e => e.IsSubsidiary).HasDefaultValueSql("((0))");
            entity.Property(e => e.TestSheetDt)
                .HasColumnType("datetime")
                .HasColumnName("TestSheet_Dt");
        });

        modelBuilder.Entity<UserChangeRequest>(entity =>
        {
            entity.ToTable("User_ChangeRequest");

            entity.Property(e => e.ApproverId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OffBoardedDate)
                .HasColumnType("datetime")
                .HasColumnName("OffBoarded Date");
            entity.Property(e => e.OffBoardingReason).IsUnicode(false);
            entity.Property(e => e.OnBoardedDate)
                .HasColumnType("datetime")
                .HasColumnName("OnBoarded Date");
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RequestType)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserInitials)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.PlanchangereqNavigation).WithMany(p => p.UserChangeRequests)
                .HasForeignKey(d => d.Planchangereq)
                .HasConstraintName("FK_User_ChangeRequest_Planchangereq");

            entity.HasOne(d => d.Privilege).WithMany(p => p.UserChangeRequests)
                .HasForeignKey(d => d.PrivilegeId)
                .HasConstraintName("FK_User_ChangeRequest_PrivilegeId");

            entity.HasOne(d => d.Service).WithMany(p => p.UserChangeRequests)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("FK_User_ChangeRequest_ServiceId");
        });

        modelBuilder.Entity<UserDesignationPrivilegeMapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User_Des__3214EC07DC7EC0D4");

            entity.ToTable("User_DesignationPrivilegeMapping");

            entity.HasOne(d => d.Designation).WithMany(p => p.UserDesignationPrivilegeMappings)
                .HasForeignKey(d => d.DesignationId)
                .HasConstraintName("FK__User_Desi__Desig__7B264821");

            entity.HasOne(d => d.Privilege).WithMany(p => p.UserDesignationPrivilegeMappings)
                .HasForeignKey(d => d.PrivilegeId)
                .HasConstraintName("FK__User_Desi__Privi__7C1A6C5A");
        });

        modelBuilder.Entity<UserDetail>(entity =>
        {
            entity.HasKey(e => e.UserMailId);

            entity.Property(e => e.UserMailId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasOne(d => d.Service).WithMany(p => p.UserDetails)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("FK__UserDetails_Services");
        });

        modelBuilder.Entity<UserPersonaMenuMapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserPers__3214EC07F3841952");

            entity.ToTable("UserPersona_MenuMapping");

            entity.HasOne(d => d.Privilege).WithMany(p => p.UserPersonaMenuMappings)
                .HasForeignKey(d => d.PrivilegeId)
                .HasConstraintName("FK__UserPerso__Privi__00DF2177");

            entity.HasOne(d => d.TopNavigationMenu).WithMany(p => p.UserPersonaMenuMappings)
                .HasForeignKey(d => d.TopNavigationMenuId)
                .HasConstraintName("FK__UserPerso__TopNa__01D345B0");

            entity.HasOne(d => d.TopNavigationSubMenu).WithMany(p => p.UserPersonaMenuMappings)
                .HasForeignKey(d => d.TopNavigationSubMenuId)
                .HasConstraintName("FK__UserPerso__TopNa__02C769E9");
        });

        modelBuilder.Entity<UserPlanChangeList>(entity =>
        {
            entity.ToTable("UserPlanChangeList");

            entity.Property(e => e.CreatedBy).HasColumnName("CreatedBY");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDateTime).HasColumnType("datetime");
            entity.Property(e => e.UserId).IsUnicode(false);

            entity.HasOne(d => d.PlanChangeReq).WithMany(p => p.UserPlanChangeLists)
                .HasForeignKey(d => d.PlanChangeReqId)
                .HasConstraintName("FK_PlanChangeReqId");

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.UserPlanChangeLists)
                .HasForeignKey(d => d.Status)
                .HasConstraintName("FK_StatusofUser");
        });

        modelBuilder.Entity<UserPrivilege>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserPriv__3214EC07C1F49928");

            entity.Property(e => e.ApproverId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OffBoardedDate)
                .HasColumnType("datetime")
                .HasColumnName("OffBoarded Date");
            entity.Property(e => e.OffBoardingReason).IsUnicode(false);
            entity.Property(e => e.OnBoardedDate)
                .HasColumnType("datetime")
                .HasColumnName("OnBoarded Date");
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RequestType)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserInitials)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Privilege).WithMany(p => p.UserPrivileges)
                .HasForeignKey(d => d.PrivilegeId)
                .HasConstraintName("FK__UserPrivi__Privi__04AFB25B");

            entity.HasOne(d => d.Service).WithMany(p => p.UserPrivileges)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("FK_ServiceId");
        });

        modelBuilder.Entity<UserRequest>(entity =>
        {
            entity.HasKey(e => e.ChildRequestId).HasName("PK__UserRequ__6660FE4D9735B464");

            entity.ToTable("UserRequest");

            entity.Property(e => e.ChildRequestId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ApproverId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ApproverName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirmRegistrationNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.LastApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifieduserId)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ParentRequestId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UserInitials)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.UserMailId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("userMailId");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Designation).WithMany(p => p.UserRequests)
                .HasForeignKey(d => d.DesignationId)
                .HasConstraintName("FK__UserReque__Desig__73501C2F");

            entity.HasOne(d => d.FirmDetails).WithMany(p => p.UserRequests)
                .HasForeignKey(d => d.FirmDetailsId)
                .HasConstraintName("FK__UserReque__FirmD__753864A1");

            entity.HasOne(d => d.ParentRequest).WithMany(p => p.UserRequests)
                .HasForeignKey(d => d.ParentRequestId)
                .HasConstraintName("ParentRequestId");

            entity.HasOne(d => d.Privilege).WithMany(p => p.UserRequests)
                .HasForeignKey(d => d.PrivilegeId)
                .HasConstraintName("FK__UserReque__Privi__725BF7F6");

            entity.HasOne(d => d.Service).WithMany(p => p.UserRequests)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("FK_UserReqServiceId");

            entity.HasOne(d => d.UserStatus).WithMany(p => p.UserRequests)
                .HasForeignKey(d => d.UserStatusId)
                .HasConstraintName("FK__UserReque__UserS__74444068");

            entity.HasOne(d => d.UserType).WithMany(p => p.UserRequests)
                .HasForeignKey(d => d.UserTypeId)
                .HasConstraintName("FK__UserReque__UserT__7167D3BD");
        });

        modelBuilder.Entity<UserRequestApproval>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Id");

            entity.ToTable("UserRequestApproval");

            entity.Property(e => e.ApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.ApprovalUserId)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ApprovalUserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ChildRequestId)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.ChildRequest).WithMany(p => p.UserRequestApprovals)
                .HasForeignKey(d => d.ChildRequestId)
                .HasConstraintName("FK__UserReque__Child__6ABAD62E");

            entity.HasOne(d => d.Status).WithMany(p => p.UserRequestApprovals)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK_UserReqToApprovalStatusId");
        });

        modelBuilder.Entity<UserRequestWorkList>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__UserRequ__33A8517A2CF5E0F0");

            entity.ToTable("UserRequestWorkList");

            entity.Property(e => e.RequestId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreateUserId)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.LastApprovalTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastApprovalUserId)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedTimeStamp).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedUserId)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RequestAssignedTo)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RequestAssignedToNames).IsUnicode(false);
            entity.Property(e => e.RequestType)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.ApprovalStatus).WithMany(p => p.UserRequestWorkLists)
                .HasForeignKey(d => d.ApprovalStatusId)
                .HasConstraintName("FK__UserReque__Appro__19AACF41");
        });

        modelBuilder.Entity<WorkList>(entity =>
        {
            entity.ToTable("WorkList");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApprovalTimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ApprovalUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTimeStamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedUserName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Status).WithMany(p => p.WorkLists)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK__WorkList__Status__0D44F85C");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_Clientprimaryindustryid')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_Clientprimaryindustryid
    FOREIGN KEY ([PrimaryIndustryOfClientId]) REFERENCES [dbo].[Master_Industry](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_ListTypeid')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_ListTypeid
    FOREIGN KEY ([ListedTypeId]) REFERENCES [dbo].[Master_ListedType](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_ClientCompanyTypeid')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_ClientCompanyTypeid
    FOREIGN KEY ([CompanyTypeID]) REFERENCES [dbo].[Master_CompanyType](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_ClientCityid')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_ClientCityid
    FOREIGN KEY ([CityId]) REFERENCES [dbo].[Master_City](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_ClientStateid')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_ClientStateid
    FOREIGN KEY ([StateId]) REFERENCES [dbo].[Master_State](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_ClientCountryid')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_ClientCountryid
    FOREIGN KEY ([CountryId]) REFERENCES [dbo].[Master_Country](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_ClientRiskClassifications')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_ClientRiskClassifications
    FOREIGN KEY ([ClientRiskClassification]) REFERENCES [dbo].[Master_RiskType](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_ClientStatusid')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_ClientStatusid
    FOREIGN KEY ([ClientStatusId]) REFERENCES [dbo].[Master_AuditFirmClientStatus](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_ClientApprovalStatusid')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_ClientApprovalStatusid
    FOREIGN KEY ([ApprovalStatusId]) REFERENCES [dbo].[Master_ApprovalStatus](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_ClientAppoinmentstatus')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_ClientAppoinmentstatus
    FOREIGN KEY ([ClientAppoinmentStatus]) REFERENCES [dbo].[Master_ClientAppointmentStatus](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_FirmDetailsid')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_FirmDetailsid
    FOREIGN KEY ([FirmDetailsId]) REFERENCES [dbo].[AuditFirmDetails](Id);
END

IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = 'AuditFirmClientDetailsWorklist' 
                 AND Constraint_Name = 'FK_AuditFirmClientId')
BEGIN
    ALTER TABLE [dbo].[AuditFirmClientDetailsWorklist]
    ADD CONSTRAINT FK_AuditFirmClientWorklistAuditFirmClientId
    FOREIGN KEY ([AuditFirmClientId]) REFERENCES [dbo].[AuditFirmClientDetails](Id);
END

ALTER TABLE [dbo].[EngagementDetails]
ADD EngagementStatusId INT null

	IF NOT EXISTS (SELECT Constraint_Name 
               FROM Information_Schema.Table_Constraints 
               WHERE Table_Name = '[dbo].[EngagementDetails]' 
                 AND Constraint_Name = 'FK_EngagementStatusId')
BEGIN
    ALTER TABLE[dbo].[EngagementDetails]
    ADD CONSTRAINT FK_EngagementStatusId
    FOREIGN KEY ([EngagementStatusId]) REFERENCES [dbo].[Master_EngagementUserStatus] (Id);
END




IF NOT EXISTS (SELECT Constraint_Name FROM Information_Schema.Table_Constraints WHERE Table_Name='[dbo].[EngagementTeamDetails]' AND Constraint_Name='FK__EngStatusId')
BEGIN
ALTER TABLE [dbo].[EngagementTeamDetails]
ADD CONSTRAINT FK__EngStatusId
FOREIGN KEY (EngStatusId) REFERENCES [dbo].[Master_UserStatus](Id);
END
GO


IF COL_LENGTH ('[dbo].[EngagementTeamDetails]' , 'EngStatusId') IS NULL
BEGIN
ALTER TABLE[dbo].[EngagementTeamDetails]
ADD EngStatusId INT
END
GO
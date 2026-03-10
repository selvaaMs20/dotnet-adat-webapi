If COL_LENGTH('EngagementTeamDetails','Status') is Null
BEGIN
	ALTER TABLE [dbo].[EngagementTeamDetails]
	ADD Status int NULL;
END
GO
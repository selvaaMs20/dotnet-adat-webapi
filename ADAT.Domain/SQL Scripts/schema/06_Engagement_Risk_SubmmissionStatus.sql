If COL_LENGTH('Engagement_Risk_SubmissionStatus','RoleID') is Null
BEGIN
	ALTER TABLE [dbo].[Engagement_Risk_SubmissionStatus]
	ADD RoleID int NULL;
END
GO
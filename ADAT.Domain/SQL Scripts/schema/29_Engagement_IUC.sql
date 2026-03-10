If COL_LENGTH('Engagement_IUC','Status') is Null
BEGIN
	ALTER TABLE [dbo].[Engagement_IUC]
	ADD Status int NULL;
END
GO
If COL_LENGTH('Engagement_Risks','ROMMFlag') is Null
BEGIN
	ALTER TABLE [dbo].[Engagement_Risks]
	ADD ROMMFlag bit NULL;
END
GO

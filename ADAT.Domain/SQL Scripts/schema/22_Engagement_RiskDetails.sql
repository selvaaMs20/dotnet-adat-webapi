If COL_LENGTH('Engagement_RiskDetails','ROMMFlag') is not Null
BEGIN
	ALTER TABLE [dbo].[Engagement_RiskDetails]
	drop column ROMMFlag;
END
GO
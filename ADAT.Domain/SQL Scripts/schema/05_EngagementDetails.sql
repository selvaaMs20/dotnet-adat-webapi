If COL_LENGTH('EngagementDetails','OnboardingType') is Not Null
BEGIN
	ALTER TABLE [dbo].[EngagementDetails]
	ALTER Column OnboardingType int NULL;
END
GO


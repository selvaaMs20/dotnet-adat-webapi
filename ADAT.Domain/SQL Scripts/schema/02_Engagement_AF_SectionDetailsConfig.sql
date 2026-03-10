If COL_LENGTH('Engagement_AF_SectionDetailsConfig','PhaseCode') is Null
BEGIN
	ALTER TABLE [dbo].[Engagement_AF_SectionDetailsConfig]
	ADD PhaseCode VARCHAR(50) NULL;
END
GO

If COL_LENGTH('Engagement_AF_SectionDetailsConfig','PhaseName') is Null
BEGIN
	ALTER TABLE [dbo].[Engagement_AF_SectionDetailsConfig]
	ADD PhaseName VARCHAR(MAX) NULL;
END
GO

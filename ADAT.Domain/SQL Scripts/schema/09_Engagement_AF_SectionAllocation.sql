If COL_LENGTH('Engagement_AF_SectionAllocation','Status') is Null
BEGIN
	ALTER TABLE [dbo].[Engagement_AF_SectionAllocation]
	ADD Status int NULL;
END
GO
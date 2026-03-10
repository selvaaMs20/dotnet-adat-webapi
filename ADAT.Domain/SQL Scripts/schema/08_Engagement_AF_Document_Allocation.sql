If COL_LENGTH('Engagement_AF_Document_Allocation','Status') is Null
BEGIN
	ALTER TABLE [dbo].[Engagement_AF_Document_Allocation]
	ADD Status int NULL;
END
GO
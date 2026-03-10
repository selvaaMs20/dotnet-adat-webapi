If COL_LENGTH('Engagement_AP_ST_Details','Attachment') is Null
BEGIN
	ALTER TABLE [dbo].[Engagement_AP_ST_Details]
	ADD Attachment varchar(MAX) NULL;
END
GO
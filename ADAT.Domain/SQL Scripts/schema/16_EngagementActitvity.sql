
IF COL_LENGTH ('[dbo].[EngagementActivity]' , 'Partners') IS NULL
BEGIN
ALTER TABLE[dbo].[EngagementActivity]
ADD Partners VARCHAR(MAX)
END
GO
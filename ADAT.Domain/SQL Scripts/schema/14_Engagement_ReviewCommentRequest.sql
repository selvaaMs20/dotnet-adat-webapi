IF EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Engagement_ReviewCommentRequest' 
    AND COLUMN_NAME = 'CreatedTimeStamp'
)
BEGIN
    ALTER TABLE [dbo].[Engagement_ReviewCommentRequest]
    ALTER COLUMN CreatedTimeStamp DATETIME NULL;
END

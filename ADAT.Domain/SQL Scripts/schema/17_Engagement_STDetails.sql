IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE  TABLE_NAME = 'Engagement_STDetails'
    AND COLUMN_NAME = 'Additional_Factor'
)
BEGIN
    ALTER TABLE [dbo].[Engagement_STDetails]
    ADD Additional_Factor INT NULL; 
END
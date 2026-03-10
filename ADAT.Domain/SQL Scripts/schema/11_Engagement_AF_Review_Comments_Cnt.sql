-- Check if the Engagement_AF_Review_Comments_Cnt table exists
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Engagement_AF_Review_Comments_Cnt')
BEGIN
    -- Check if the table has any rows
    IF (SELECT COUNT(*) FROM [dbo].[Engagement_AF_Review_Comments_Cnt]) = 0
    BEGIN
        -- Drop the table if it has no rows
        DROP TABLE [dbo].[Engagement_AF_Review_Comments_Cnt];
    END
END
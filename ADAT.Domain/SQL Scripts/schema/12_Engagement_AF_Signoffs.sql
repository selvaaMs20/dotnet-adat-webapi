-- Check and modify the Total_Review_Comments column
IF EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE 
        TABLE_NAME = 'Engagement_AF_Signoffs' 
        AND COLUMN_NAME = 'Total_Review_Closed_Comments'
        AND IS_NULLABLE = 'NO'
)
BEGIN
    ALTER TABLE [dbo].[Engagement_AF_Signoffs]
    ALTER COLUMN [Total_Review_Closed_Comments] INT NULL; 
END;


-- Check and modify the Delete_Flg column
IF EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE 
        TABLE_NAME = 'Engagement_AF_Signoffs' 
        AND TABLE_SCHEMA = 'dbo'
        AND COLUMN_NAME = 'Delete_Flg'
        AND IS_NULLABLE = 'NO'
)
BEGIN
    ALTER TABLE [dbo].[Engagement_AF_Signoffs]
    ALTER COLUMN [Delete_Flg] BIT NULL; 
END;
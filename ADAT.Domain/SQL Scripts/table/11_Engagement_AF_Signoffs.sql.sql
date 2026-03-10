-- Check if the Engagement_Af_SignOffs table exists
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Engagement_Af_SignOffs')
BEGIN
    -- Check if the table has any rows
    IF (SELECT COUNT(*) FROM [dbo].[Engagement_Af_SignOffs]) = 0
    BEGIN
        -- Drop the table if it has no rows
        DROP TABLE [dbo].[Engagement_Af_SignOffs];
    END
END

-- Create the table
CREATE TABLE [dbo].[Engagement_AF_Signoffs] (
    [SignOffVersionId] UNIQUEIDENTIFIER PRIMARY KEY,
    [EngCode] VARCHAR(255) NOT NULL,
    [DocNumber]  VARCHAR(50) NULL,
    [UserMailId] VARCHAR(255) NOT NULL,
    [SignOffTimeStamp] DATETIME NOT NULL
);

-- Alter the table to add new columns
ALTER TABLE [dbo].[Engagement_AF_Signoffs]
ADD [Total_Review_Comments] INT NULL,
    [Total_Review_Closed_Comments] INT NOT NULL,
    [Delete_Flg] BIT NOT NULL;


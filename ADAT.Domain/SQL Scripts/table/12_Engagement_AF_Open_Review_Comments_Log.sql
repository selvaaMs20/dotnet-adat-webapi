-- Check if the Engagement_AF_Open_Review_Comments_Log table exists
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Engagement_AF_Open_Review_Comments_Log')
BEGIN
    -- Check if the table has any rows
    IF (SELECT COUNT(*) FROM [dbo].[Engagement_AF_Open_Review_Comments_Log]) = 0
    BEGIN
        -- Drop the table if it has no rows
        DROP TABLE [dbo].[Engagement_AF_Open_Review_Comments_Log];
    END
END

CREATE TABLE [dbo].[Engagement_AF_Open_Review_Comments_Log] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [EngagementCode] VARCHAR(255) NOT NULL,
    [DocumentNumber] VARCHAR(50) NULL,
    [Review_ID] INT  NULL,
    [Signoff_VersionID] UNIQUEIDENTIFIER NOT NULL,
    [Comment] VARCHAR(MAX)  NULL, 
    [RaisedDateTimestamp] DATETIME NOT NULL,
    [ReviewStatus] VARCHAR(50) NULL, 
    [ReviewerUserID] VARCHAR(50) NOT NULL,
    [ReviewerType] VARCHAR(50)  NULL,
    [Responses_Thread] VARCHAR(MAX) NULL ,
	CONSTRAINT [Engagement_AF_Open_Review_Comments_Log_Engagement_AF_Signoffs] 
        FOREIGN KEY ([Signoff_VersionId]) 
        REFERENCES [dbo].[Engagement_AF_Signoffs]([SignOffVersionId])
);

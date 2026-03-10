CREATE TABLE [dbo].[Engagement_AF_Other_FC_Details] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [EngagementCode] VARCHAR(255) NOT NULL,
    [DocumentNumber] VARCHAR(50) NULL,
    [Signoff_VersionId] UNIQUEIDENTIFIER NOT NULL,
    [Discrpncy_Type] VARCHAR(50) NULL,
    [No_Sheets] INT NULL,
    [Sheet_Names] VARCHAR(255) NULL,
    CONSTRAINT [Engagement_AF_Other_FC_Details_Engagement_AF_Signoffs_FK] 
        FOREIGN KEY ([Signoff_VersionID]) 
        REFERENCES [dbo].[Engagement_AF_Signoffs]([SignOffVersionId])
);
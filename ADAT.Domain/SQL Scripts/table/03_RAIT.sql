IF (EXISTS (SELECT * 
                 FROM INFORMATION_SCHEMA.TABLES 
                 WHERE TABLE_SCHEMA = 'dbo' 
                 AND  TABLE_NAME = 'Engagement_RAIT'))
BEGIN
    drop table Engagement_RAIT
END

CREATE TABLE [dbo].[Engagement_RAIT](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[AppID] [varchar](20) NOT NULL,
	[Pervasivness] [varchar](255) NULL,
	[VolumeTrans] [varchar](255) NULL,
	[AutoControls] [varchar](255) NULL,
	[AutoReports] [varchar](255) NULL,
	[HistoryOfErrors] [varchar](255) NULL,
	[ITStatus] [varchar](255) NULL,
	[NoOfUsers] [varchar](255) NULL,
	[Complexity] [varchar](255) NULL,
	[Modification] [varchar](255) NULL,
	[DataMig] [varchar](255) NULL,
	[SisJobs] [varchar](255) NULL,
	[IsWebFacing] [bit] NULL,
	[IsAuditTrial] [bit] NULL,
	[RAITClassification] [varchar](255) NULL,
	[Factors] [varchar](255) NULL,
	[EngCode] [varchar](255) NULL,
	[UAUAppId] [int] NOT NULL,
	[LastModifiedUserId] [varchar](255) NULL,
	[LastModifiedTimestamp] [datetime] NULL,
	[CreatedUserId] [varchar](50) NULL,
	[CreatedTimestamp] [datetime] NULL,
 CONSTRAINT [PK_Engagement_FS_RAIT] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Engagement_RAIT]  WITH CHECK ADD  CONSTRAINT [FK_Id] FOREIGN KEY([UAUAppId])
REFERENCES [dbo].[EngagementRisk_UAU] ([Id])
GO

ALTER TABLE [dbo].[Engagement_RAIT] CHECK CONSTRAINT [FK_Id]
GO



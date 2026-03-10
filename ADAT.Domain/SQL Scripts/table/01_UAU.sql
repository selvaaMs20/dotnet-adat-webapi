IF (EXISTS (SELECT * 
                 FROM INFORMATION_SCHEMA.TABLES 
                 WHERE TABLE_SCHEMA = 'dbo' 
                 AND  TABLE_NAME = 'EngagementRisk_UAU'))
BEGIN
    drop table EngagementRisk_UAU
END

CREATE TABLE [dbo].[EngagementRisk_UAU](
	[AppID] [varchar](20) NOT NULL,
	[AppDB] [varchar](20) NOT NULL,
	[AppDBDescription] [varchar](50) NOT NULL,
	[DBDetail] [varchar](20) NOT NULL,
	[OSDetail] [varchar](20) NOT NULL,
	[AuthMechanism] [varchar](50) NOT NULL,
	[Nature] [varchar](50) NOT NULL,
	[SourceCode] [varchar](50) NOT NULL,
	[DCLocation] [varchar](50) NOT NULL,
	[Cloudvendor] [varchar](20) NOT NULL,
	[IsReportAvailable] [bit] NOT NULL,
	[IsSystemApp] [bit] NOT NULL,
	[AppInterfaceDetails] [varchar](max) NOT NULL,
	[IsNewDeployment] [bit] NOT NULL,
	[EngCode] [varchar](50) NOT NULL,
	[Status] [varchar](50) NOT NULL,
	[CreatedUserId] [varchar](50) NOT NULL,
	[CreatedTimestamp] [datetime] NOT NULL,
	[HostingDetail] [varchar](50) NOT NULL,
	[LastModifiedUserId] [varchar](50) NULL,
	[LastModifiedTimestamp] [datetime] NULL,
	[Id] [int] IDENTITY(1,1) NOT NULL,
 CONSTRAINT [PK_EngagementRisk_UAU] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO



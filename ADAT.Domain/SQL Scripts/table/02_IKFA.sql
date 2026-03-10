IF (EXISTS (SELECT * 
                 FROM INFORMATION_SCHEMA.TABLES 
                 WHERE TABLE_SCHEMA = 'dbo' 
                 AND  TABLE_NAME = 'Engagement_IKFA'))
BEGIN
    drop table Engagement_IKFA
END

CREATE TABLE [dbo].[Engagement_IKFA](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[AppID] [varchar](20) NULL,
	[IsAutomatedControl] [bit] NULL,
	[IsAccessSecurity] [bit] NULL,
	[ITGScope] [bit] NULL,
	[AutoCalc] [bit] NULL,
	[IsComplex] [bit] NULL,
	[IsRelevence] [bit] NULL,
	[Justification] [varchar](max) NULL,
	[AccountBalance] [varchar](max) NULL,
	[EngCode] [varchar](50) NULL,
	[CreatedUserId] [varchar](50) NULL,
	[CreatedTimestamp] [datetime] NULL,
	[UAUAppId] [int] NOT NULL,
	[LastModifiedUserId] [varchar](50) NULL,
	[LastModifiedTimestamp] [datetime] NULL,
	[SysGenRep] [bit] NULL,
 CONSTRAINT [PK_Engagement_FS_IKFA] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[Engagement_IKFA]  WITH CHECK ADD  CONSTRAINT [FK_UauId] FOREIGN KEY([UAUAppId])
REFERENCES [dbo].[EngagementRisk_UAU] ([Id])
GO

ALTER TABLE [dbo].[Engagement_IKFA] CHECK CONSTRAINT [FK_UauId]
GO




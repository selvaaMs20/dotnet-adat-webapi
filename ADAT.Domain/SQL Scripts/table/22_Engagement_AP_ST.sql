/****** Object:  Table [dbo].[Engagement_AP_ST]    Script Date: 04-07-2024 23:34:03 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Engagement_AP_ST](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EngCode] [varchar](50) NULL,
	[ItemId] [varchar](20) NULL,
	[ItemCategory] [varchar](10) NULL,
	[RiskID] [varchar](50) NULL,
	[STID] [varchar](50) NULL,
	[Status] [int] NULL,
	[CreatedUserID] [varchar](100) NULL,
	[CreatedTimestamp] [datetime] NULL,
	[LastModifiedUserID] [varchar](100) NULL,
	[LastModifiedTimeStamp] [datetime] NULL,
 CONSTRAINT [PK_Engagement_AP_ST_1] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO



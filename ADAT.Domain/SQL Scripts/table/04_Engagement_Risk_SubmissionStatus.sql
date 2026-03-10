/****** Object:  Table [dbo].[Engagement_Risk_SubmissionStatus]    Script Date: 21-05-2024 16:46:40 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Engagement_Risk_SubmissionStatus](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[EngCode] [varchar](50) NULL,
	[PackId] [int] NULL,
	[ItemId] [varchar](20) NULL,
	[ItemCategory] [varchar](10) NULL,
	[ItemName] [varchar](max) NULL,
	[RiskProcess] [varchar](20) NULL,
	[Status] [int] NULL,
	[SubmissionUserId] [varchar](100) NULL,
	[SubmissionTimeStamp] [datetime] NULL,
 CONSTRAINT [PK_Engagement_Risk_SubmissionStatus] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO



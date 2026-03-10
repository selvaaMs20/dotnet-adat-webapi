/****** Object:  Table [dbo].[Engagement_AF_SignOff_Details]    Script Date: 6/28/2024 7:00:02 AM 
DROP TABLE IF EXISTS [dbo].[Engagement_AF_SignOff_Details]
******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Engagement_AF_SignOff_Details](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EngagementCode] [varchar](255) NOT NULL,
	[DocumentNumber] [varchar](25) NULL,
	[SignOffVersionId] [int] NULL,
	[SignedUserMailId] [varchar](100) NULL,
	[SignedOffTimeStamp] [datetime] NULL,
	[TotalReviewComments] [int] NULL,
	[TotalReviewCommentsClosed] [int] NULL,
	[DeleteFlag] [bit] NULL,
	[DocumentUrl] [varchar](255) NULL,
 CONSTRAINT [PK_Engagement_AF_SignOff_Details] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO



/****** Object:  Table [dbo].[Engagement_AF_SingOff_Open_Comments]    Script Date: 6/28/2024 6:58:45 AM 
DROP TABLE IF EXISTS [dbo].[Engagement_AF_SingOff_Open_Comments]
******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Engagement_AF_SingOff_Open_Comments](
	[CommentId] [int] IDENTITY(1,1) NOT NULL,
	[SignOffId] [int] NULL,
	[ReviewId] [int] NULL,
	[ReviewComment] [varchar](max) NULL,
	[ReviewedTimeStamp] [datetime] NULL,
	[ReviewedByUserId] [varchar](100) NULL,
	[ResponseThread] [varchar](max) NULL,
 CONSTRAINT [PK_Engagement_AF_SingOff_Open_Comments] PRIMARY KEY CLUSTERED 
(
	[CommentId] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[Engagement_AF_SingOff_Open_Comments]  WITH CHECK ADD  CONSTRAINT [FK_Engagement_AF_SingOff_Open_Comments_Engagement_AF_SignOff_Details] FOREIGN KEY([SignOffId])
REFERENCES [dbo].[Engagement_AF_SignOff_Details] ([Id])
GO

ALTER TABLE [dbo].[Engagement_AF_SingOff_Open_Comments] CHECK CONSTRAINT [FK_Engagement_AF_SingOff_Open_Comments_Engagement_AF_SignOff_Details]
GO



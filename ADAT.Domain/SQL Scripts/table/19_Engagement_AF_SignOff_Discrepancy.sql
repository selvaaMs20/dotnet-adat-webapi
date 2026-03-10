/****** Object:  Table [dbo].[Engagement_AF_SignOff_Discrepancy]    Script Date: 6/28/2024 6:59:39 AM 
DROP TABLE IF EXISTS [dbo].[Engagement_AF_SignOff_Discrepancy]
******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Engagement_AF_SignOff_Discrepancy](
	[DiscrepancyId] [int] IDENTITY(1,1) NOT NULL,
	[SignOffId] [int] NULL,
	[Type] [varchar](50) NULL,
	[NoOfSheets] [int] NULL,
	[Count] [int] NULL,
 CONSTRAINT [PK_Engagement_AF_SignOff_Discrepancy] PRIMARY KEY CLUSTERED 
(
	[DiscrepancyId] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Engagement_AF_SignOff_Discrepancy]  WITH CHECK ADD  CONSTRAINT [FK_Engagement_AF_SignOff_Discrepancy_Engagement_AF_SignOff_Details] FOREIGN KEY([SignOffId])
REFERENCES [dbo].[Engagement_AF_SignOff_Details] ([Id])
GO

ALTER TABLE [dbo].[Engagement_AF_SignOff_Discrepancy] CHECK CONSTRAINT [FK_Engagement_AF_SignOff_Discrepancy_Engagement_AF_SignOff_Details]
GO



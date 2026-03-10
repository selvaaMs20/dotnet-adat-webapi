/****** Object:  Table [dbo].[Master_Branch_Type]    Script Date: 20-05-2024 15:20:03 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Master_Branch_Type](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BranchType] [varchar](200) NULL,
 CONSTRAINT [PK_Master_Branch_Type] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Master_Branch_Type] ON 
GO
INSERT [dbo].[Master_Branch_Type] ([Id], [BranchType]) VALUES (1, N'Head Office')
GO
INSERT [dbo].[Master_Branch_Type] ([Id], [BranchType]) VALUES (2, N'Branch/Division/Unit')
GO
INSERT [dbo].[Master_Branch_Type] ([Id], [BranchType]) VALUES (3, N'Subsidiary')
GO
INSERT [dbo].[Master_Branch_Type] ([Id], [BranchType]) VALUES (4, N'Standalone Consolidation')
GO
SET IDENTITY_INSERT [dbo].[Master_Branch_Type] OFF
GO

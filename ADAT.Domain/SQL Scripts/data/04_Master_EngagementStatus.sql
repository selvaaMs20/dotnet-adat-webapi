SET IDENTITY_INSERT [dbo].[Master_EngagementStatus] ON 
GO
INSERT [dbo].[Master_EngagementStatus] ([Id], [EngagementStatus]) VALUES (1, N'Inactive')
INSERT [dbo].[Master_EngagementStatus] ([Id], [EngagementStatus]) VALUES (2, N'Active')
INSERT [dbo].[Master_EngagementStatus] ([Id], [EngagementStatus]) VALUES (3, N'Pending Archival')
INSERT [dbo].[Master_EngagementStatus] ([Id], [EngagementStatus]) VALUES (4, N'Archived')
INSERT [dbo].[Master_EngagementStatus] ([Id], [EngagementStatus]) VALUES (5, N'Pending Retrieval')
INSERT [dbo].[Master_EngagementStatus] ([Id], [EngagementStatus]) VALUES (6, N'Retrieved')
INSERT [dbo].[Master_EngagementStatus] ([Id], [EngagementStatus]) VALUES (7, N'Reported')
INSERT [dbo].[Master_EngagementStatus] ([Id], [EngagementStatus]) VALUES (8, N'Deleted')
SET IDENTITY_INSERT [dbo].[Master_EngagementStatus] OFF
GO
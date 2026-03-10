IF EXISTS (SELECT* FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Engagement_AF_SingOff_Closed_Comments' and COLUMN_NAME ='ReviewId' and DATA_TYPE = 'int')
BEGIN
	ALTER TABLE Engagement_AF_SingOff_Closed_Comments
    DROP COLUMN ReviewId;
END
GO

--update review id column data type int to guid
If COL_LENGTH('Engagement_AF_SingOff_Closed_Comments','ReviewId') is Null
BEGIN
	ALTER TABLE [dbo].[Engagement_AF_SingOff_Closed_Comments]
	ADD ReviewId uniqueidentifier;
END
GO



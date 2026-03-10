
EXEC sp_rename '[dbo].[Engagement_IKFA].AutoCalcSisGenRep',  'AutoCalc', 'COLUMN';

ALTER TABLE [dbo].[Engagement_IKFA]
ADD SysGenRep bit;
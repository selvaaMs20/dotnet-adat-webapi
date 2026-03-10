IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'EngagementSpActivity' 
               AND COLUMN_NAME = 'Partners')
BEGIN
    ALTER TABLE EngagementSpActivity
    ADD Partners NVARCHAR(MAX) NULL;
END
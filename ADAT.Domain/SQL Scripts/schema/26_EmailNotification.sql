IF EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'EmailNotification' 
      AND COLUMN_NAME = 'MailTo'
)
BEGIN
    ALTER TABLE [dbo].[EmailNotification]
    ALTER COLUMN MailTo nvarchar(max) NOT NULL;
END

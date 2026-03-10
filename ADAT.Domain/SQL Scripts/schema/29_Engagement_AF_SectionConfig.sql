IF EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Engagement_AF_SectionConfig'
    AND COLUMN_NAME = 'PrimaryChapterNo'
)
BEGIN
    ALTER TABLE Engagement_AF_SectionConfig
    ALTER COLUMN PrimaryChapterNo VARCHAR(225);
END
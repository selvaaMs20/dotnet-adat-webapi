IF EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Master_AF_BasePackSectionConfig'
    AND COLUMN_NAME = 'SecondaryChapterNo'
)
BEGIN
    ALTER TABLE Master_AF_BasePackSectionConfig
    ALTER COLUMN SecondaryChapterNo VARCHAR(225);
END


IF EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Master_AF_BasePackSectionConfig'
    AND COLUMN_NAME = 'PrimaryChapterNo'
)
BEGIN
    ALTER TABLE Master_AF_BasePackSectionConfig
    ALTER COLUMN PrimaryChapterNo VARCHAR(225);
END

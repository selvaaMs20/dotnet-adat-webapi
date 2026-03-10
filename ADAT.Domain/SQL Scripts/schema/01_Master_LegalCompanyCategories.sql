-- Step 1: Add the new column
ALTER TABLE [dbo].[Master_LegalCompanyCategories]
ADD FullForm NVARCHAR(50);

-- Step 2: Update the new column with the desired values
UPDATE [dbo].[Master_LegalCompanyCategories]
SET FullForm = CASE
    WHEN Id = 1 THEN 'Company'
    WHEN Id = 2 THEN 'LLP'
    WHEN Id = 3 THEN 'Non-Corporate'
    WHEN Id = 4 THEN 'Any'
END;

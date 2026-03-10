CREATE TABLE DataSeedLog (
    Id INT IDENTITY(1,1) PRIMARY KEY, 
    TableName NVARCHAR(255) NOT NULL,
    PreviousRowCount INT NULL,
    FileName NVARCHAR(255) NOT NULL,
    UploadedBy NVARCHAR(255) NOT NULL,
    UserMailId NVARCHAR(255) NOT NULL,
    UploadTime DATETIME NOT NULL,
    RowsInserted INT NOT NULL,
    TotalRows INT NOT NULL, 
    Status NVARCHAR(50) NULL,
    IsBatchUpload BIT NULL,
    BatchSize INT NULL
);

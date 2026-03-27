CREATE TABLE [dbo].[Files]
(
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [FileName] NVARCHAR(255) NOT NULL,
    [OriginalFileName] NVARCHAR(255) NULL,
    [FileExtension] NVARCHAR(20) NULL,
    [ContentType] NVARCHAR(100) NULL,
    [FileSize] BIGINT NOT NULL,
    [StoragePath] NVARCHAR(500) NULL,
    [FileUrl] NVARCHAR(1000) NULL,
    [Checksum] NVARCHAR(128) NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [CreatedBy] NVARCHAR(100) NULL,
    [CreatedDate] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [ModifiedBy] NVARCHAR(100) NULL,
    [ModifiedDate] DATETIME2 NULL
);
GO
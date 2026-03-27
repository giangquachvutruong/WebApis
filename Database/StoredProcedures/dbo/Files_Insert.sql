CREATE PROCEDURE [dbo].[Files_Insert]
    @FileName NVARCHAR(255),
    @OriginalFileName NVARCHAR(255),
    @FileExtension NVARCHAR(20),
    @ContentType NVARCHAR(100),
    @FileSize BIGINT,
    @StoragePath NVARCHAR(500),
    @FileUrl NVARCHAR(1000),
    @Checksum NVARCHAR(128),
    @CreatedBy NVARCHAR(100),
    @NewId INT OUTPUT
AS
BEGIN
    INSERT INTO [dbo].[Files]
    (
        FileName, OriginalFileName, FileExtension, ContentType,
        FileSize, StoragePath, FileUrl, Checksum,
        CreatedBy
    )
    VALUES
    (
        @FileName, @OriginalFileName, @FileExtension, @ContentType,
        @FileSize, @StoragePath, @FileUrl, @Checksum,
        @CreatedBy
    );

    SET @NewId = SCOPE_IDENTITY();
END
GO
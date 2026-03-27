CREATE PROCEDURE [dbo].[Files_GetById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [Id],
        [FileName],
        [OriginalFileName],
        [FileExtension],
        [ContentType],
        [FileSize],
        [StoragePath],
        [FileUrl],
        [Checksum],
        [IsDeleted],
        [CreatedBy],
        [CreatedDate],
        [ModifiedBy],
        [ModifiedDate]
    FROM
        [dbo].[Files]
    WHERE
        [Id] = @Id
        AND [IsDeleted] = 0;
END;
GO
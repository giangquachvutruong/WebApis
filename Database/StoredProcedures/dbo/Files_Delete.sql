CREATE PROCEDURE [dbo].[Files_Delete]
    @Id INT,
    @ModifiedBy NVARCHAR(100)
AS
BEGIN
    UPDATE [dbo].[Files]
    SET IsDeleted = 1,
        ModifiedBy = @ModifiedBy,
        ModifiedDate = SYSUTCDATETIME()
    WHERE Id = @Id;
END
GO
CREATE PROCEDURE [dbo].[Files_GetAll]
AS
BEGIN
    SELECT *
    FROM [dbo].[Files]
    WHERE IsDeleted = 0
    ORDER BY CreatedDate DESC;
END
GO
using Dapper;
using System.Data;
using Microsoft.Data.SqlClient;
using WebApis.Models.Databases;
using WebApis.Repositories.Procedures;

namespace WebApis.Repositories.Dapper
{
    public class FileRepository(IConfiguration configuration)
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        private IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);

        // INSERT
        public async Task<int> InsertAsync(FileEntity file)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@FileName", file.FileName);
            parameters.Add("@OriginalFileName", file.OriginalFileName);
            parameters.Add("@FileExtension", file.FileExtension);
            parameters.Add("@ContentType", file.ContentType);
            parameters.Add("@FileSize", file.FileSize);
            parameters.Add("@StoragePath", file.StoragePath);
            parameters.Add("@FileUrl", file.FileUrl);
            parameters.Add("@Checksum", file.Checksum);
            parameters.Add("@CreatedBy", file.CreatedBy);
            parameters.Add("@NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                Constants.FilesInsertProcedureName,
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("@NewId");
        }

        // GET BY ID
        public async Task<FileEntity?> GetByIdAsync(int id)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            return await connection.QueryFirstOrDefaultAsync<FileEntity>(
                Constants.FilesGetByIdProcedureName,
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        // GET ALL
        public async Task<IEnumerable<FileEntity>> GetAllAsync()
        {
            using var connection = CreateConnection();

            return await connection.QueryAsync<FileEntity>(
                Constants.FilesGetAllProcedureName,
                commandType: CommandType.StoredProcedure
            );
        }

        // SOFT DELETE
        public async Task DeleteAsync(int id, string modifiedBy)
        {
            using var connection = CreateConnection();

            await connection.ExecuteAsync(
                Constants.FilesDeleteProcedureName,
                new { Id = id, ModifiedBy = modifiedBy },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}

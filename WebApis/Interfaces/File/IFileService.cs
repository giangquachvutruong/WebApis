using WebApis.Models.Databases;

namespace WebApis.Interfaces.File
{
    public interface IFileService
    {
        Task<int> InsertAsync(FileEntity file);
        Task<FileEntity?> GetByIdAsync(int id);
        Task<IEnumerable<FileEntity>> GetAllAsync();
        Task DeleteAsync(int id, string modifiedBy);
    }
}

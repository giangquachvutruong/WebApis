using WebApis.Interfaces.File;
using WebApis.Models.Databases;
using WebApis.Repositories.Dapper;

namespace WebApis.Implementations.File
{
    public class FileService (FileRepository fileRepository) : IFileService
    {
        private readonly FileRepository _fileRepository = fileRepository;

        // INSERT
        public async Task<int> InsertAsync(FileEntity file)
        {
            return await _fileRepository.InsertAsync(file);
        }

        // GET BY ID
        public async Task<FileEntity?> GetByIdAsync(int id)
        {
            return await _fileRepository.GetByIdAsync(id);
        }

        // GET ALL
        public async Task<IEnumerable<FileEntity>> GetAllAsync()
        {
            return await _fileRepository.GetAllAsync();
        }

        // SOFT DELETE
        public async Task DeleteAsync(int id, string modifiedBy)
        {
            await _fileRepository.DeleteAsync(id, modifiedBy);
        }
    }
}

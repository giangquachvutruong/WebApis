using WebApis.Models.Databases;
using Microsoft.EntityFrameworkCore;

namespace WebApis.Repositories.Entity
{
    public class FileService(AppDbContext context)
    {
        private readonly AppDbContext _context = context;

        public async Task<int> CreateAsync(FileEntity file)
        {
            _context.Files.Add(file);
            await _context.SaveChangesAsync();
            return file.Id;
        }

        public async Task<FileEntity?> GetByIdAsync(int id)
        {
            ////Using Stored Procedure with EF Core
            //var files = await _context.Files
            //.FromSqlRaw("EXEC sp_Files_GetById @Id = {0}", id)
            //.ToListAsync();

            return await _context.Files
                .FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted);
        }

        public async Task DeleteAsync(int id, string user)
        {
            var file = await _context.Files.FindAsync(id);
            if (file == null) return;

            file.IsDeleted = true;
            file.ModifiedBy = user;
            file.ModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}

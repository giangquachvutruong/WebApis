using Microsoft.EntityFrameworkCore;
using WebApis.Models.Databases;

namespace WebApis.Repositories.Entity
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<FileEntity> Files => Set<FileEntity>();
    }
}

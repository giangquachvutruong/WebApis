using WebApis.Interfaces.File;
using WebApis.Repositories.Dapper;
using WebApis.Repositories.Entity;

namespace WebApis.Extensions
{
    public static class ServiceConfigurations
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<FileService>();
            services.AddScoped<FileRepository>();
            services.AddScoped<IFileService, Implementations.File.FileService>();

            return services;
        }
    }
}

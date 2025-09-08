using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Interfaces;

namespace Web.Persistence
{
    public static class ServiceDatabase
    {
        public static void AddDataBaseService(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Sqlite");
            services.AddDbContext<AppDbContext>(x => x.UseSqlite(connectionString));
            services.AddScoped<IRepositoryUser, RepositoryUser>();
            services.AddScoped<IRepositoryUser, RepositoryUser>();
            services.AddScoped<IRepositoryConta, RepositoryConta>();
            services.AddScoped<IRepositoryContaUser, RepositoryContaUser>();
            services.AddScoped<IRepositoryContasUsuarioView, RepositoryContasUsuarioView>();
            services.AddScoped<IUnityOfWork, UnitOfWork>();
        }
    }
}

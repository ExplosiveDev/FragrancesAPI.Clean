using Fragrances.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fragrances.Persistence
{
    public static class DataAccessExtension
    {
        public static IServiceCollection AddDataAccess(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            services.AddDbContext<FragrancesDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString(nameof(FragrancesDbContext)));
            });

            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }
    }
}

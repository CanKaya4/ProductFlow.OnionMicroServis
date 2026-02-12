using Log.Domain;
using Log.Infrastructure.DbContext;
using Log.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Log.Infrastructure.Services
{
    public static class InfrastructureRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {

            services.AddSingleton<LogDbContext>();
            services.AddScoped<ILogRepository,LogRepository>();
            return services;
        }
    }
}

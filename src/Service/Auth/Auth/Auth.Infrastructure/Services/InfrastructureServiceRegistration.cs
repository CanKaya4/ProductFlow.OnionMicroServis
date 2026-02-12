using Auth.Application.Interfaces;
using Auth.Domain.Entities;
using Auth.Domain.Settings;
using Auth.Infrastructure.Concrete;
using Auth.Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;


namespace Auth.Infrastructure.Services
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AuthDbContext>(opt =>
                opt.UseNpgsql(config.GetConnectionString("PostgreConnection"))
                   .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

            services.AddIdentity<AppUser, AppRole>(options => {
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
                })
            .AddEntityFrameworkStores<AuthDbContext>()
            .AddDefaultTokenProviders();

            services.Configure<JwtSettings>(config.GetSection("JwtSettings"));
           
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
    }
}

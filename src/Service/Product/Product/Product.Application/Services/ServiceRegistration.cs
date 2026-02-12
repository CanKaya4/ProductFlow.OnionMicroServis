using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Product.Application.Common.Behaviors;
using Product.Application.Features.Validators.Category;
using Product.Application.Features.Validators.Product;
using Product.Application.Mapping.Category;
using Product.Application.Mapping.Product;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
namespace Product.Application.Services
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddValidatorsFromAssembly(typeof(ProductAddValidator).Assembly);
            services.AddValidatorsFromAssembly(typeof(CategoryAddValidator).Assembly);
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<ProductMapping>();
                cfg.AddProfile<CategoryMapping>();
            });
            
            services.AddMediatR(cfg => {
                cfg.RegisterServicesFromAssembly(typeof(ServiceRegistration).Assembly);
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            });
            return services;
        }
    }
}

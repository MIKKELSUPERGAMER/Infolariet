using Infolariet.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<InfolarietDbContext>(opts =>
                opts.UseSqlServer(config.GetConnectionString("Default"))); //de andre connectionstrings er til entity framework, burde nok også ændres så de også tager connectionstring fra appsettings.json....

            return services;
        }
    }
}

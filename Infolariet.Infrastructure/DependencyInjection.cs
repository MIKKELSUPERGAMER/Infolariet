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
                opts.UseSqlServer(config.GetConnectionString("Default"))); //connectionstringen står kun i appsettings.json (EF-værktøjerne læser den samme fil, se InfolarietDbContextFactory.cs)

            return services;
        }
    }
}

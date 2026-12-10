using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Data
{
    public class InfolarietDbContextFactory : IDesignTimeDbContextFactory<InfolarietDbContext>
    {
        public InfolarietDbContext CreateDbContext(string[] args)
        {
            // Bruges kun af EF-værktøjerne (Add-Migration / dotnet ef). Connectionstringen hentes fra API'ens appsettings.json,
            // så den kun står ét sted. Er API'en startprojekt, ligger filen i mappen vi står i, ellers i ../Infolariet.API
            string apiFolder = File.Exists("appsettings.json")
                ? Directory.GetCurrentDirectory()
                : Path.Combine(Directory.GetCurrentDirectory(), "..", "Infolariet.API");
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(apiFolder)
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<InfolarietDbContext>();
            optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

            return new InfolarietDbContext(optionsBuilder.Options);
        }
    }
}

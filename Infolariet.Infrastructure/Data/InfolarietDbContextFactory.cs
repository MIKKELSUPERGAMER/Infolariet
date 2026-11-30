using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Data
{
    public class InfolarietDbContextFactory : IDesignTimeDbContextFactory<InfolarietDbContext>
    {
        public InfolarietDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<InfolarietDbContext>();
            optionsBuilder.UseSqlServer("Server=infolariet-db,1433;Database=InfolarietDB;User ID=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;");

            return new InfolarietDbContext(optionsBuilder.Options);
        }
    }
}

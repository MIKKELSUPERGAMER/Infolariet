using Infolariet.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.EntityConfiguration
{
    public class AdminConfiguration : IEntityTypeConfiguration<Admin>
    {
        public void Configure(EntityTypeBuilder<Admin> builder)
        {
            builder.HasKey(a => a.ID);

            // JWT (se bugs.md B6): brugernavne skal være unikke, så login altid finder én admin
            builder.HasIndex(a => a.Username).IsUnique();

            // JWT (se bugs.md B6): standard-admin til udvikling og eksamen.
            //   Brugernavn: admin
            //   Kode:       admin123
            // PasswordHash er koden hashet med ASP.NET's PasswordHasher (salt + PBKDF2), så selve koden står ikke i databasen.
            // Fast ID og fast hash, så seed-data ikke ændrer sig hver gang der laves en migration.
            // Skift koden før det kommer i brug på rigtigt (lav en ny hash eller tilføj "skift kode" i Indstillinger).
            builder.HasData(new
            {
                ID = Guid.Parse("550dd150-4d16-43ab-97f4-d36bd4c4cfb0"),
                Username = "admin",
                PasswordHash = "AQAAAAIAAYagAAAAEFo15t5li3dtMxcwRkXJ/4vds2XJkHTz8hHVfVmm4h6Yodkd4xngBAqG+lssNNWt7Q=="
            });
        }
    }
}

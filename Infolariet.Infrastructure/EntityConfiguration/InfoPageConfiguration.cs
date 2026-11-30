using Infolariet.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.EntityConfiguration
{
    public class InfoPageConfiguration : IEntityTypeConfiguration<InfoPage>
    {
        public void Configure(EntityTypeBuilder<InfoPage> builder)
        {
            builder.HasKey(ip => ip.ID);

            builder.HasData(SeedData.infoPage);
        }
    }
}

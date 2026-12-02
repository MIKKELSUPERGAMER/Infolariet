using Infolariet.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.EntityConfiguration
{
    public class InfoSubPageConfiguration : IEntityTypeConfiguration<InfoSubPage>
    {
        public void Configure(EntityTypeBuilder<InfoSubPage> builder)
        {
            builder.HasKey(isp => isp.ID);

            builder.HasData(SeedData.infoSubPage1, SeedData.infoSubPage2);
        }
    }
}

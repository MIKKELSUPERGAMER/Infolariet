using Infolariet.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.EntityConfiguration
{
    public class MainPageConfiguration : IEntityTypeConfiguration<MainPage>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<MainPage> builder)
        {
            builder.HasKey(mp => mp.ID);

            builder.HasData(MainPage.Create());
        }
    }
}

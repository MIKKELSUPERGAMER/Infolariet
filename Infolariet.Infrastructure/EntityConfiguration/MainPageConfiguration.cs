using Infolariet.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Infolariet.Infrastructure.EntityConfiguration
{
    public class MainPageConfiguration : IEntityTypeConfiguration<MainPage>
    {
        public void Configure(EntityTypeBuilder<MainPage> builder)
        {
            builder.HasKey(mp => mp.ID);
            builder.Property(mp => mp.MainPageColor)
                .HasConversion(
                color => color.ToArgb(),
                argb => Color.FromArgb(argb)
                );

            builder.HasData(MainPage.Create());
        }
    }
}

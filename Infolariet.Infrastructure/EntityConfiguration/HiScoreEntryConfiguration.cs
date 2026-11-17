using Infolariet.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.EntityConfiguration
{
    public class HiScoreEntryConfiguration : IEntityTypeConfiguration<HiScoreEntry>
    {
        public void Configure(EntityTypeBuilder<HiScoreEntry> builder)
        {
            builder.HasKey(hse => hse.ID);

            builder.HasData(HiScoreEntry.Create());
        }
    }
}

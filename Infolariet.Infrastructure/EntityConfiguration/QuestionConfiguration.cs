using Infolariet.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.EntityConfiguration
{
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.HasKey(q => q.ID);

            // Optimistic concurrency: EF gemmer kun hvis Version i databasen stadig er den der blev hentet
            // (UPDATE ... WHERE ID = @id AND Version = @gammel), ellers DbUpdateConcurrencyException
            builder.Property(q => q.Version).IsConcurrencyToken();

            builder.HasData(SeedData.question1, SeedData.question2);
        }
    }
}

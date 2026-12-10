using Infolariet.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.EntityConfiguration
{
    public class AnswerOptionConfiguration : IEntityTypeConfiguration<AnswerOption>
    {
        public void Configure(EntityTypeBuilder<AnswerOption> builder)
        {
            builder.HasKey(ao => ao.ID); //alle entities bortset aggregateroots burde slettes sammen med mainpage!!!, de skal ikke have egen livscyklus!!!!!!!!! løst.... det gør EF for os!

            builder.HasData(SeedData.answerOption1, SeedData.answerOption2, SeedData.answerOption3, SeedData.answerOption4, SeedData.answerOption5, SeedData.answerOption6);
        }
    }
}

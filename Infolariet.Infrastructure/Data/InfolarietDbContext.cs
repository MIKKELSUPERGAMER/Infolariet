using Infolariet.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Data
{
    public class InfolarietDbContext : DbContext
    {
        public InfolarietDbContext(DbContextOptions<InfolarietDbContext> options) : base(options) { }

        public DbSet<Admin> Admins => Set<Admin>();
        public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();
        public DbSet<HiScoreEntry> HiScoreEntries => Set<HiScoreEntry>();
        public DbSet<InfoPage> InfoPages => Set<InfoPage>();
        public DbSet<InfoSubPage> InfoSubPages => Set<InfoSubPage>();
        public DbSet<MainPage> MainPages => Set<MainPage>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Quiz> Quizzes => Set<Quiz>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(InfolarietDbContext).Assembly);

            //relation mapping
            modelBuilder.Entity<AnswerOption>()
                .HasOne(ao => ao.Question)
                .WithMany(q => q.AnswerOptions);

            modelBuilder.Entity<HiScoreEntry>()
                .HasOne(hse => hse.Quiz)
                .WithMany(qz => qz.HiScoreEntries);

            modelBuilder.Entity<InfoPage>()
                .HasMany(ip => ip.InfoSubPages)
                .WithOne(isp => isp.InfoPage);

            modelBuilder.Entity<MainPage>()
                .HasMany(mp => mp.InfoPages)
                .WithOne(ip => ip.MainPage);

            modelBuilder.Entity<MainPage>()
                .HasMany(mp => mp.Quizzes)
                .WithOne(qz => qz.MainPage);

            modelBuilder.Entity<Quiz>()
                .HasMany(qz => qz.Questions)
                .WithOne(q => q.Quiz);
        }
    }
}

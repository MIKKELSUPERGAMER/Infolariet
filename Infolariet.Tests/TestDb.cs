using Infolariet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infolariet.Tests;

// En database i hukommelsen til tests, så vi ikke skal bruge SQL Server/Docker.
// Hver test får sit eget navn (= sin egen tomme database), medmindre den giver et navn med.
public class TestDb : InfolarietDbContext
{
    public TestDb(string? databaseName = null)
        : base(new DbContextOptionsBuilder<InfolarietDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options)
    {
    }

    // InfolarietDbContext slår en SQL Server-advarsel fra her. Den er ligegyldig for databasen i hukommelsen.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }
}

using Infolariet.API.Auth;
using Infolariet.Infrastructure;
using Infolariet.Infrastructure.Data;
using Infolariet.Infrastructure.IRepository;
using Infolariet.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new()
        {
            Title = "Infolariet API",
            Version = "v1",
            Description = "API for managing the Infolariet application.",
            Contact = new()
            {
                Name = "Infolariet Dev Team UCL Vejle",
                Email = "mihe74600@edu.ucl.dk"
            }
        };
        return Task.CompletedTask;
    });
});

//Dependency Injection
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IAnswerOptionRepository, AnswerOptionRepository>();
builder.Services.AddScoped<IHiScoreEntryRepository, HiScoreEntryRepository>();
builder.Services.AddScoped<IInfoPageRepository, InfoPageRepository>();
builder.Services.AddScoped<IInfoSubPageRepository, InfoSubPageRepository>();
builder.Services.AddScoped<IMainPageRepository, MainPageRepository>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IQuizRepository, QuizRepository>();

// JWT (se bugs.md B6): login med token. Opsætningen står i Auth/JwtSetup.cs, nøglen i appsettings.json ("Jwt")
builder.Services.AddJwtAuth(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorOrigin", policy =>
    {
        policy.WithOrigins("http://localhost:7700","https://localhost:7701")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InfolarietDbContext>();
    db.Database.MigrateAsync().Wait(); //migrater og opdaterer databasen til den nyeste version, hvis der er ændringer i modellen(erne) OPRETTER IKKE MIGRATIONS! GØR DET SELV!
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowBlazorOrigin");

app.UseAuthentication(); // JWT (se bugs.md B6): læser token'et fra "Authorization: Bearer ..." (skal stå før UseAuthorization)
app.UseAuthorization();

app.MapControllers();

app.Run();

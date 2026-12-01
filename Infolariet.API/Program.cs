using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Data;
using Infolariet.Infrastructure.IRepository;
using Infolariet.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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
builder.Services.AddDbContext<InfolarietDbContext>
    (options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            if (await context.Set<MainPage>().AnyAsync(cancellationToken))
                return;

            var mainPage = MainPage.Create();
            var infoPage = InfoPage.Create(mainPage.ID);
            var infoSubPage = InfoSubPage.Create(infoPage.ID);
            var quiz = Quiz.Create(mainPage.ID);
            // To spørgsmål (rækkefølge 1 og 2), så quizzen kan gå videre til næste spørgsmål
            var question1 = Question.Create(1, quiz.ID);
            var question2 = Question.Create(2, quiz.ID);
            var answer1 = AnswerOption.Create(question1.ID);
            var answer2 = AnswerOption.Create(question2.ID);
            var hiScoreEntry = HiScoreEntry.Create("Placeholder Name", "images/jotchua.jpg", 0, quiz.ID);

            question1.AnswerOptions.Add(answer1);
            question2.AnswerOptions.Add(answer2);
            quiz.Questions.Add(question1);
            quiz.Questions.Add(question2);
            quiz.HiScoreEntries.Add(hiScoreEntry);
            infoPage.InfoSubPages.Add(infoSubPage);
            mainPage.InfoPages.Add(infoPage);
            mainPage.Quizzes.Add(quiz);

            // Add the top of the tree and EF follows the lists to the rest
            context.Set<MainPage>().Add(mainPage);
            context.Set<Admin>().Add(Admin.Create());

            await context.SaveChangesAsync(cancellationToken);

        }));


builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IAnswerOptionRepository, AnswerOptionRepository>();
builder.Services.AddScoped<IHiScoreEntryRepository, HiScoreEntryRepository>();
builder.Services.AddScoped<IInfoPageRepository, InfoPageRepository>();
builder.Services.AddScoped<IInfoSubPageRepository, InfoSubPageRepository>();
builder.Services.AddScoped<IMainPageRepository, MainPageRepository>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IQuizRepository, QuizRepository>();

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

app.UseAuthorization();

app.MapControllers();

app.Run();

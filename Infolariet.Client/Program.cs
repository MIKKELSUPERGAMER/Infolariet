using Infolariet.Client;
using Infolariet.Client.IServices;
using Infolariet.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Runtime.CompilerServices;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddSingleton<ScoreService>(); //DI af scoreservice
builder.Services.AddSingleton(TimeProvider.System); // uret som timerne i quizzen bruger (tests bruger et falsk ur)

builder.Services.AddScoped<IAnswerOptionService, AnswerOptionService>();
builder.Services.AddScoped<IHiScoreEntryService, HiScoreEntryService>();
builder.Services.AddScoped<IInfoPageService, InfoPageService>();
builder.Services.AddScoped<IInfoSubPageService, InfoSubPageService>();
builder.Services.AddScoped<IMainPageService, MainPageService>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IAuthService, AuthService>(); // JWT (se bugs.md B6): admin-login

await builder.Build().RunAsync();

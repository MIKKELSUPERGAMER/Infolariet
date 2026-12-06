using Infolariet.Client;
using Infolariet.Client.IServices;
using Infolariet.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Runtime.CompilerServices;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// FIX B7 (se bugs.md): alle services bruger denne HttpClient, så API'ens adresse står nu kun ét sted.
// Den læses fra wwwroot/appsettings.json ("ApiBaseUrl"), med localhost:9901 som standard.
string apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:9901/";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

builder.Services.AddSingleton<ScoreService>(); //DI af scoreservice

builder.Services.AddScoped<IAnswerOptionService, AnswerOptionService>();
builder.Services.AddScoped<IHiScoreEntryService, HiScoreEntryService>();
builder.Services.AddScoped<IInfoPageService, InfoPageService>();
builder.Services.AddScoped<IInfoSubPageService, InfoSubPageService>();
builder.Services.AddScoped<IMainPageService, MainPageService>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IQuizService, QuizService>();

await builder.Build().RunAsync();

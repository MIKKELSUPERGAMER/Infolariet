using Infolariet.Client.Pages.Admin;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Infolariet.Client.Tests;

// Tester admin-siden "Stationer" (/admin/stationer) med en falsk IMainPageService.
public class StationsTests : BunitContext
{
    private readonly IMainPageService _service = Substitute.For<IMainPageService>();

    private static readonly MainPageDTO Skoven = new(Guid.NewGuid(), "Skoven", "Tekst", "", "#3e8e41",
        new List<InfoPageDTO>
        {
            new(Guid.NewGuid(), "Ræven", "", "", Guid.Empty, new()),
            new(Guid.NewGuid(), "Uglen", "", "", Guid.Empty, new()),
        },
        new List<QuizDTO> { new(Guid.NewGuid(), "Skovquiz", "", "", Guid.Empty, new(), new()) });

    private static readonly MainPageDTO Havet = new(Guid.NewGuid(), "Havet", "Tekst", "", "blue", new(), new());

    public StationsTests()
    {
        _service.GetAllMainPages().Returns(new List<MainPageDTO> { Skoven, Havet });
        Services.AddSingleton(_service);
    }

    [Fact]
    public void ShowsACardForEachStation()
    {
        var page = Render<Stations>();

        var names = page.FindAll(".station-name").Select(e => e.TextContent).ToList();
        Assert.Equal(new[] { "Skoven", "Havet" }, names);
        Assert.Equal("1 quiz · 2 infosider", page.FindAll(".station-meta")[0].TextContent);
    }

    [Fact]
    public void NewStationButton_OpensTheForm()
    {
        var page = Render<Stations>();
        Assert.Empty(page.FindAll(".new-station-form"));

        page.Find(".new-station-button").Click();

        Assert.NotNull(page.Find(".new-station-form"));
    }

    [Fact]
    public void SaveWithoutName_ShowsMessage_AndDoesNotSave()
    {
        var page = Render<Stations>();
        page.Find(".new-station-button").Click();

        page.Find(".a-btn-green").Click();

        Assert.Equal("Skriv et navn til stationen", page.Find(".a-hint").TextContent);
        _service.DidNotReceive().AddMainPage(Arg.Any<MainPageDTO>());
    }

    [Fact]
    public void Save_SendsNameAndColorToAPI_AndShowsSavedMessage()
    {
        _service.AddMainPage(Arg.Any<MainPageDTO>()).Returns(200);
        var page = Render<Stations>();
        page.Find(".new-station-button").Click();

        page.Find("#new-title").Change("Engen");
        page.Find("#new-color").Change("#ffcc00");
        page.Find(".a-btn-green").Click();

        _service.Received(1).AddMainPage(Arg.Is<MainPageDTO>(s => s.MainPageTitle == "Engen" && s.MainPageColor == "#ffcc00"));
        Assert.Equal("Stationen \"Engen\" er gemt", page.Find(".a-hint").TextContent);
        Assert.Empty(page.FindAll(".new-station-form")); // formularen lukkes
    }

    [Fact]
    public void Save_APIFails_ShowsStatusCode()
    {
        _service.AddMainPage(Arg.Any<MainPageDTO>()).Returns(401);
        var page = Render<Stations>();
        page.Find(".new-station-button").Click();

        page.Find("#new-title").Change("Engen");
        page.Find(".a-btn-green").Click();

        Assert.Equal("Noget gik galt (statuskode 401)", page.Find(".a-hint").TextContent);
    }

    [Fact]
    public void EditButton_GoesToThatStation()
    {
        var page = Render<Stations>();

        page.FindAll(".station-edit")[1].Click(); // "Ret" på Havet

        Assert.EndsWith($"/admin/stationer/{Havet.ID}", Services.GetRequiredService<NavigationManager>().Uri);
    }
}

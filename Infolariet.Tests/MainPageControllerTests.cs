using Infolariet.API.Controllers;
using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Repository;
using Infolariet.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Infolariet.Tests;

// Tester MainPageController (stationerne) med en rigtig repository og en database i hukommelsen.
// Dækker de fejl der blev rettet i bugs.md B1 (PUT gemte ikke) og B3 (crash i stedet for 404).
public class MainPageControllerTests
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    private MainPageController CreateController(TestDb db) => new(new MainPageRepository(db));

    private Guid AddStation(string title)
    {
        using var db = new TestDb(_dbName);
        MainPage mainPage = MainPage.Create(title, "Tekst");
        db.MainPages.Add(mainPage);
        db.SaveChanges();
        return mainPage.ID;
    }

    [Fact]
    public async Task AddMainPage_SavesStationWithColor()
    {
        using (var db = new TestDb(_dbName))
        {
            var dto = new MainPageDTO(Guid.Empty, "Havet", "Tekst", "", "blue", new(), new());
            IActionResult result = await CreateController(db).AddMainPage(dto);
            Assert.IsType<OkObjectResult>(result);
        }

        using var check = new TestDb(_dbName);
        MainPage saved = Assert.Single(check.MainPages);
        Assert.Equal("Havet", saved.MainPageTitle);
        Assert.Equal("blue", saved.MainPageColor);
    }

    [Fact]
    public async Task GetAllMainPages_ReturnsAllStations()
    {
        AddStation("Skoven");
        AddStation("Havet");
        using var db = new TestDb(_dbName);

        IEnumerable<MainPageDTO> result = await CreateController(db).GetAllMainPages();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetMainPageByID_UnknownID_Returns404()
    {
        using var db = new TestDb(_dbName);

        ActionResult<MainPageDTO> result = await CreateController(db).GetMainPageByID(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Update_ExistingStation_SavesChangesAndKeepsID()
    {
        Guid id = AddStation("Skoven");

        using (var db = new TestDb(_dbName))
        {
            var dto = new MainPageDTO(id, "Skoven og ådalen", "Ny tekst", "", "darkgreen", new(), new());
            IActionResult result = await CreateController(db).Update(dto);
            Assert.IsType<NoContentResult>(result);
        }

        using var check = new TestDb(_dbName);
        MainPage saved = Assert.Single(check.MainPages);
        Assert.Equal(id, saved.ID);
        Assert.Equal("Skoven og ådalen", saved.MainPageTitle);
        Assert.Equal("darkgreen", saved.MainPageColor);
    }

    [Fact]
    public async Task Update_UnknownID_Returns404()
    {
        using var db = new TestDb(_dbName);
        var dto = new MainPageDTO(Guid.NewGuid(), "Titel", "Tekst", "", "", new(), new());

        IActionResult result = await CreateController(db).Update(dto);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ExistingStation_Returns204AndRemovesIt()
    {
        Guid id = AddStation("Skoven");

        using (var db = new TestDb(_dbName))
        {
            IActionResult result = await CreateController(db).DeleteMainPage(id);
            Assert.IsType<NoContentResult>(result);
        }

        using var check = new TestDb(_dbName);
        Assert.Empty(check.MainPages);
    }

    [Fact]
    public async Task Delete_UnknownID_Returns404()
    {
        using var db = new TestDb(_dbName);

        IActionResult result = await CreateController(db).DeleteMainPage(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }
}

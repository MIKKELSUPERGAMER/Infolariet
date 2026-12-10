using Infolariet.Client.Layout;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Infolariet.Client.Tests;

// Tester AdminLayout: den skal skjule admin-siderne og sende til login, når man ikke er logget ind.
public class AdminLayoutTests : BunitContext
{
    private readonly IAuthService _auth = Substitute.For<IAuthService>();

    public AdminLayoutTests()
    {
        Services.AddSingleton(_auth);
    }

    private string CurrentUrl => Services.GetRequiredService<NavigationManager>().Uri;

    // Layoutet med en "admin-side" indeni
    private IRenderedComponent<AdminLayout> RenderWithPage() =>
        Render<AdminLayout>(p => p.Add(x => x.Body, (RenderFragment)(b => b.AddMarkupContent(0, "<p id=\"admin-page\">Hemmelig side</p>"))));

    [Fact]
    public void NotLoggedIn_HidesPage_AndGoesToLogin()
    {
        _auth.TryRestoreLogin().Returns(false);

        var layout = RenderWithPage();

        Assert.Empty(layout.FindAll("#admin-page"));
        Assert.EndsWith("/admin", CurrentUrl);
    }

    [Fact]
    public void LoggedIn_ShowsPageAndMenu()
    {
        _auth.TryRestoreLogin().Returns(true);

        var layout = RenderWithPage();

        Assert.Equal("Hemmelig side", layout.Find("#admin-page").TextContent);
        Assert.Equal(3, layout.FindAll(".admin-nav a").Count); // Stationer, Skærme, Indstillinger
    }

    [Fact]
    public void LogOut_CallsLogout_AndGoesToLogin()
    {
        _auth.TryRestoreLogin().Returns(true);
        var layout = RenderWithPage();

        layout.Find(".admin-logout").Click();

        _auth.Received(1).Logout();
        Assert.EndsWith("/admin", CurrentUrl);
    }
}

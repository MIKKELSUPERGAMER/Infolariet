using Infolariet.Client.Pages.Admin;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Infolariet.Client.Tests;

// Tester login-siden (/admin). AuthService er en falsk (NSubstitute), så der kaldes ingen rigtig API.
public class AdminLoginTests : BunitContext
{
    private readonly IAuthService _auth = Substitute.For<IAuthService>();

    public AdminLoginTests()
    {
        Services.AddSingleton(_auth);
    }

    private string CurrentUrl => Services.GetRequiredService<NavigationManager>().Uri;

    private IRenderedComponent<AdminLogin> FillInAndSubmit(string username, string password)
    {
        var page = Render<AdminLogin>();
        page.Find("#username").Change(username);
        page.Find("#password").Change(password);
        page.Find("form").Submit();
        return page;
    }

    [Fact]
    public void ShowsUsernamePasswordAndLoginButton()
    {
        var page = Render<AdminLogin>();

        Assert.NotNull(page.Find("#username"));
        Assert.Equal("password", page.Find("#password").GetAttribute("type"));
        Assert.Equal("Log ind", page.Find("button[type=submit]").TextContent);
    }

    [Fact]
    public void EmptyFields_ShowsMessage_AndDoesNotCallTheAPI()
    {
        var page = FillInAndSubmit("", "");

        Assert.Equal("Skriv brugernavn og kode", page.Find(".login-error").TextContent);
        _auth.DidNotReceive().Login(Arg.Any<string>(), Arg.Any<string>());
    }

    [Fact]
    public void WrongPassword_ShowsError_AndClearsPassword()
    {
        _auth.Login("admin", "forkert").Returns(false);

        var page = FillInAndSubmit("admin", "forkert");

        Assert.Equal("Forkert brugernavn eller kode", page.Find(".login-error").TextContent);
        Assert.Equal("", page.Find("#password").GetAttribute("value"));
        Assert.DoesNotContain("admin/stationer", CurrentUrl);
    }

    [Fact]
    public void RightPassword_GoesToStations()
    {
        _auth.Login("admin", "admin123").Returns(true);

        FillInAndSubmit("admin", "admin123");

        Assert.EndsWith("/admin/stationer", CurrentUrl);
    }

    [Fact]
    public void ServerDown_ShowsConnectionError()
    {
        _auth.Login(Arg.Any<string>(), Arg.Any<string>()).Returns<bool>(_ => throw new HttpRequestException());

        var page = FillInAndSubmit("admin", "admin123");

        Assert.Equal("Kan ikke få forbindelse til serveren", page.Find(".login-error").TextContent);
    }

    [Fact]
    public void AlreadyLoggedIn_SkipsLoginPage()
    {
        _auth.TryRestoreLogin().Returns(true);

        Render<AdminLogin>();

        Assert.EndsWith("/admin/stationer", CurrentUrl);
    }
}

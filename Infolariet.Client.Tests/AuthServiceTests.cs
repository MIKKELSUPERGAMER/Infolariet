using Infolariet.Client.Services;
using System.Net;
using System.Net.Http.Json;

namespace Infolariet.Client.Tests;

// Tester den rigtige AuthService. API'en er en falsk HttpMessageHandler,
// og sessionStorage er bUnits falske JavaScript (JSInterop), så vi kan se hvad der gemmes.
public class AuthServiceTests : BunitContext
{
    // Falsk API: svarer med den statuskode/det indhold testen beder om
    private class FakeApi(HttpStatusCode status, object? body = null) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = body == null ? null : JsonContent.Create(body) });
    }

    private readonly DateTime _expires = DateTime.UtcNow.AddHours(8);

    public AuthServiceTests()
    {
        JSInterop.SetupVoid("sessionStorage.setItem", _ => true).SetVoidResult();
        JSInterop.SetupVoid("sessionStorage.removeItem", _ => true).SetVoidResult();
    }

    private (AuthService Auth, HttpClient Http) Create(HttpStatusCode status, object? body = null)
    {
        var http = new HttpClient(new FakeApi(status, body));
        return (new AuthService(http, JSInterop.JSRuntime), http);
    }

    [Fact]
    public async Task Login_Success_SavesTokenAndSendsItOnRequests()
    {
        var (auth, http) = Create(HttpStatusCode.OK, new LoginResponseDTO("abc.def.ghi", _expires));

        bool ok = await auth.Login("admin", "admin123");

        Assert.True(ok);
        Assert.True(auth.IsLoggedIn);
        Assert.Equal("Bearer abc.def.ghi", http.DefaultRequestHeaders.Authorization?.ToString());
        var saved = JSInterop.VerifyInvoke("sessionStorage.setItem", calledTimes: 2);
        Assert.Equal(new object?[] { "infolariet.token", "abc.def.ghi" }, saved[0].Arguments);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsFalse_AndSavesNothing()
    {
        var (auth, http) = Create(HttpStatusCode.Unauthorized);

        bool ok = await auth.Login("admin", "forkert");

        Assert.False(ok);
        Assert.False(auth.IsLoggedIn);
        Assert.Null(http.DefaultRequestHeaders.Authorization);
        JSInterop.VerifyNotInvoke("sessionStorage.setItem");
    }

    [Fact]
    public async Task Logout_RemovesTokenFromRequestsAndStorage()
    {
        var (auth, http) = Create(HttpStatusCode.OK, new LoginResponseDTO("abc.def.ghi", _expires));
        await auth.Login("admin", "admin123");

        await auth.Logout();

        Assert.False(auth.IsLoggedIn);
        Assert.Null(http.DefaultRequestHeaders.Authorization);
        JSInterop.VerifyInvoke("sessionStorage.removeItem", calledTimes: 2);
    }

    [Fact]
    public async Task TryRestoreLogin_ValidSavedToken_LogsBackIn()
    {
        JSInterop.Setup<string?>("sessionStorage.getItem", "infolariet.token").SetResult("gemt.token.her");
        JSInterop.Setup<string?>("sessionStorage.getItem", "infolariet.expires").SetResult(_expires.ToString("o"));
        var (auth, http) = Create(HttpStatusCode.OK);

        bool restored = await auth.TryRestoreLogin();

        Assert.True(restored);
        Assert.Equal("Bearer gemt.token.her", http.DefaultRequestHeaders.Authorization?.ToString());
    }

    [Fact]
    public async Task TryRestoreLogin_ExpiredToken_LogsOut()
    {
        JSInterop.Setup<string?>("sessionStorage.getItem", "infolariet.token").SetResult("gammelt.token");
        JSInterop.Setup<string?>("sessionStorage.getItem", "infolariet.expires").SetResult(DateTime.UtcNow.AddMinutes(-5).ToString("o"));
        var (auth, http) = Create(HttpStatusCode.OK);

        bool restored = await auth.TryRestoreLogin();

        Assert.False(restored);
        Assert.Null(http.DefaultRequestHeaders.Authorization);
        JSInterop.VerifyInvoke("sessionStorage.removeItem", calledTimes: 2); // det udløbne token slettes
    }

    [Fact]
    public async Task TryRestoreLogin_NothingSaved_ReturnsFalse()
    {
        JSInterop.Setup<string?>("sessionStorage.getItem", _ => true).SetResult(null);
        var (auth, _) = Create(HttpStatusCode.OK);

        Assert.False(await auth.TryRestoreLogin());
    }
}

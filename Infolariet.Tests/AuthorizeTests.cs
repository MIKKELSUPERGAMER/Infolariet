using Infolariet.API.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Reflection;

namespace Infolariet.Tests;

// Kigger på alle controllere og tjekker hvilke endpoints der kræver login ([Authorize]).
// Fanger det hvis nogen laver et nyt POST/PUT/DELETE og glemmer [Authorize].
public class AuthorizeTests
{
    // Disse skrive-endpoints må bruges uden login
    private static readonly string[] OpenWriteEndpoints =
    {
        "AdminController.Login",              // man har jo ikke et token før man er logget ind
        "HiScoreEntryController.AddHiScoreEntry", // børnene gemmer deres highscore uden login
    };

    private static IEnumerable<MethodInfo> Endpoints(params Type[] httpAttributes) =>
        typeof(AdminController).Assembly.GetTypes()
            .Where(t => typeof(ControllerBase).IsAssignableFrom(t) && !t.IsAbstract)
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any(a => httpAttributes.Contains(a.GetType())));

    private static string Name(MethodInfo m) => $"{m.DeclaringType!.Name}.{m.Name}";

    private static bool RequiresLogin(MethodInfo m) =>
        m.GetCustomAttribute<AuthorizeAttribute>() != null || m.DeclaringType!.GetCustomAttribute<AuthorizeAttribute>() != null;

    public static TheoryData<string> WriteEndpoints()
    {
        var data = new TheoryData<string>();
        foreach (var m in Endpoints(typeof(HttpPostAttribute), typeof(HttpPutAttribute), typeof(HttpDeleteAttribute)))
            if (!OpenWriteEndpoints.Contains(Name(m))) data.Add(Name(m));
        return data;
    }

    [Theory]
    [MemberData(nameof(WriteEndpoints))]
    public void WriteEndpoint_RequiresLogin(string endpoint)
    {
        MethodInfo method = Endpoints(typeof(HttpPostAttribute), typeof(HttpPutAttribute), typeof(HttpDeleteAttribute))
            .Single(m => Name(m) == endpoint);

        Assert.True(RequiresLogin(method), $"{endpoint} mangler [Authorize]");
    }

    [Fact]
    public void LoginAndHiScorePost_AreOpen()
    {
        foreach (MethodInfo m in Endpoints(typeof(HttpPostAttribute)).Where(m => OpenWriteEndpoints.Contains(Name(m))))
            Assert.False(RequiresLogin(m), $"{Name(m)} skal kunne bruges uden login");

        Assert.Equal(OpenWriteEndpoints.Length, Endpoints(typeof(HttpPostAttribute)).Count(m => OpenWriteEndpoints.Contains(Name(m))));
    }

    [Fact]
    public void ReadEndpoints_AreOpen()
    {
        // Skærmene i udstillingen henter data uden login
        List<string> lockedGets = Endpoints(typeof(HttpGetAttribute)).Where(RequiresLogin).Select(Name).ToList();

        Assert.Empty(lockedGets);
    }
}

using Infolariet.API.Auth;
using Infolariet.API.Controllers;
using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Repository;
using Infolariet.Shared.DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Infolariet.Tests;

// Tester login-endpointet (AdminController.Login) med en rigtig repository og en database i hukommelsen.
public class AdminLoginTests
{
    private readonly TestDb _db = new();
    private readonly PasswordHasher<Admin> _hasher = new();
    private readonly AdminController _controller;

    public AdminLoginTests()
    {
        // Én admin med koden "hemmelig" (gemt som hash, ligesom i databasen)
        Admin admin = Admin.Create("admin", "");
        admin.ChangePassword(_hasher.HashPassword(admin, "hemmelig"));
        _db.Admins.Add(admin);
        _db.SaveChanges();

        var tokenService = new TokenService(Options.Create(new JwtSettings
        {
            Key = "en-test-noegle-som-er-mindst-32-tegn-lang!",
        }));
        _controller = new AdminController(new AdminRepository(_db), _hasher, tokenService);
    }

    [Fact]
    public async Task Login_RightPassword_ReturnsToken()
    {
        ActionResult<LoginResponseDTO> result = await _controller.Login(new LoginDTO("admin", "hemmelig"));

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<LoginResponseDTO>(ok.Value);
        Assert.False(string.IsNullOrEmpty(response.Token));
        Assert.True(response.ExpiresAtUtc > DateTime.UtcNow);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        ActionResult<LoginResponseDTO> result = await _controller.Login(new LoginDTO("admin", "forkert"));

        Assert.IsType<UnauthorizedResult>(result.Result);
    }

    [Fact]
    public async Task Login_UnknownUsername_Returns401()
    {
        ActionResult<LoginResponseDTO> result = await _controller.Login(new LoginDTO("findesikke", "hemmelig"));

        Assert.IsType<UnauthorizedResult>(result.Result);
    }

    [Fact]
    public async Task Login_IgnoresSpacesAroundUsername()
    {
        ActionResult<LoginResponseDTO> result = await _controller.Login(new LoginDTO("  admin ", "hemmelig"));

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public void SeededAdmin_HasPasswordAdmin123()
    {
        // EnsureCreated indsætter seed-data fra AdminConfiguration (HasData)
        using var db = new TestDb();
        db.Database.EnsureCreated();
        Admin seeded = db.Admins.Single(a => a.Username == "admin");

        PasswordVerificationResult result = _hasher.VerifyHashedPassword(seeded, seeded.PasswordHash, "admin123");

        Assert.NotEqual(PasswordVerificationResult.Failed, result);
    }
}

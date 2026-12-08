using Infolariet.API.Auth;
using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Infolariet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : Controller
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IPasswordHasher<Admin> _passwordHasher;
        private readonly TokenService _tokenService;

        public AdminController(IAdminRepository adminRepository, IPasswordHasher<Admin> passwordHasher, TokenService tokenService)
        {
            _adminRepository = adminRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        // JWT (se bugs.md B6): tjekker brugernavn og kode og giver et token tilbage.
        // Samme svar (401) ved forkert brugernavn og forkert kode, så man ikke kan gætte brugernavne.
        [HttpPost("login")]
        [AllowAnonymous]
        [EndpointSummary("Summary: Logs in an admin and returns a JWT.")]
        public async Task<ActionResult<LoginResponseDTO>> Login(LoginDTO login)
        {
            Admin? admin = await _adminRepository.GetAdminByUsernameAsync(login.Username.Trim());
            if (admin == null) return Unauthorized();

            PasswordVerificationResult result = _passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, login.Password);
            if (result == PasswordVerificationResult.Failed) return Unauthorized();

            var (token, expiresAtUtc) = _tokenService.CreateToken(admin);
            return Ok(new LoginResponseDTO(token, expiresAtUtc));
        }
    }
}

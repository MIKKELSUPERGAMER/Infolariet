namespace Infolariet.Shared.DTO
{
    // JWT (se bugs.md B6): det login-siden sender til POST api/admin/login
    public record LoginDTO(
        string Username,
        string Password
        );
}

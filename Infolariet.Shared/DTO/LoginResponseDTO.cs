using System;

namespace Infolariet.Shared.DTO
{
    // JWT (se bugs.md B6): svaret fra POST api/admin/login. Token sendes med i "Authorization: Bearer ..."
    public record LoginResponseDTO(
        string Token,
        DateTime ExpiresAtUtc
        );
}

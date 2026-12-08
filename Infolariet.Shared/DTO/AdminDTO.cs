using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTO
{
    // JWT (se bugs.md B6): koden/hashen sendes aldrig ud af API'en, kun ID og brugernavn
    public record AdminDTO(
        Guid ID,
        string Username
        );
}

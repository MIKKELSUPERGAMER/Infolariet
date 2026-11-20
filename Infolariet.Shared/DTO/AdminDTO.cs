using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record AdminDTO(
        Guid ID,
        string Password
        );
}

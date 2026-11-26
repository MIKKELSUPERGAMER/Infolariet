using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record InfoSubPageDTO(
        Guid ID,
        string InfoSubPageTitle,
        string InfoSubPageText,
        string InfoSubPageFilePath,
        Guid InfoPageID
        );
}

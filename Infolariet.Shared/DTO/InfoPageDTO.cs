using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record InfoPageDTO(
        Guid ID,
        string InfoPageText,
        string InfoPageFilePath,
        Guid MainPageID,
        List<InfoSubPage> InfoSubPages
        );
}

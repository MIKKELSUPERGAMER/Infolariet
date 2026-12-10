using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record InfoPageDTO(
        Guid ID,
        string InfoPageTitle,
        string InfoPageText,
        string InfoPageFilePath,
        Guid MainPageID,
        // FIX B5 (se bugs.md): listen er nu DTO'er i stedet for Domain-entities (ingen JSON-løkker)
        List<InfoSubPageDTO> InfoSubPages
        );
}

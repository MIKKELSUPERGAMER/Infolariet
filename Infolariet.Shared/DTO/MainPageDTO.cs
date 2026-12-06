using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record MainPageDTO(
        Guid ID,
        string MainPageTitle,
        string MainPageText,
        string MainPageFilePath,
        string MainPageColor,
        // FIX B5 (se bugs.md): listen er nu DTO'er i stedet for Domain-entities (ingen JSON-løkker)
        List<InfoPageDTO> InfoPages,
        List<QuizDTO> Quizzes
    );
}

using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record QuizDTO(
        Guid ID,
        string QuizTitle,
        string QuizText,
        string QuizFilePath,
        Guid MainPageID,
        // FIX B5 (se bugs.md): listen er nu DTO'er i stedet for Domain-entities (ingen JSON-løkker)
        List<QuestionDTO> Questions,
        List<HiScoreEntryDTO> HiScoreEntries
        );
}

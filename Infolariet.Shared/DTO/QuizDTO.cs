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
        List<Question> Questions,
        List<HiScoreEntry> HiScoreEntries
        );
}

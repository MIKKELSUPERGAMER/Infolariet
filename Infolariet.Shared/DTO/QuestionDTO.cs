using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record QuestionDTO(
        Guid ID,
        string QuestionText,
        string QuestionFilePath,
        Guid QuizID,
        List<AnswerOption> AnswerOptions
        );
}

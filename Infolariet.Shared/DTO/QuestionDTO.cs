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
        int QuestionTimeSeconds,
        int QuestionOrder,
        int QuestionPointValue,
        Guid QuizID,
        List<AnswerOption> AnswerOptions
        );
}

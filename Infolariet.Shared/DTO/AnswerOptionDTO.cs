using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record AnswerOptionDTO(
        Guid ID,
        string AnswerOptionText,
        bool Correct,
        Guid QuestionID,
        string AnswerOptionFilePath = "", // billede (Billedvalg og Sortér)
        string Category = ""              // spanden tingen hører til (Sortér)
        );
}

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
        // FIX B5 (se bugs.md): listen er nu DTO'er i stedet for Domain-entities (ingen JSON-løkker)
        List<AnswerOptionDTO> AnswerOptions,
        // Spørgsmålstypen. Har standardværdier, så "flere valg" virker som før
        QuestionType QuestionType = QuestionType.MultipleChoice,
        int SliderMax = 0,
        int SliderAnswer = 0,
        string SliderUnit = "",
        string QuestionFact = "", // "Vidste du?" efter svaret
        Guid Version = default // concurrency token: sendes med tilbage ved PUT, så API'en kan se om en anden har gemt imens
        );
}

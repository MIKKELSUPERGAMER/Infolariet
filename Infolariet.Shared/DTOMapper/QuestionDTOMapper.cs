using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTOMapper
{
    public class QuestionDTOMapper
    {
        public static QuestionDTO ToQuestionDTO(Question question)
        {
            return new QuestionDTO(
                question.ID,
                question.QuestionText,
                question.QuestionFilePath,
                question.QuestionTimeSeconds,
                question.QuestionOrder,
                question.QuestionPointValue,
                question.QuizID,
                // FIX B5 (se bugs.md): børnene mappes til DTO'er
                question.AnswerOptions.Select(AnswerOptionDTOMapper.ToAnswerOptionDTO).ToList(),
                question.QuestionType,
                question.SliderMax,
                question.SliderAnswer,
                question.SliderUnit,
                question.QuestionFact,
                question.Version
            );
        }

        public static Question DTOToQuestion(QuestionDTO questionDTO)
        {
            // FIX B2 (se bugs.md): Create(...) tager ikke alle felter, så Update(...) sætter resten.
            // Før blev fx farve, billede, tid og point smidt væk ved POST.
            Question question = Question.Create(questionDTO.QuestionText, questionDTO.QuestionOrder, questionDTO.QuizID);
            question.Update(questionDTO.QuestionText, questionDTO.QuestionFilePath, questionDTO.QuestionTimeSeconds,
                questionDTO.QuestionOrder, questionDTO.QuestionPointValue);
            question.SetQuestionType(questionDTO.QuestionType, questionDTO.SliderMax, questionDTO.SliderAnswer, questionDTO.SliderUnit);
            question.SetFact(questionDTO.QuestionFact);
            return question;
        }

        // FIX B1 (se bugs.md, merge med Mikkels PUT-fix): DTOToQuestionUpdate(...) er fjernet.
        // Den lavede et nyt Question-objekt med det gamle ID, men smed fx farve/billedsti væk.
        // PUT bruger nu Question.Update(...) på rækken fra databasen (se QuestionController.Update).
    }
}
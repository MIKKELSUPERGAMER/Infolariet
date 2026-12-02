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
                question.AnswerOptions
            );
        }

        public static Question DTOToQuestion(QuestionDTO questionDTO)
        {
            return Question.Create(
                questionDTO.QuestionText,
                questionDTO.QuestionOrder,
                questionDTO.QuizID
                );
        }
    }
}

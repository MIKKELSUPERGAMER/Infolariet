using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTOMapper
{
    internal class QuizDTOMapper
    {
        public static QuizDTO ToQuizDTO(Quiz quiz)
        {
            return new QuizDTO(
                quiz.ID,
                quiz.QuizText,
                quiz.QuizFilePath,
                quiz.MainPageID,
                quiz.Questions,
                quiz.HiScoreEntries
            );
        }

        public static Quiz DTOToQuiz(QuizDTO quizDTO)
        {
            return Quiz.Create(
                quizDTO.MainPageID
                );
        }
    }
}

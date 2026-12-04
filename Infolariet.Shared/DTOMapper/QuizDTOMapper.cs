using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTOMapper
{
    public class QuizDTOMapper
    {
        public static QuizDTO ToQuizDTO(Quiz quiz)
        {
            return new QuizDTO(
                quiz.ID,
                quiz.QuizTitle,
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
                quizDTO.QuizTitle,
                quizDTO.QuizText,
                quizDTO.MainPageID
                );
        }

        public static Quiz DTOToQuizUpdate(QuizDTO quizDTO)
        {
            return Quiz.UpdateQuiz(
                quizDTO.ID,
                quizDTO.QuizTitle,
                quizDTO.QuizText,
                quizDTO.QuizFilePath,
                quizDTO.MainPageID
                );
        }
    }
}
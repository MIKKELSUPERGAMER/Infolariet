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
                // FIX B5 (se bugs.md): børnene mappes til DTO'er
                quiz.Questions.Select(QuestionDTOMapper.ToQuestionDTO).ToList(),
                quiz.HiScoreEntries.Select(HiScoreEntryDTOMapper.ToHiScoreEntryDTO).ToList()
            );
        }

        public static Quiz DTOToQuiz(QuizDTO quizDTO)
        {
            // FIX B2 (se bugs.md): Create(...) tager ikke alle felter, så Update(...) sætter resten.
            // Før blev fx farve, billede, tid og point smidt væk ved POST.
            Quiz quiz = Quiz.Create(quizDTO.QuizTitle, quizDTO.QuizText, quizDTO.MainPageID);
            quiz.Update(quizDTO.QuizTitle, quizDTO.QuizText, quizDTO.QuizFilePath);
            return quiz;
        }

        // FIX B1 (se bugs.md, merge med Mikkels PUT-fix): DTOToQuizUpdate(...) er fjernet.
        // Den lavede et nyt Quiz-objekt med det gamle ID, men smed fx farve/billedsti væk.
        // PUT bruger nu Quiz.Update(...) på rækken fra databasen (se QuizController.Update).
    }
}
using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.EntityConfiguration
{
    public static class SeedData
    {
        public static MainPage mainPage = MainPage.Create();
        public static InfoPage infoPage = InfoPage.Create(mainPage.ID);
        public static InfoSubPage infoSubPage = InfoSubPage.Create(infoPage.ID);
        public static Quiz quiz = Quiz.Create(mainPage.ID);
        public static Question question = Question.Create(quiz.ID);
        public static HiScoreEntry hiScoreEntry = HiScoreEntry.Create("Placeholder Name", "images/jotchua.jpg", 0, quiz.ID);
        public static AnswerOption answerOption = AnswerOption.Create(question.ID);
    }
}

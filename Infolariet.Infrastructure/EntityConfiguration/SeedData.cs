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
        public static Question question1 = Question.Create(1, quiz.ID);
        public static Question question2 = Question.Create(2, quiz.ID);
        public static HiScoreEntry hiScoreEntry = HiScoreEntry.Create("Placeholder Name", "images/jotchua.jpg", 0, quiz.ID);
        public static AnswerOption answerOption1 = AnswerOption.Create(question1.ID);
        public static AnswerOption answerOption2 = AnswerOption.Create(question2.ID);
    }
}

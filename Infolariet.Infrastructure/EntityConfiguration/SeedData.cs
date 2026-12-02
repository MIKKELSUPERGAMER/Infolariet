using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.EntityConfiguration
{
    public static class SeedData
    {
        public static MainPage mainPage = MainPage.Create("Genbrugsbyen", "Velkommen til Genbrugsbyen!");
        public static InfoPage infoPage = InfoPage.Create("Affaldssortering", "På denne side kan du læse om affaldssortering.", mainPage.ID);
        public static InfoSubPage infoSubPage1 = InfoSubPage.Create("Undermenu 1", "Dette er en kort beskrivelse af Undermenu 1.", infoPage.ID);
        public static InfoSubPage infoSubPage2 = InfoSubPage.Create("Undermenu 2", "Dette er en kort beskrivelse af Undermenu 2.", infoPage.ID);
        public static Quiz quiz = Quiz.Create("Sorteringsquiz", "Denne quiz tester din viden om affaldssortering.", mainPage.ID);
        public static Question question1 = Question.Create("Sandt eller falskt, papirservietter SKAL i restaffald (sort pose).", 1, quiz.ID);
        public static Question question2 = Question.Create("I hvilken by ligger Økolariet?", 2, quiz.ID);
        public static HiScoreEntry hiScoreEntry = HiScoreEntry.Create("Mikkel Hedegaard", "images/jotchua.jpg", 100, quiz.ID);
        public static AnswerOption answerOption1 = AnswerOption.Create("Sandt", false, question1.ID);
        public static AnswerOption answerOption2 = AnswerOption.Create("Falskt", true, question1.ID);
        public static AnswerOption answerOption3 = AnswerOption.Create("Bredsten", false, question2.ID);
        public static AnswerOption answerOption4 = AnswerOption.Create("Vejle", true, question2.ID);
        public static AnswerOption answerOption5 = AnswerOption.Create("Kolding", false, question2.ID);
        public static AnswerOption answerOption6 = AnswerOption.Create("Horsens", false, question2.ID);
    }
}

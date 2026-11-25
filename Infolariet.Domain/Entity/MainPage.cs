using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class MainPage : AggregateRoot
    {
        public string MainPageText { get; private set; } = string.Empty;
        public string MainPageFilePath { get; private set; } = string.Empty;
        public Color MainPageColor { get; private set; }

        //EF
        public virtual List<InfoPage> InfoPages { get; private set; } = new List<InfoPage>();
        public virtual List<Quiz> Quizzes { get; private set; } = new List<Quiz>();

        private MainPage()
        {
            MainPageColor = Color.Green; //sætter default værdi
            var infoPage = InfoPage.Create(ID);
            var quiz = Quiz.Create(ID);
            InfoSubPage.Create(infoPage.ID);
            var question = Question.Create(quiz.ID);
            HiScoreEntry.Create(quiz.ID);
            AnswerOption.Create(question.ID);
        }

        public static MainPage Create()
        {
            return new MainPage();
        }
    }
}

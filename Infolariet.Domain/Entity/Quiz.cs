using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class Quiz : Entity
    {
        public string QuizTitle { get; private set; } = string.Empty;
        public string QuizText { get; private set; } = string.Empty;
        public string QuizFilePath { get; private set; } = string.Empty;

        //EF
        public virtual MainPage MainPage { get; private set; }
        public Guid MainPageID { get; private set; }
        public virtual List<Question> Questions { get; private set; } = new List<Question>();
        public virtual List<HiScoreEntry> HiScoreEntries { get; private set; } = new List<HiScoreEntry>();

        private Quiz(string quizTitle, string quizText, Guid mainPageID)
        {
            QuizTitle = quizTitle;
            QuizText = quizText;
            QuizFilePath = "images/jotchua.jpg";

            MainPageID = mainPageID;
        }

        public static Quiz Create(string quizTitle, string quizText, Guid mainPageID)
        {
            return new Quiz(quizTitle, quizText, mainPageID);
        }
    }
}

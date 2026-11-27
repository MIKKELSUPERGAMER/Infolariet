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

        private Quiz(Guid mainPageID)
        {
            QuizTitle = "Placeholder Quiz Title";
            QuizText = "Placeholder Quiz Text";
            QuizFilePath = "images/jotchua.jpg";

            MainPageID = mainPageID;
        }

        public static Quiz Create(Guid mainPageID)
        {
            return new Quiz(mainPageID);
        }
    }
}

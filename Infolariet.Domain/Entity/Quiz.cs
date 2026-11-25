using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class Quiz : Entity
    {
        public string QuizText { get; private set; } = string.Empty;
        public string QuizFilePath { get; private set; } = string.Empty;

        //EF
        public virtual MainPage MainPage { get; private set; }
        public Guid MainPageID { get; private set; }
        public virtual List<Question> Questions { get; private set; } = new List<Question>();
        public virtual List<HiScoreEntry> HiScoreEntries { get; private set; } = new List<HiScoreEntry>();

        private Quiz(Guid MainPageID)
        {
            this.MainPageID = MainPageID;
            Question.Create(ID);
            HiScoreEntry.Create(ID);
        }

        public static Quiz Create(Guid MainPageID)
        {
            return new Quiz(MainPageID);
        }
    }
}

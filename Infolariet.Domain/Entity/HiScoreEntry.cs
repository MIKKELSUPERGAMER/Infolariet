using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class HiScoreEntry : Entity
    {
        public string Name { get; private set; } = string.Empty;
        public string AvatarFilePath { get; private set; } = string.Empty;
        public int Score { get; private set; }

        //EF
        public virtual Quiz Quiz { get; private set; }
        public Guid QuizID { get; private set; }

        private HiScoreEntry(Guid QuizID)
        {
            this.QuizID = QuizID;
        }

        public static HiScoreEntry Create(Guid QuizID)
        {
            return new HiScoreEntry(QuizID);
        }
    }
}

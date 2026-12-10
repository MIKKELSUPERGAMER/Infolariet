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

        private HiScoreEntry(string name, string avatarFilePath, int score, Guid quizID)
        {
            Name = name;
            AvatarFilePath = avatarFilePath;
            Score = score;
            QuizID = quizID;
        }

        public static HiScoreEntry Create(string Name, string AvatarFilePath, int Score, Guid quizID)
        {
            return new HiScoreEntry(Name, AvatarFilePath, Score, quizID);
        }

        // FIX B1 + B2 (se bugs.md): Update sætter felterne på en entity der allerede findes,
        // så ID'et bevares. Bruges af PUT i controlleren, og af DTOToHiScoreEntry i mapperen,
        // så POST også gemmer de felter Create(...) ikke tager imod.
        public void Update(string name, string avatarFilePath, int score)
        {
            Name = name;
            AvatarFilePath = avatarFilePath;
            Score = score;
        }
    }
}

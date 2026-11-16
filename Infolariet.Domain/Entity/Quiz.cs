using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class Quiz : Entity
    {
        //EF
        public virtual MainPage MainPage { get; private set; }
        public virtual List<Question> Questions { get; private set; } = new List<Question>();
        public virtual List<HiScoreEntry> HiScoreEntries { get; private set; } = new List<HiScoreEntry>();

        private Quiz()
        {

        }

        public static Quiz Create()
        {
            return new Quiz();
        }
    }
}

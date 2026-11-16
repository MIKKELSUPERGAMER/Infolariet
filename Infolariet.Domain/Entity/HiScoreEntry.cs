using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class HiScoreEntry : Entity
    {

        private HiScoreEntry()
        {

        }

        public static HiScoreEntry Create()
        {
            return new HiScoreEntry();
        }
    }
}

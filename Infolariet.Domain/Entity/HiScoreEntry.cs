using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class HiScoreEntry : Entity
    {
        public string Name { get; private set; }
        public byte[] AvatarFile { get; private set; }

        //EF
        public virtual Quiz Quiz { get; private set; }

        private HiScoreEntry()
        {

        }

        public static HiScoreEntry Create()
        {
            return new HiScoreEntry();
        }
    }
}

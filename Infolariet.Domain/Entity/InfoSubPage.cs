using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class InfoSubPage : AggregateRoot
    {
        public string InfoSubPageText { get; private set; } = string.Empty;
        public string InfoSubPageFilePath { get; private set; } = string.Empty;

        //EF
        public virtual InfoPage InfoPage { get; private set; }
        public Guid InfoPageID { get; private set; }

        private InfoSubPage(Guid InfoPageID)
        {
            this.InfoPageID = InfoPageID;
        }

        public static InfoSubPage Create(Guid InfoPageID)
        {
            return new InfoSubPage(InfoPageID);
        }
    }
}

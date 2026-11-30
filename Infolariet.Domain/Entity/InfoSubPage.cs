using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class InfoSubPage : AggregateRoot
    {
        public string InfoSubPageTitle { get; private set; } = string.Empty;
        public string InfoSubPageText { get; private set; } = string.Empty;
        public string InfoSubPageFilePath { get; private set; } = string.Empty;

        //EF
        public virtual InfoPage InfoPage { get; private set; }
        public Guid InfoPageID { get; private set; }

        private InfoSubPage(Guid infoPageID)
        {
            InfoSubPageTitle = "Placeholder InfoSubPage Title";
            InfoSubPageText = "Placeholder InfoSubPage Text";
            InfoSubPageFilePath = "images/jotchua.jpg";

            InfoPageID = infoPageID;
        }

        public static InfoSubPage Create(Guid infoPageID)
        {
            return new InfoSubPage(infoPageID);
        }
    }
}

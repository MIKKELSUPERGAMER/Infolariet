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

        private InfoSubPage(string infoSubPageTitle, string infoSubPageText, Guid infoPageID)
        {
            InfoSubPageTitle = infoSubPageTitle;
            InfoSubPageText = infoSubPageText;
            InfoSubPageFilePath = "images/jotchua.jpg";

            InfoPageID = infoPageID;
        }

        public static InfoSubPage Create(string infoSubPageTitle, string infoSubPageText, Guid infoPageID)
        {
            return new InfoSubPage(infoSubPageTitle, infoSubPageText, infoPageID);
        }
    }
}

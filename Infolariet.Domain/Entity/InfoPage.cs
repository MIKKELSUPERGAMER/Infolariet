using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class InfoPage : AggregateRoot
    {
        public string InfoPageTitle { get; private set; } = string.Empty;
        public string InfoPageText { get; private set; } = string.Empty;
        public string InfoPageFilePath { get; private set; } = string.Empty;

        //EF
        public virtual MainPage MainPage { get; private set; }
        public Guid MainPageID { get; private set; }
        public virtual List<InfoSubPage> InfoSubPages { get; private set; } = new List<InfoSubPage>();
        
        private InfoPage(string infoPageTitle, string infoPageText, Guid mainPageID)
        {
            InfoPageTitle = infoPageTitle;
            InfoPageText = infoPageText;
            InfoPageFilePath = "images/jotchua.jpg";

            MainPageID = mainPageID;
        }

        public static InfoPage Create(string infoPageTitle, string infoPageText, Guid mainPageID)
        {
            return new InfoPage(infoPageTitle, infoPageText, mainPageID);
        }

        public static InfoPage UpdateInfoPage(Guid id, string infoPageTitle, string infoPageText, string infoPageFilePath, Guid mainPageID)
        {
            var infoPage = new InfoPage(infoPageTitle, infoPageText, mainPageID)
            {
                ID = id
            };
            return infoPage;
        }
    }
}

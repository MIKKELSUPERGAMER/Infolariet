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
        
        private InfoPage(Guid mainPageID)
        {
            InfoPageTitle = "Placeholder InfoPage Title";
            InfoPageText = "Placeholder InfoPage Text";
            InfoPageFilePath = "images/jotchua.jpg";

            MainPageID = mainPageID;
        }

        public static InfoPage Create(Guid mainPageID)
        {
            return new InfoPage(mainPageID);
        }
    }
}

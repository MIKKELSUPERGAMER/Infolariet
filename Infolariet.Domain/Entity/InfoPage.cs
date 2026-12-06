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

        // FIX B1 + B2 (se bugs.md): Update sætter felterne på en entity der allerede findes,
        // så ID'et bevares. Bruges af PUT i controlleren, og af DTOToInfoPage i mapperen,
        // så POST også gemmer de felter Create(...) ikke tager imod.
        // Tomme billedstier/farver ignoreres, så standardværdien fra Create(...) bliver stående.
        public void Update(string infoPageTitle, string infoPageText, string infoPageFilePath)
        {
            InfoPageTitle = infoPageTitle;
            InfoPageText = infoPageText;
            InfoPageFilePath = string.IsNullOrWhiteSpace(infoPageFilePath) ? InfoPageFilePath : infoPageFilePath;
        }
    }
}

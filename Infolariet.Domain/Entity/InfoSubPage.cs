using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

        // FIX B1 + B2 (se bugs.md): Update sætter felterne på en entity der allerede findes,
        // så ID'et bevares. Bruges af PUT i controlleren, og af DTOToInfoSubPage i mapperen,
        // så POST også gemmer de felter Create(...) ikke tager imod.
        // Tomme billedstier/farver ignoreres, så standardværdien fra Create(...) bliver stående.
        public void Update(string infoSubPageTitle, string infoSubPageText, string infoSubPageFilePath)
        {
            InfoSubPageTitle = infoSubPageTitle;
            InfoSubPageText = infoSubPageText;
            InfoSubPageFilePath = string.IsNullOrWhiteSpace(infoSubPageFilePath) ? InfoSubPageFilePath : infoSubPageFilePath;
        }
    }
}

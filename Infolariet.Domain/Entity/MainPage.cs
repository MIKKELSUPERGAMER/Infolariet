using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class MainPage : AggregateRoot
    {
        public string MainPageTitle { get; private set; } = string.Empty;
        public string MainPageText { get; private set; } = string.Empty;
        public string MainPageFilePath { get; private set; } = string.Empty;
        public string MainPageColor { get; private set; }

        //EF
        public virtual List<InfoPage> InfoPages { get; private set; } = new List<InfoPage>();
        public virtual List<Quiz> Quizzes { get; private set; } = new List<Quiz>();

        private MainPage(string mainPageTitle, string mainPageText)
        {
            MainPageTitle = mainPageTitle;
            MainPageText = mainPageText;
            MainPageFilePath = "images/jotchua.jpg";
            MainPageColor = "forestgreen"; //default værdi er grøn!
        }

        public static MainPage Create(string mainPageTitle, string mainPageText)
        {
            return new MainPage(mainPageTitle, mainPageText);
        }

        // FIX B1 + B2 (se bugs.md): Update sætter felterne på en entity der allerede findes,
        // så ID'et bevares. Bruges af PUT i controlleren, og af DTOToMainPage i mapperen,
        // så POST også gemmer de felter Create(...) ikke tager imod.
        // Tomme billedstier/farver ignoreres, så standardværdien fra Create(...) bliver stående.
        public void Update(string mainPageTitle, string mainPageText, string mainPageFilePath, string mainPageColor)
        {
            MainPageTitle = mainPageTitle;
            MainPageText = mainPageText;
            MainPageFilePath = string.IsNullOrWhiteSpace(mainPageFilePath) ? MainPageFilePath : mainPageFilePath;
            MainPageColor = string.IsNullOrWhiteSpace(mainPageColor) ? MainPageColor : mainPageColor;
        }
    }
}

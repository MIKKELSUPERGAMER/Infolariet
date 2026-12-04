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

        public static MainPage UpdateMainPage(Guid id, string mainPageTitle, string mainPageText, string mainPageFilePath, string mainPageColor)
        {
            var mainPage = new MainPage(mainPageTitle, mainPageText)
            {
                ID = id
            };
            return mainPage;
        }
    }
}
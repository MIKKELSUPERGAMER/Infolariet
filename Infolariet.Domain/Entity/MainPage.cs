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

        private MainPage()
        {
            MainPageTitle = "Placeholder MainPage Title";
            MainPageText = "Placeholder MainPage Text";
            MainPageFilePath = "images/jotchua.jpg";
            MainPageColor = "forestgreen"; //default værdi er grøn!
        }

        public static MainPage Create()
        {
            return new MainPage();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class MainPage : AggregateRoot
    {
        //EF
        public virtual List<InfoPage> InfoPages { get; private set; } = new List<InfoPage>();
        public virtual List<Quiz> Quizzes { get; private set; } = new List<Quiz>();

        private MainPage()
        {

        }

        public static MainPage Create()
        {
            return new MainPage();
        }
    }
}

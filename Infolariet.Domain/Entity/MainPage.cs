using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class MainPage : AggregateRoot
    {

        private MainPage()
        {

        }

        public static MainPage Create()
        {
            return new MainPage();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class InfoPage : AggregateRoot
    {

        private InfoPage()
        {

        }

        public static InfoPage Create()
        {
            return new InfoPage();
        }
    }
}

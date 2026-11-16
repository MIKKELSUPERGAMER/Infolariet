using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class InfoSubPage : AggregateRoot
    {
        //EF
        public virtual InfoPage InfoPage { get; private set; }

        private InfoSubPage()
        {

        }

        public static InfoSubPage Create()
        {
            return new InfoSubPage();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class InfoPage : AggregateRoot
    {
        //EF
        public virtual MainPage MainPage { get; private set; }
        public virtual List<InfoSubPage> InfoSubPages { get; private set; } = new List<InfoSubPage>();
        
        private InfoPage()
        {

        }

        public static InfoPage Create()
        {
            return new InfoPage();
        }
    }
}

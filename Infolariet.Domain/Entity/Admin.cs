using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class Admin : AggregateRoot
    {

        private Admin()
        {

        }

        public static Admin Create()
        {
            return new Admin();
        }
    }
}

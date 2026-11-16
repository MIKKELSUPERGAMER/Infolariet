using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class Quiz : Entity
    {

        private Quiz()
        {

        }

        public static Quiz Create()
        {
            return new Quiz();
        }
    }
}

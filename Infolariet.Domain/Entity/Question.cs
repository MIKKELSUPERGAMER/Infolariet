using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class Question : AggregateRoot
    {

        private Question()
        {

        }

        public static Question Create()
        {
            return new Question();
        }
    }
}

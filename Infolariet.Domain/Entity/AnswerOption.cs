using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class AnswerOption : AggregateRoot
    {

        private AnswerOption()
        {

        }

        public static AnswerOption Create()
        {
            return new AnswerOption();
        }
    }
}

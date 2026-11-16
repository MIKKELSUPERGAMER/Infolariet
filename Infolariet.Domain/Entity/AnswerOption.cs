using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class AnswerOption : AggregateRoot
    {
        //EF
        public virtual Question Question { get; private set; }

        private AnswerOption()
        {

        }

        public static AnswerOption Create()
        {
            return new AnswerOption();
        }
    }
}

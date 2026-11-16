using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class Question : AggregateRoot
    {
        //EF
        public virtual Quiz Quiz { get; private set; }
        public virtual List<AnswerOption> AnswerOptions { get; private set; } = new List<AnswerOption>();

        private Question()
        {

        }

        public static Question Create()
        {
            return new Question();
        }
    }
}

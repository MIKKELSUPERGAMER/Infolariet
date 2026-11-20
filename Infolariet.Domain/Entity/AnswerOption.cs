using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class AnswerOption : AggregateRoot
    {
        public string AnswerOptionText { get; private set; } = string.Empty;
        public bool Correct { get; private set; }

        //EF
        public virtual Question Question { get; private set; }
        public Guid QuestionID { get; private set; }

        private AnswerOption(Guid QuestionID)
        {
            this.QuestionID = QuestionID;
        }

        public static AnswerOption Create(Guid QuestionID)
        {
            return new AnswerOption(QuestionID);
        }
    }
}

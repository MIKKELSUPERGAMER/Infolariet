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

        private AnswerOption(Guid questionID)
        {
            AnswerOptionText = "Placeholder Answer Option";
            Correct = false;

            QuestionID = questionID;
        }

        public static AnswerOption Create(Guid questionID)
        {
            return new AnswerOption(questionID);
        }
    }
}

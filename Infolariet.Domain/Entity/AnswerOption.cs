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

        private AnswerOption(string answerOptionText, bool correct, Guid questionID)
        {
            AnswerOptionText = answerOptionText;
            Correct = correct;

            QuestionID = questionID;
        }

        public static AnswerOption Create(string answerOptionText, bool correct, Guid questionID)
        {
            return new AnswerOption(answerOptionText, correct, questionID);
        }

        public static AnswerOption UpdateAnswerOption(Guid id, string answerOptionText, bool correct, Guid questionID)
        {
            var answerOption = new AnswerOption(answerOptionText, correct, questionID)
            {
                ID = id
            };
            return answerOption;
        }
    }
}

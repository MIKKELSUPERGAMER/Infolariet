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

        // FIX B1 + B2 (se bugs.md): Update sætter felterne på en entity der allerede findes,
        // så ID'et bevares. Bruges af PUT i controlleren, og af DTOToAnswerOption i mapperen,
        // så POST også gemmer de felter Create(...) ikke tager imod.
        public void Update(string answerOptionText, bool correct)
        {
            AnswerOptionText = answerOptionText;
            Correct = correct;
        }
    }
}

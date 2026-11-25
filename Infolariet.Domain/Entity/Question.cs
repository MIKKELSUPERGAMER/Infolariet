using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class Question : AggregateRoot
    {
        public string QuestionText { get; private set; } = string.Empty;
        public string QuestionFilePath { get; private set; } = string.Empty;
        public int QuestionTimeSeconds { get; private set; }
        public int QuestionOrder { get; private set; }
        public int QuestionPointValue { get; private set; }

        //EF
        public virtual Quiz Quiz { get; private set; }
        public Guid QuizID { get; private set; }
        public virtual List<AnswerOption> AnswerOptions { get; private set; } = new List<AnswerOption>();

        private Question(Guid QuizID)
        {
            this.QuizID = QuizID;
            AnswerOption.Create(ID);
            QuestionTimeSeconds = 30;
            QuestionPointValue = 10;
        }

        public static Question Create(Guid QuizID)
        {
            return new Question(QuizID);
        }
    }
}

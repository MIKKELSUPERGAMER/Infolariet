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

        private Question(int questionOrder, Guid quizID)
        {
            QuestionText = "Placeholder Question";
            QuestionFilePath = "images/jotchua.jpg";
            QuestionTimeSeconds = 30;
            QuestionOrder = questionOrder;
            QuestionPointValue = 10;

            QuizID = quizID;
        }

        public static Question Create(int questionOrder, Guid quizID)
        {
            return new Question(questionOrder, quizID);
        }
    }
}

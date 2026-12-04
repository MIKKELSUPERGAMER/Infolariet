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

        private Question(string questionText, int questionOrder, Guid quizID)
        {
            QuestionText = questionText;
            QuestionFilePath = "images/jotchua.jpg";
            QuestionTimeSeconds = 30;
            QuestionOrder = questionOrder;
            QuestionPointValue = 100;

            QuizID = quizID;
        }

        public static Question Create(string questionText, int questionOrder, Guid quizID)
        {
            return new Question(questionText, questionOrder, quizID);
        }

        public static Question UpdateQuestion(Guid id, string questionText, string questionFilePath, int questionTimeSeconds, int questionOrder, int questionPointValue, Guid quizID)
        {
            var question = new Question(questionText, questionOrder, quizID)
            {
                ID = id
            };
            return question;
        }
    }
}

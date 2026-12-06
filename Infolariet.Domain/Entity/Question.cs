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

        // FIX B1 + B2 (se bugs.md): Update sætter felterne på en entity der allerede findes,
        // så ID'et bevares. Bruges af PUT i controlleren, og af DTOToQuestion i mapperen,
        // så POST også gemmer de felter Create(...) ikke tager imod.
        // Tomme billedstier/farver ignoreres, så standardværdien fra Create(...) bliver stående.
        public void Update(string questionText, string questionFilePath, int questionTimeSeconds, int questionOrder, int questionPointValue)
        {
            QuestionText = questionText;
            QuestionFilePath = string.IsNullOrWhiteSpace(questionFilePath) ? QuestionFilePath : questionFilePath;
            QuestionTimeSeconds = questionTimeSeconds > 0 ? questionTimeSeconds : QuestionTimeSeconds; // 0 sek. ville ødelægge timeren
            QuestionOrder = questionOrder;
            QuestionPointValue = questionPointValue;
        }
    }
}

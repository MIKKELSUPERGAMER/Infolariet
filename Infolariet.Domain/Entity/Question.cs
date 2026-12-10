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

        // Spørgsmålstype (se QuestionType.cs). Slider-felterne bruges kun af "Gæt tallet"
        public QuestionType QuestionType { get; private set; } = QuestionType.MultipleChoice;
        public int SliderMax { get; private set; }
        public int SliderAnswer { get; private set; }
        public string SliderUnit { get; private set; } = string.Empty;

        // "Vidste du?"-teksten der vises efter svaret (tom = ingen boks)
        public string QuestionFact { get; private set; } = string.Empty;

        // Concurrency token (optimistic concurrency): får en ny værdi hver gang spørgsmålet ændres.
        // Har en anden admin gemt spørgsmålet imens, passer værdien ikke, og API'en svarer 409 Conflict
        public Guid Version { get; private set; } = Guid.NewGuid();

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
            Version = Guid.NewGuid(); // ny version, så en anden der har den gamle ikke kan overskrive denne ændring
        }

        public void SetFact(string fact)
        {
            QuestionFact = fact?.Trim() ?? string.Empty;
        }

        // Sætter spørgsmålstypen. For "Gæt tallet" skal der være et højeste tal (over 0),
        // og det rigtige tal holdes inden for 0 til det højeste tal.
        public void SetQuestionType(QuestionType questionType, int sliderMax, int sliderAnswer, string sliderUnit)
        {
            QuestionType = questionType;
            if (questionType == QuestionType.Slider)
            {
                SliderMax = sliderMax > 0 ? sliderMax : 100;
                SliderAnswer = Math.Clamp(sliderAnswer, 0, SliderMax);
                SliderUnit = sliderUnit?.Trim() ?? string.Empty;
            }
            else
            {
                SliderMax = 0;
                SliderAnswer = 0;
                SliderUnit = string.Empty;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class QuizPage : Entity
    {

        private QuizPage()
        {

        }

        public static QuizPage Create()
        {
            return new QuizPage();
        }
    }
}

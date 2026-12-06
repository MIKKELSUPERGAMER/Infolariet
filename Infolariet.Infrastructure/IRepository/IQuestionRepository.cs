using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.IRepository
{
    public interface IQuestionRepository
    {
        Task<List<Question>> GetAllQuestionsAsync();
        Task<Question?> GetQuestionByIDAsync(Guid id); // FIX B3: null hvis ID'et ikke findes
        Task<List<Question>> GetQuestionsByQuizIDAsync(Guid quizID);
        Task AddQuestionAsync(Question question);
        Task UpdateQuestionAsync(Question question);
        Task DeleteQuestionAsync(Guid id);
    }
}

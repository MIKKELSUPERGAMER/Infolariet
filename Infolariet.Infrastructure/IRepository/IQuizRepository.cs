using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.IRepository
{
    public interface IQuizRepository
    {
        Task<List<Quiz>> GetAllQuizzesAsync();
        Task<Quiz?> GetQuizByIDAsync(Guid id); // FIX B3: null hvis ID'et ikke findes
        Task<List<Quiz>> GetQuizzesByMainPageIDAsync(Guid mainPageID);
        Task AddQuizAsync(Quiz quiz);
        Task UpdateQuizAsync(Quiz quiz);
        Task DeleteQuizAsync(Guid id);
    }
}

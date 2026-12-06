using Infolariet.Domain.Entity; 
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.IRepository
{
    public interface IAnswerOptionRepository
    {
        Task<List<AnswerOption>> GetAllAnswerOptionsAsync();
        Task<AnswerOption?> GetAnswerOptionByIDAsync(Guid id); // FIX B3: null hvis ID'et ikke findes
        Task<List<AnswerOption>> GetAnswerOptionsByQuestionIDAsync(Guid questionID);
        Task AddAnswerOptionAsync(AnswerOption answerOption);
        Task UpdateAnswerOptionAsync(AnswerOption answerOption);
        Task DeleteAnswerOptionAsync(Guid id);
    }
}

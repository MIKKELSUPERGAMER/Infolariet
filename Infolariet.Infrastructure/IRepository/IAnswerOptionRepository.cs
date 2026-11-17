using Infolariet.Domain.Entity; 
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.IRepository
{
    public interface IAnswerOptionRepository
    {
        Task<List<AnswerOption>> GetAllAnswerOptionsAsync();
        Task<AnswerOption> GetAnswerOptionByIDAsync(Guid id);
        Task AddAnswerOptionAsync(AnswerOption answerOption);
        Task UpdateAnswerOptionAsync(AnswerOption answerOption);
        Task DeleteAnswerOptionAsync(AnswerOption answerOption);
    }
}

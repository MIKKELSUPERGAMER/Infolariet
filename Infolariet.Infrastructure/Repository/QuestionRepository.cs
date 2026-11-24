using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Data;
using Infolariet.Infrastructure.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Repository
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly InfolarietDbContext _context;

        public QuestionRepository(InfolarietDbContext context)
        {
            _context = context;
        }

        //CREATE
        public async Task AddQuestionAsync(Question question)
        {
            _context.Questions.Add(question);
            await _context.SaveChangesAsync();
        }

        //READ
        public async Task<List<Question>> GetAllQuestionsAsync()
        {
            return await _context.Questions.ToListAsync();
        }
        public async Task<Question> GetQuestionByIDAsync(Guid id)
        {
            return await _context.Questions.FindAsync(id);
        }
        public async Task<List<Question>> GetQuestionsByQuizIDAsync(Guid quizID)
        {
            return await _context.Questions
                .Where(q => q.QuizID == quizID)
                .ToListAsync();
        }

        //UPDATE
        public async Task UpdateQuestionAsync(Question question)
        {
            _context.Questions.Update(question);
            await _context.SaveChangesAsync();
        }

        //DELETE
        public async Task DeleteQuestionAsync(Guid id)
        {
            var question = await GetQuestionByIDAsync(id);
            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();
        }
    }
}

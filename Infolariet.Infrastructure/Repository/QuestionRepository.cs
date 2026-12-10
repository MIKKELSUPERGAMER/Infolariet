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
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.Questions
                .Include(x => x.AnswerOptions)
                .ToListAsync();
        }
        // FIX B3 (se bugs.md): returnerer null (ikke en crash) når ID'et ikke findes - controlleren svarer så 404
        public async Task<Question?> GetQuestionByIDAsync(Guid id)
        {
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.Questions
                .Include(x => x.AnswerOptions)
                .FirstOrDefaultAsync(x => x.ID == id);
        }
        public async Task<List<Question>> GetQuestionsByQuizIDAsync(Guid quizID)
        {
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.Questions
                .Include(x => x.AnswerOptions)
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
            if (question == null) return; // FIX B3 (se bugs.md): Remove(null) gav en crash
            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();
        }
    }
}

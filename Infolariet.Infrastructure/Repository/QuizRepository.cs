using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Data;
using Infolariet.Infrastructure.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Repository
{
    public class QuizRepository : IQuizRepository
    {
        private readonly InfolarietDbContext _context;

        public QuizRepository(InfolarietDbContext context)
        {
            _context = context;
        }

        //CREATE
        public async Task AddQuizAsync(Quiz quiz)
        {
            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync();
        }

        //READ
        public async Task<List<Quiz>> GetAllQuizzesAsync()
        {
            return await _context.Quizzes.ToListAsync();
        }
        public async Task<Quiz> GetQuizByIDAsync(Guid id)
        {
            return await _context.Quizzes.FindAsync(id);
        }
        public async Task<List<Quiz>> GetQuizzesByMainPageIDAsync(Guid mainPageID)
        {
            return await _context.Quizzes
                .Where(q => q.MainPageID == mainPageID)
                .ToListAsync();
        }

        //UPDATE
        public async Task UpdateQuizAsync(Quiz quiz)
        {
            _context.Quizzes.Update(quiz);
            await _context.SaveChangesAsync();
        }

        //DELETE
        public async Task DeleteQuizAsync(Guid id)
        {
            var quiz = await GetQuizByIDAsync(id);
            _context.Quizzes.Remove(quiz);
            await _context.SaveChangesAsync();
        }
    }
}

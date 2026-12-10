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
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.Quizzes
                .Include(x => x.Questions)
                .Include(x => x.HiScoreEntries)
                .ToListAsync();
        }
        // FIX B3 (se bugs.md): returnerer null (ikke en crash) når ID'et ikke findes - controlleren svarer så 404
        public async Task<Quiz?> GetQuizByIDAsync(Guid id)
        {
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.Quizzes
                .Include(x => x.Questions)
                .Include(x => x.HiScoreEntries)
                .FirstOrDefaultAsync(x => x.ID == id);
        }
        public async Task<List<Quiz>> GetQuizzesByMainPageIDAsync(Guid mainPageID)
        {
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.Quizzes
                .Include(x => x.Questions)
                .Include(x => x.HiScoreEntries)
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
            if (quiz == null) return; // FIX B3 (se bugs.md): Remove(null) gav en crash
            _context.Quizzes.Remove(quiz);
            await _context.SaveChangesAsync();
        }
    }
}

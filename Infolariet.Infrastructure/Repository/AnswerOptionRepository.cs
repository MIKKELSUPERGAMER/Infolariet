using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Data;
using Infolariet.Infrastructure.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Repository
{
    public class AnswerOptionRepository : IAnswerOptionRepository
    {
        private readonly InfolarietDbContext _context;

        public AnswerOptionRepository(InfolarietDbContext context)
        {
            _context = context;
        }

        //CREATE
        public async Task AddAnswerOptionAsync(AnswerOption answerOption)
        {
            _context.AnswerOptions.Add(answerOption);
            await _context.SaveChangesAsync();
        }

        //READ
        public async Task<List<AnswerOption>> GetAllAnswerOptionsAsync()
        {
            return await _context.AnswerOptions.ToListAsync();
        }
        // FIX B3 (se bugs.md): returnerer null (ikke en crash) når ID'et ikke findes - controlleren svarer så 404
        public async Task<AnswerOption?> GetAnswerOptionByIDAsync(Guid id)
        {
            return await _context.AnswerOptions.FindAsync(id);
        }
        public async Task<List<AnswerOption>> GetAnswerOptionsByQuestionIDAsync(Guid questionID)
        {
            return await _context.AnswerOptions
                .Where(ao => ao.QuestionID == questionID)
                .ToListAsync();
        }

        //UPDATE
        public async Task UpdateAnswerOptionAsync(AnswerOption answerOption)
        {
            _context.AnswerOptions.Update(answerOption);
            await _context.SaveChangesAsync();
        }

        //DELETE
        public async Task DeleteAnswerOptionAsync(Guid id)
        {
            var answerOption = await GetAnswerOptionByIDAsync(id);
            if (answerOption == null) return; // FIX B3 (se bugs.md): Remove(null) gav en crash
            _context.AnswerOptions.Remove(answerOption);
            await _context.SaveChangesAsync();
        }
    }
}

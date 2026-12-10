using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Data;
using Infolariet.Infrastructure.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Repository
{
    public class HiScoreEntryRepository : IHiScoreEntryRepository
    {
        private readonly InfolarietDbContext _context;

        public HiScoreEntryRepository(InfolarietDbContext context)
        {
            _context = context;
        }

        //CREATE
        public async Task AddHiScoreEntryAsync(HiScoreEntry hiScoreEntry)
        {
            _context.HiScoreEntries.Add(hiScoreEntry);
            await _context.SaveChangesAsync();
        }

        //READ
        public async Task<List<HiScoreEntry>> GetAllHiScoreEntriesAsync()
        {
            return await _context.HiScoreEntries.ToListAsync();
        }
        // FIX B3 (se bugs.md): returnerer null (ikke en crash) når ID'et ikke findes - controlleren svarer så 404
        public async Task<HiScoreEntry?> GetHiScoreEntryByIDAsync(Guid id)
        {
            return await _context.HiScoreEntries.FindAsync(id);
        }
        public async Task<List<HiScoreEntry>> GetHiScoreEntriesByQuizIDAsync(Guid quizID)
        {
            return await _context.HiScoreEntries
                .Where(hse => hse.QuizID == quizID)
                .ToListAsync();
        }

        //UPDATE
        public async Task UpdateHiScoreEntryAsync(HiScoreEntry hiScoreEntry)
        {
            _context.HiScoreEntries.Update(hiScoreEntry);
            await _context.SaveChangesAsync();
        }

        //DELETE
        public async Task DeleteHiScoreEntryAsync(Guid id)
        {
            var hiScoreEntry = await GetHiScoreEntryByIDAsync(id);
            if (hiScoreEntry == null) return; // FIX B3 (se bugs.md): Remove(null) gav en crash
            _context.HiScoreEntries.Remove(hiScoreEntry);
            await _context.SaveChangesAsync();
        }
    }
}

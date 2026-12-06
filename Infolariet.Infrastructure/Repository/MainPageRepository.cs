using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Data;
using Infolariet.Infrastructure.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Repository
{
    public class MainPageRepository : IMainPageRepository
    {
        private readonly InfolarietDbContext _context;

        public MainPageRepository(InfolarietDbContext context)
        {
            _context = context;
        }

        //CREATE
        public async Task AddMainPageAsync(MainPage mainPage)
        {
            _context.MainPages.Add(mainPage);
            await _context.SaveChangesAsync();
        }

        //READ
        public async Task<List<MainPage>> GetAllMainPagesAsync()
        {
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.MainPages
                .Include(x => x.InfoPages)
                .Include(x => x.Quizzes)
                .ToListAsync();
        }
        // FIX B3 (se bugs.md): returnerer null (ikke en crash) når ID'et ikke findes - controlleren svarer så 404
        public async Task<MainPage?> GetMainPageByIDAsync(Guid id)
        {
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.MainPages
                .Include(x => x.InfoPages)
                .Include(x => x.Quizzes)
                .FirstOrDefaultAsync(x => x.ID == id);
        }

        //UPDATE
        public async Task UpdateMainPageAsync(MainPage mainPage)
        {
            _context.MainPages.Update(mainPage);
            await _context.SaveChangesAsync();
        }

        //DELETE
        public async Task DeleteMainPageAsync(Guid id)
        {
            var mainPage = await GetMainPageByIDAsync(id);
            if (mainPage == null) return; // FIX B3 (se bugs.md): Remove(null) gav en crash
            _context.MainPages.Remove(mainPage);
            await _context.SaveChangesAsync();
        }
    }
}

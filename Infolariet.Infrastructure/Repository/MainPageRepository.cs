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
            return await _context.MainPages.ToListAsync();
        }
        public async Task<MainPage> GetMainPageByIDAsync(Guid id)
        {
            return await _context.MainPages.FindAsync(id);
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
            _context.MainPages.Remove(mainPage);
            await _context.SaveChangesAsync();
        }
    }
}

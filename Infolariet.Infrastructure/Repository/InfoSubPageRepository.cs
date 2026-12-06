using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Data;
using Infolariet.Infrastructure.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Repository
{
    public class InfoSubPageRepository : IInfoSubPageRepository
    {
        private readonly InfolarietDbContext _context;

        public InfoSubPageRepository(InfolarietDbContext context)
        {
            _context = context;
        }

        //CREATE
        public async Task AddInfoSubPageAsync(InfoSubPage infoSubPage)
        {
            _context.InfoSubPages.Add(infoSubPage);
            await _context.SaveChangesAsync();
        }

        //READ
        public async Task<List<InfoSubPage>> GetAllInfoSubPagesAsync()
        {
            return await _context.InfoSubPages.ToListAsync();
        }
        // FIX B3 (se bugs.md): returnerer null (ikke en crash) når ID'et ikke findes - controlleren svarer så 404
        public async Task<InfoSubPage?> GetInfoSubPageByIDAsync(Guid id)
        {
            return await _context.InfoSubPages.FindAsync(id);
        }
        public async Task<List<InfoSubPage>> GetInfoSubPagesByInfoPageIDAsync(Guid infoPageID)
        {
            return await _context.InfoSubPages
                .Where(isp => isp.InfoPageID == infoPageID)
                .ToListAsync();
        }

        //UPDATE
        public async Task UpdateInfoSubPageAsync(InfoSubPage infoSubPage)
        {
            _context.InfoSubPages.Update(infoSubPage);
            await _context.SaveChangesAsync();
        }

        //DELETE
        public async Task DeleteInfoSubPageAsync(Guid id)
        {
            var infoSubPage = await GetInfoSubPageByIDAsync(id);
            if (infoSubPage == null) return; // FIX B3 (se bugs.md): Remove(null) gav en crash
            _context.InfoSubPages.Remove(infoSubPage);
            await _context.SaveChangesAsync();
        }
    }
}

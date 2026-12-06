using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Data;
using Infolariet.Infrastructure.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Repository
{
    public class InfoPageRepository : IInfoPageRepository
    {
        private readonly InfolarietDbContext _context;

        public InfoPageRepository(InfolarietDbContext context)
        {
            _context = context;
        }

        //CREATE
        public async Task AddInfoPageAsync(InfoPage infoPage)
        {
            _context.InfoPages.Add(infoPage);
            await _context.SaveChangesAsync();
        }

        //READ
        public async Task<List<InfoPage>> GetAllInfoPagesAsync()
        {
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.InfoPages
                .Include(x => x.InfoSubPages)
                .ToListAsync();
        }
        // FIX B3 (se bugs.md): returnerer null (ikke en crash) når ID'et ikke findes - controlleren svarer så 404
        public async Task<InfoPage?> GetInfoPageByIDAsync(Guid id)
        {
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.InfoPages
                .Include(x => x.InfoSubPages)
                .FirstOrDefaultAsync(x => x.ID == id);
        }
        public async Task<List<InfoPage>> GetInfoPagesByMainPageIDAsync(Guid mainPageID)
        {
            // FIX B4 (se bugs.md): .Include så børne-listerne ikke altid er tomme i DTO'en
            return await _context.InfoPages
                .Include(x => x.InfoSubPages)
                .Where(ip => ip.MainPageID == mainPageID)
                .ToListAsync();
        }

        //UPDATE
        public async Task UpdateInfoPageAsync(InfoPage infoPage)
        {
            _context.InfoPages.Update(infoPage);
            await _context.SaveChangesAsync();
        }

        //DELETE
        public async Task DeleteInfoPageAsync(Guid id)
        {
            var infoPage = await GetInfoPageByIDAsync(id);
            if (infoPage == null) return; // FIX B3 (se bugs.md): Remove(null) gav en crash
            _context.InfoPages.Remove(infoPage);
            await _context.SaveChangesAsync();
        }
    }
}

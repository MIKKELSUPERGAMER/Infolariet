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
            return await _context.InfoPages.ToListAsync();
        }
        public async Task<InfoPage> GetInfoPageByIDAsync(Guid id)
        {
            return await _context.InfoPages.FindAsync(id);
        }
        public async Task<List<InfoPage>> GetInfoPagesByMainPageIDAsync(Guid mainPageID)
        {
            return await _context.InfoPages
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
            _context.InfoPages.Remove(infoPage);
            await _context.SaveChangesAsync();
        }
    }
}

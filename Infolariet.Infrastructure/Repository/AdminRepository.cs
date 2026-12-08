using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Data;
using Infolariet.Infrastructure.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.Repository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly InfolarietDbContext _context;

        public AdminRepository(InfolarietDbContext context)
        {
            _context = context;
        }

        //CREATE
        public async Task AddAdminAsync(Admin admin)
        {
            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();
        }

        //READ
        public async Task<List<Admin>> GetAllAdminsAsync()
        {
            return await _context.Admins.ToListAsync();
        }
        public async Task<Admin> GetAdminByIDAsync(Guid id)
        {
            return await _context.Admins.FindAsync(id);
        }

        // JWT (se bugs.md B6): login slår admin op på brugernavn
        public async Task<Admin?> GetAdminByUsernameAsync(string username)
        {
            return await _context.Admins.FirstOrDefaultAsync(a => a.Username == username);
        }

        //UPDATE
        public async Task UpdateAdminAsync(Admin admin)
        {
            _context.Admins.Update(admin);
            await _context.SaveChangesAsync();
        }

        //DELETE
        public async Task DeleteAdminAsync(Guid id)
        {
            var admin = await GetAdminByIDAsync(id);
            _context.Admins.Remove(admin);
            await _context.SaveChangesAsync();
        }
    }
}

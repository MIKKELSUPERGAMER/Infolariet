using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.IRepository
{
    public interface IAdminRepository
    {
        Task<List<Admin>> GetAllAdminsAsync();
        Task<Admin> GetAdminByIDAsync(Guid id);
        Task<Admin?> GetAdminByUsernameAsync(string username); // JWT (se bugs.md B6): bruges af login
        Task AddAdminAsync(Admin admin);
        Task UpdateAdminAsync(Admin admin);
        Task DeleteAdminAsync(Guid id);
    }
}

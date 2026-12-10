using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.IRepository
{
    public interface IMainPageRepository
    {
        Task<List<MainPage>> GetAllMainPagesAsync();
        Task<MainPage?> GetMainPageByIDAsync(Guid id); // FIX B3: null hvis ID'et ikke findes
        Task AddMainPageAsync(MainPage mainPage);
        Task UpdateMainPageAsync(MainPage mainPage);
        Task DeleteMainPageAsync(Guid id);
    }
}

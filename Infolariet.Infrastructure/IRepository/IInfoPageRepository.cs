using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.IRepository
{
    public interface IInfoPageRepository
    {
        Task<List<InfoPage>> GetAllInfoPagesAsync();
        Task<InfoPage?> GetInfoPageByIDAsync(Guid id); // FIX B3: null hvis ID'et ikke findes
        Task<List<InfoPage>> GetInfoPagesByMainPageIDAsync(Guid mainPageID);
        Task AddInfoPageAsync(InfoPage infoPage);
        Task UpdateInfoPageAsync(InfoPage infoPage);
        Task DeleteInfoPageAsync(Guid id);
    }
}

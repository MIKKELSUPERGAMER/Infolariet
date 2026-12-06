using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.IRepository
{
    public interface IInfoSubPageRepository
    {
        Task<List<InfoSubPage>> GetAllInfoSubPagesAsync();
        Task<InfoSubPage?> GetInfoSubPageByIDAsync(Guid id); // FIX B3: null hvis ID'et ikke findes
        Task<List<InfoSubPage>> GetInfoSubPagesByInfoPageIDAsync(Guid infoPageID);
        Task AddInfoSubPageAsync(InfoSubPage infoSubPage);
        Task UpdateInfoSubPageAsync(InfoSubPage infoSubPage);
        Task DeleteInfoSubPageAsync(Guid id);
    }
}

using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.IRepository
{
    public interface IInfoSubPageRepository
    {
        Task<List<InfoSubPage>> GetAllInfoSubPagesAsync();
        Task<InfoSubPage> GetInfoSubPageByIDAsync(Guid id);
        Task AddInfoSubPageAsync(InfoSubPage infoSubPage);
        Task UpdateInfoSubPageAsync(InfoSubPage infoSubPage);
        Task DeleteInfoSubPageAsync(InfoSubPage infoSubPage);
    }
}

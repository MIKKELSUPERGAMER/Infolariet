using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Infrastructure.IRepository
{
    public interface IHiScoreEntryRepository
    {
        Task<List<HiScoreEntry>> GetAllHiScoreEntriesAsync();
        Task<HiScoreEntry?> GetHiScoreEntryByIDAsync(Guid id); // FIX B3: null hvis ID'et ikke findes
        Task<List<HiScoreEntry>> GetHiScoreEntriesByQuizIDAsync(Guid quizID);
        Task AddHiScoreEntryAsync(HiScoreEntry hiScoreEntry);
        Task UpdateHiScoreEntryAsync(HiScoreEntry hiScoreEntry);
        Task DeleteHiScoreEntryAsync(Guid id);
    }
}

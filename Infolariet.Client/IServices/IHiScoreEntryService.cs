using Infolariet.Shared.DTO;

namespace Infolariet.Client.IServices
{
    public interface IHiScoreEntryService
    {
        Task<List<HiScoreEntryDTO>> GetAllHiScoreEntries();
        Task<HiScoreEntryDTO> GetHiScoreEntryByID(Guid id);
        Task<List<HiScoreEntryDTO>> GetHiScoreEntriesByQuizID(Guid quizID);
        Task<int> AddHiScoreEntry(HiScoreEntryDTO hiScoreEntry);
        Task<int> UpdateHiScoreEntry(HiScoreEntryDTO hiScoreEntry);
        Task<int> DeleteHiScoreEntry(Guid id);
    }
}

using Infolariet.Shared.DTO;

namespace Infolariet.Client.IServices
{
    public interface IInfoSubPageService
    {
        Task<List<InfoSubPageDTO>> GetAllInfoSubPages();
        Task<InfoSubPageDTO> GetInfoSubPageByID(Guid id);
        Task<List<InfoSubPageDTO>> GetInfoSubPagesByInfoPageID(Guid infoPageID);
        Task<int> AddInfoSubPage(InfoSubPageDTO infoSubPage);
        Task<int> UpdateInfoSubPage(InfoSubPageDTO infoSubPage);
        Task<int> DeleteInfoSubPage(Guid id);
    }
}

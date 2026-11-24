using Infolariet.Shared.DTO;

namespace Infolariet.Client.IServices
{
    public interface IInfoPageService
    {
        Task<List<InfoPageDTO>> GetAllInfoPages();
        Task<InfoPageDTO> GetInfoPageByID(Guid id);
        Task<List<InfoPageDTO>> GetInfoPagesByMainPageID(Guid mainPageID);
        Task<int> AddInfoPage(InfoPageDTO infoPage);
        Task<int> UpdateInfoPage(InfoPageDTO infoPage);
        Task<int> DeleteInfoPage(Guid id);
    }
}

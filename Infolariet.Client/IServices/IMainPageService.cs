using Infolariet.Shared.DTO;

namespace Infolariet.Client.IServices
{
    public interface IMainPageService
    {
        Task<List<MainPageDTO>> GetAllMainPages();
        Task<MainPageDTO> GetMainPageByID(Guid id);
        Task<int> AddMainPage(MainPageDTO mainPage);
        Task<int> UpdateMainPage(MainPageDTO mainPage);
        Task<int> DeleteMainPage(Guid id);
    }
}

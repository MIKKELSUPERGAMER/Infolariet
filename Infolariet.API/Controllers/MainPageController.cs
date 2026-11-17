using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;

using Microsoft.AspNetCore.Mvc;

namespace Infolariet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MainPageController : ControllerBase
    {
        private readonly IMainPageRepository _mainPageRepository;
        public MainPageController(IMainPageRepository mainPageRepository)
        {
            _mainPageRepository = mainPageRepository;
        }

        [HttpGet("getallmainpages")]
        public async Task<IEnumerable<MainPageDTO>> GetAllMainPages()
        {
            var mainPages = await _mainPageRepository.GetAllMainPagesAsync();
            return mainPages.Select(MainPageDTOMapper.ToMainPageDTO);
        }
    }
}

using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
using Microsoft.AspNetCore.Http.HttpResults;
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

        //CREATE
        [HttpPost]
        [EndpointSummary("Summary: Adds a new MainPage.")]
        [EndpointDescription("Adds a new MainPage entity to the database via repository pattern, then returns the added MainPage.")]
        public async Task<IActionResult> AddMainPage(MainPageDTO mainPageDTO)
        {
            var mainPage = MainPageDTOMapper.DTOToMainPage(mainPageDTO);
            await _mainPageRepository.AddMainPageAsync(mainPage);
            return Ok(MainPageDTOMapper.ToMainPageDTO(mainPage));
        }

        //READ
        [HttpGet("getallmainpages")]
        public async Task<IEnumerable<MainPageDTO>> GetAllMainPages()
        {
            var mainPages = await _mainPageRepository.GetAllMainPagesAsync();
            return mainPages.Select(MainPageDTOMapper.ToMainPageDTO);
        }

        //UPDATE


        //DELETE
        [HttpDelete("{id}")]
        public async StatusCodeHttpResult DeleteMainPage()
        {
            _mainPageRepository.DeleteMainPageAsync(id);
        }
    }
}

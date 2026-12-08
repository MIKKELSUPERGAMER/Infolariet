using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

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
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPost]
        [EndpointSummary("Summary: Adds a new MainPage.")]
        public async Task<IActionResult> AddMainPage(MainPageDTO mainPageDTO)
        {
            var mainPage = MainPageDTOMapper.DTOToMainPage(mainPageDTO);
            await _mainPageRepository.AddMainPageAsync(mainPage);
            return Ok(MainPageDTOMapper.ToMainPageDTO(mainPage));
        }

        //READ
        [HttpGet("getallmainpages")]
        [EndpointSummary("Summary: Returns all MainPages.")]
        public async Task<IEnumerable<MainPageDTO>> GetAllMainPages()
        {
            var mainPages = await _mainPageRepository.GetAllMainPagesAsync();
            return mainPages.Select(MainPageDTOMapper.ToMainPageDTO);
        }

        [HttpGet("{id}")]
        [EndpointSummary("Summary: Returns the MainPage with the specified ID.")]
        // FIX B3 (se bugs.md): 404 i stedet for en crash (500) når ID'et ikke findes
        public async Task<ActionResult<MainPageDTO>> GetMainPageByID(Guid id)
        {
            var mainPage = await _mainPageRepository.GetMainPageByIDAsync(id);
            if (mainPage == null) return NotFound();
            return MainPageDTOMapper.ToMainPageDTO(mainPage);
        }

        //UPDATE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPut]
        [EndpointSummary("Summary: Updates the MainPage with the ID specified in the JSON body.")]
        // FIX B1 (se bugs.md): før lavede DTOToMainPage en NY entity med et nyt ID, så intet blev gemt,
        // og metoden var 'void' uden await (fejl blev slugt og klienten fik altid 200).
        // Nu: hent den rigtige række, opdatér felterne, gem med await, og svar 204 eller 404.
        public async Task<IActionResult> Update(MainPageDTO mainPageDTO)
        {
            var mainPage = await _mainPageRepository.GetMainPageByIDAsync(mainPageDTO.ID);
            if (mainPage == null) return NotFound();

            mainPage.Update(mainPageDTO.MainPageTitle, mainPageDTO.MainPageText, mainPageDTO.MainPageFilePath, mainPageDTO.MainPageColor);
            await _mainPageRepository.UpdateMainPageAsync(mainPage);
            return NoContent();
        }

        //DELETE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the MainPage with the specified ID.")]
        // FIX B3 (se bugs.md): 404 når ID'et ikke findes (før: crash på Remove(null)), ellers 204
        public async Task<IActionResult> DeleteMainPage(Guid id)
        {
            var mainPage = await _mainPageRepository.GetMainPageByIDAsync(id);
            if (mainPage == null) return NotFound();

            await _mainPageRepository.DeleteMainPageAsync(id);
            return NoContent();
        }
    }
}

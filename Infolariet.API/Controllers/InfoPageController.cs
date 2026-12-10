using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Infolariet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InfoPageController : ControllerBase
    {
        private readonly IInfoPageRepository _infoPageRepository;
        public InfoPageController(IInfoPageRepository infoPageRepository)
        {
            _infoPageRepository = infoPageRepository;
        }

        //CREATE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPost]
        [EndpointSummary("Summary: Adds a new InfoPage.")]
        public async Task<IActionResult> AddInfoPage(InfoPageDTO infoPageDTO)
        {
            var infoPage = InfoPageDTOMapper.DTOToInfoPage(infoPageDTO);
            await _infoPageRepository.AddInfoPageAsync(infoPage);
            return Ok(InfoPageDTOMapper.ToInfoPageDTO(infoPage));
        }

        //READ
        [HttpGet("getallinfopages")]
        [EndpointSummary("Summary: Returns all InfoPages.")]
        public async Task<IEnumerable<InfoPageDTO>> GetAllInfoPages()
        {
            var infoPages = await _infoPageRepository.GetAllInfoPagesAsync();
            return infoPages.Select(InfoPageDTOMapper.ToInfoPageDTO);
        }

        [HttpGet("{id}")]
        [EndpointSummary("Summary: Returns the InfoPage with the specified ID.")]
        // FIX B3 (se bugs.md): 404 i stedet for en crash (500) når ID'et ikke findes
        public async Task<ActionResult<InfoPageDTO>> GetInfoPageByID(Guid id)
        {
            var infoPage = await _infoPageRepository.GetInfoPageByIDAsync(id);
            if (infoPage == null) return NotFound();
            return InfoPageDTOMapper.ToInfoPageDTO(infoPage);
        }

        [HttpGet("mainpage/{mainPageID}")]
        [EndpointSummary("Summary: Returns all InfoPages connected to the specified MainPageID.")]
        public async Task<IEnumerable<InfoPageDTO>> GetInfoPagesByMainPageID(Guid mainPageID)
        {
            var infoPages = await _infoPageRepository.GetInfoPagesByMainPageIDAsync(mainPageID);
            return infoPages.Select(InfoPageDTOMapper.ToInfoPageDTO);
        }

        //UPDATE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPut]
        [EndpointSummary("Summary: Updates the InfoPage with the ID specified in the JSON body.")]
        // FIX B1 (se bugs.md): før lavede DTOToInfoPage en NY entity med et nyt ID, så intet blev gemt,
        // og metoden var 'void' uden await (fejl blev slugt og klienten fik altid 200).
        // Nu: hent den rigtige række, opdatér felterne, gem med await, og svar 204 eller 404.
        public async Task<IActionResult> Update(InfoPageDTO infoPageDTO)
        {
            var infoPage = await _infoPageRepository.GetInfoPageByIDAsync(infoPageDTO.ID);
            if (infoPage == null) return NotFound();

            infoPage.Update(infoPageDTO.InfoPageTitle, infoPageDTO.InfoPageText, infoPageDTO.InfoPageFilePath);
            await _infoPageRepository.UpdateInfoPageAsync(infoPage);
            return NoContent();
        }

        //DELETE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the InfoPage with the specified ID.")]
        // FIX B3 (se bugs.md): 404 når ID'et ikke findes (før: crash på Remove(null)), ellers 204
        public async Task<IActionResult> DeleteInfoPage(Guid id)
        {
            var infoPage = await _infoPageRepository.GetInfoPageByIDAsync(id);
            if (infoPage == null) return NotFound();

            await _infoPageRepository.DeleteInfoPageAsync(id);
            return NoContent();
        }
    }
}

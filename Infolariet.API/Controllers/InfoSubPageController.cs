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
    public class InfoSubPageController : ControllerBase
    {
        private readonly IInfoSubPageRepository _infoSubPageRepository;
        public InfoSubPageController(IInfoSubPageRepository infoSubPageRepository)
        {
            _infoSubPageRepository = infoSubPageRepository;
        }

        //CREATE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPost]
        [EndpointSummary("Summary: Adds a new InfoSubPage.")]
        public async Task<IActionResult> AddInfoSubPage(InfoSubPageDTO infoSubPageDTO)
        {
            var infoSubPage = InfoSubPageDTOMapper.DTOToInfoSubPage(infoSubPageDTO);
            await _infoSubPageRepository.AddInfoSubPageAsync(infoSubPage);
            return Ok(InfoSubPageDTOMapper.ToInfoSubPageDTO(infoSubPage));
        }

        //READ
        [HttpGet("getallinfosubpages")]
        [EndpointSummary("Summary: Returns all InfoSubPages.")]
        public async Task<IEnumerable<InfoSubPageDTO>> GetAllInfoSubPages()
        {
            var infoSubPages = await _infoSubPageRepository.GetAllInfoSubPagesAsync();
            return infoSubPages.Select(InfoSubPageDTOMapper.ToInfoSubPageDTO);
        }

        [HttpGet("{id}")]
        [EndpointSummary("Summary: Returns the InfoSubPage with the specified ID.")]
        // FIX B3 (se bugs.md): 404 i stedet for en crash (500) når ID'et ikke findes
        public async Task<ActionResult<InfoSubPageDTO>> GetInfoSubPageByID(Guid id)
        {
            var infoSubPage = await _infoSubPageRepository.GetInfoSubPageByIDAsync(id);
            if (infoSubPage == null) return NotFound();
            return InfoSubPageDTOMapper.ToInfoSubPageDTO(infoSubPage);
        }

        [HttpGet("infopage/{infoPageID}")]
        [EndpointSummary("Summary: Returns all InfoSubPages connected to the specified InfoPageID.")]
        public async Task<IEnumerable<InfoSubPageDTO>> GetInfoSubPagesByInfoPageID(Guid infoPageID)
        {
            var infoSubPages = await _infoSubPageRepository.GetInfoSubPagesByInfoPageIDAsync(infoPageID);
            return infoSubPages.Select(InfoSubPageDTOMapper.ToInfoSubPageDTO);
        }

        //UPDATE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPut]
        [EndpointSummary("Summary: Updates the InfoSubPage with the ID specified in the JSON body.")]
        // FIX B1 (se bugs.md): før lavede DTOToInfoSubPage en NY entity med et nyt ID, så intet blev gemt,
        // og metoden var 'void' uden await (fejl blev slugt og klienten fik altid 200).
        // Nu: hent den rigtige række, opdatér felterne, gem med await, og svar 204 eller 404.
        public async Task<IActionResult> Update(InfoSubPageDTO infoSubPageDTO)
        {
            var infoSubPage = await _infoSubPageRepository.GetInfoSubPageByIDAsync(infoSubPageDTO.ID);
            if (infoSubPage == null) return NotFound();

            infoSubPage.Update(infoSubPageDTO.InfoSubPageTitle, infoSubPageDTO.InfoSubPageText, infoSubPageDTO.InfoSubPageFilePath);
            await _infoSubPageRepository.UpdateInfoSubPageAsync(infoSubPage);
            return NoContent();
        }

        //DELETE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the InfoSubPage with the specified ID.")]
        // FIX B3 (se bugs.md): 404 når ID'et ikke findes (før: crash på Remove(null)), ellers 204
        public async Task<IActionResult> DeleteInfoSubPage(Guid id)
        {
            var infoSubPage = await _infoSubPageRepository.GetInfoSubPageByIDAsync(id);
            if (infoSubPage == null) return NotFound();

            await _infoSubPageRepository.DeleteInfoSubPageAsync(id);
            return NoContent();
        }
    }
}

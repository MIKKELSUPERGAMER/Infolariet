using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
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
        public async Task<InfoSubPageDTO> GetInfoSubPageByID(Guid id)
        {
            var infoSubPage = await _infoSubPageRepository.GetInfoSubPageByIDAsync(id);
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
        [HttpPut]
        [EndpointSummary("Summary: Updates the InfoSubPage with the ID specified in the JSON body.")]
        public async Task Update(InfoSubPageDTO infoSubPage)
        {
            await _infoSubPageRepository.UpdateInfoSubPageAsync(InfoSubPageDTOMapper.DTOToInfoSubPageUpdate(infoSubPage));
        }

        //DELETE
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the InfoSubPage with the specified ID.")]
        public async Task<StatusCodeResult> DeleteInfoSubPage(Guid id) //returnerer en statuscode... 
        {
            await _infoSubPageRepository.DeleteInfoSubPageAsync(id);
            int statusCode = (int)HttpStatusCode.OK;
            return new StatusCodeResult(statusCode);
        }
    }
}

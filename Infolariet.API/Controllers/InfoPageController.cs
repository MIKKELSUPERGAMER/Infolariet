using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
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
        public async Task<InfoPageDTO> GetInfoPageByID(Guid id)
        {
            var infoPage = await _infoPageRepository.GetInfoPageByIDAsync(id);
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
        [HttpPut]
        [EndpointSummary("Summary: Updates the InfoPage with the ID specified in the JSON body.")]
        public async Task Update(InfoPageDTO infoPage)
        {
            await _infoPageRepository.UpdateInfoPageAsync(InfoPageDTOMapper.DTOToInfoPageUpdate(infoPage));
        }

        //DELETE
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the InfoPage with the specified ID.")]
        public async Task<StatusCodeResult> DeleteInfoPage(Guid id) //returnerer en statuscode... 
        {
            await _infoPageRepository.DeleteInfoPageAsync(id);
            int statusCode = (int)HttpStatusCode.OK;
            return new StatusCodeResult(statusCode);
        }
    }
}

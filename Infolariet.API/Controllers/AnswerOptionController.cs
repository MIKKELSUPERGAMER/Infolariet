using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Infolariet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnswerOptionController : ControllerBase
    {
        private readonly IAnswerOptionRepository _answerOptionRepository;
        public AnswerOptionController(IAnswerOptionRepository answerOptionRepository)
        {
            _answerOptionRepository = answerOptionRepository;
        }

        //CREATE
        [HttpPost]
        [EndpointSummary("Summary: Adds a new AnswerOption.")]
        public async Task<IActionResult> AddAnswerOption(AnswerOptionDTO answerOptionDTO)
        {
            var answerOption = AnswerOptionDTOMapper.DTOToAnswerOption(answerOptionDTO);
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
        public async Task<MainPageDTO> GetMainPageByID(Guid id)
        {
            var mainPage = await _mainPageRepository.GetMainPageByIDAsync(id);
            return MainPageDTOMapper.ToMainPageDTO(mainPage);
        }

        //UPDATE
        [HttpPut]
        [EndpointSummary("Summary: Updates the MainPage with the ID specified in the JSON body.")]
        public void Update(MainPageDTO mainPage)
        {
            _mainPageRepository.UpdateMainPageAsync(MainPageDTOMapper.DTOToMainPage(mainPage));
        }

        //DELETE
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the MainPage with the specified ID.")]
        public async Task<StatusCodeResult> DeleteMainPage(Guid id) //returnerer en statuscode... 
        {
            await _mainPageRepository.DeleteMainPageAsync(id);
            int statusCode = (int)HttpStatusCode.OK;
            return new StatusCodeResult(statusCode);
        }
    }
}

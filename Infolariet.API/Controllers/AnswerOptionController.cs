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
            await _answerOptionRepository.AddAnswerOptionAsync(answerOption);
            return Ok(AnswerOptionDTOMapper.ToAnswerOptionDTO(answerOption));
        }

        //READ
        [HttpGet("getallansweroptions")]
        [EndpointSummary("Summary: Returns all AnswerOptions.")]
        public async Task<IEnumerable<AnswerOptionDTO>> GetAllAnswerOptions()
        {
            var answerOptions = await _answerOptionRepository.GetAllAnswerOptionsAsync();
            return answerOptions.Select(AnswerOptionDTOMapper.ToAnswerOptionDTO);
        }

        [HttpGet("{id}")]
        [EndpointSummary("Summary: Returns the AnswerOption with the specified ID.")]
        public async Task<AnswerOptionDTO> GetAnswerOptionByID(Guid id)
        {
            var answerOption = await _answerOptionRepository.GetAnswerOptionByIDAsync(id);
            return AnswerOptionDTOMapper.ToAnswerOptionDTO(answerOption);
        }

        [HttpGet("question/{questionID}")]
        [EndpointSummary("Summary: Returns all AnswerOptions connected to the specified QuestionID.")]
        public async Task<IEnumerable<AnswerOptionDTO>> GetAnswerOptionsByQuestionID(Guid questionID)
        {
            var answerOptions = await _answerOptionRepository.GetAnswerOptionsByQuestionIDAsync(questionID);
            return answerOptions.Select(AnswerOptionDTOMapper.ToAnswerOptionDTO);
        }

        //UPDATE
        [HttpPut]
        [EndpointSummary("Summary: Updates the AnswerOption with the ID specified in the JSON body.")]
        public async Task Update(AnswerOptionDTO answerOption)
        {
            await _answerOptionRepository.UpdateAnswerOptionAsync(AnswerOptionDTOMapper.DTOToAnswerOptionUpdate(answerOption));
        }

        //DELETE
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the AnswerOption with the specified ID.")]
        public async Task<StatusCodeResult> DeleteAnswerOption(Guid id) //returnerer en statuscode... 
        {
            await _answerOptionRepository.DeleteAnswerOptionAsync(id);
            int statusCode = (int)HttpStatusCode.OK;
            return new StatusCodeResult(statusCode);
        }
    }
}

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
    public class AnswerOptionController : ControllerBase
    {
        private readonly IAnswerOptionRepository _answerOptionRepository;
        public AnswerOptionController(IAnswerOptionRepository answerOptionRepository)
        {
            _answerOptionRepository = answerOptionRepository;
        }

        //CREATE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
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
        // FIX B3 (se bugs.md): 404 i stedet for en crash (500) når ID'et ikke findes
        public async Task<ActionResult<AnswerOptionDTO>> GetAnswerOptionByID(Guid id)
        {
            var answerOption = await _answerOptionRepository.GetAnswerOptionByIDAsync(id);
            if (answerOption == null) return NotFound();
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
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPut]
        [EndpointSummary("Summary: Updates the AnswerOption with the ID specified in the JSON body.")]
        // FIX B1 (se bugs.md): før lavede DTOToAnswerOption en NY entity med et nyt ID, så intet blev gemt,
        // og metoden var 'void' uden await (fejl blev slugt og klienten fik altid 200).
        // Nu: hent den rigtige række, opdatér felterne, gem med await, og svar 204 eller 404.
        public async Task<IActionResult> Update(AnswerOptionDTO answerOptionDTO)
        {
            var answerOption = await _answerOptionRepository.GetAnswerOptionByIDAsync(answerOptionDTO.ID);
            if (answerOption == null) return NotFound();

            answerOption.Update(answerOptionDTO.AnswerOptionText, answerOptionDTO.Correct);
            answerOption.SetPictureAndCategory(answerOptionDTO.AnswerOptionFilePath, answerOptionDTO.Category);
            await _answerOptionRepository.UpdateAnswerOptionAsync(answerOption);
            return NoContent();
        }

        //DELETE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the AnswerOption with the specified ID.")]
        // FIX B3 (se bugs.md): 404 når ID'et ikke findes (før: crash på Remove(null)), ellers 204
        public async Task<IActionResult> DeleteAnswerOption(Guid id)
        {
            var answerOption = await _answerOptionRepository.GetAnswerOptionByIDAsync(id);
            if (answerOption == null) return NotFound();

            await _answerOptionRepository.DeleteAnswerOptionAsync(id);
            return NoContent();
        }
    }
}

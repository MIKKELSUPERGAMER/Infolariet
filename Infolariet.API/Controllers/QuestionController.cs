using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Infolariet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionRepository _questionRepository;
        public QuestionController(IQuestionRepository questionRepository)
        {
            _questionRepository = questionRepository;
        }

        //CREATE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPost]
        [EndpointSummary("Summary: Adds a new Question.")]
        public async Task<IActionResult> AddQuestion(QuestionDTO questionDTO)
        {
            var question = QuestionDTOMapper.DTOToQuestion(questionDTO);
            await _questionRepository.AddQuestionAsync(question);
            return Ok(QuestionDTOMapper.ToQuestionDTO(question));
        }

        //READ
        [HttpGet("getallquestions")]
        [EndpointSummary("Summary: Returns all Questions.")]
        public async Task<IEnumerable<QuestionDTO>> GetAllQuestions()
        {
            var questions = await _questionRepository.GetAllQuestionsAsync();
            return questions.Select(QuestionDTOMapper.ToQuestionDTO);
        }

        [HttpGet("{id}")]
        [EndpointSummary("Summary: Returns the Question with the specified ID.")]
        // FIX B3 (se bugs.md): 404 i stedet for en crash (500) når ID'et ikke findes
        public async Task<ActionResult<QuestionDTO>> GetQuestionByID(Guid id)
        {
            var question = await _questionRepository.GetQuestionByIDAsync(id);
            if (question == null) return NotFound();
            return QuestionDTOMapper.ToQuestionDTO(question);
        }

        [HttpGet("quiz/{quizID}")]
        [EndpointSummary("Summary: Returns all Questions connected to the specified QuizID.")]
        public async Task<IEnumerable<QuestionDTO>> GetQuestionsByQuizID(Guid quizID)
        {
            var questions = await _questionRepository.GetQuestionsByQuizIDAsync(quizID);
            return questions.Select(QuestionDTOMapper.ToQuestionDTO);
        }

        //UPDATE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPut]
        [EndpointSummary("Summary: Updates the Question with the ID specified in the JSON body.")]
        // FIX B1 (se bugs.md): før lavede DTOToQuestion en NY entity med et nyt ID, så intet blev gemt,
        // og metoden var 'void' uden await (fejl blev slugt og klienten fik altid 200).
        // Nu: hent den rigtige række, opdatér felterne, gem med await, og svar 204 eller 404.
        public async Task<IActionResult> Update(QuestionDTO questionDTO)
        {
            var question = await _questionRepository.GetQuestionByIDAsync(questionDTO.ID);
            if (question == null) return NotFound();

            // Optimistic concurrency: har en anden gemt spørgsmålet siden klienten hentede det,
            // er Version ændret, og så overskriver vi ikke deres ændring (409 Conflict)
            if (question.Version != questionDTO.Version) return Conflict();

            question.Update(questionDTO.QuestionText, questionDTO.QuestionFilePath, questionDTO.QuestionTimeSeconds, questionDTO.QuestionOrder, questionDTO.QuestionPointValue);
            question.SetQuestionType(questionDTO.QuestionType, questionDTO.SliderMax, questionDTO.SliderAnswer, questionDTO.SliderUnit);
            question.SetFact(questionDTO.QuestionFact);
            try
            {
                await _questionRepository.UpdateQuestionAsync(question);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(); // en anden gemte lige imellem vores hentning og SaveChanges
            }
            return NoContent();
        }

        //DELETE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the Question with the specified ID.")]
        // FIX B3 (se bugs.md): 404 når ID'et ikke findes (før: crash på Remove(null)), ellers 204
        public async Task<IActionResult> DeleteQuestion(Guid id)
        {
            var question = await _questionRepository.GetQuestionByIDAsync(id);
            if (question == null) return NotFound();

            await _questionRepository.DeleteQuestionAsync(id);
            return NoContent();
        }
    }
}

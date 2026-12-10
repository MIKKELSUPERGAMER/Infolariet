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
    public class QuizController : ControllerBase
    {
        private readonly IQuizRepository _quizRepository;
        public QuizController(IQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        //CREATE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPost]
        [EndpointSummary("Summary: Adds a new Quiz.")]
        public async Task<IActionResult> AddQuiz(QuizDTO quizDTO)
        {
            var quiz = QuizDTOMapper.DTOToQuiz(quizDTO);
            await _quizRepository.AddQuizAsync(quiz);
            return Ok(QuizDTOMapper.ToQuizDTO(quiz));
        }

        //READ
        [HttpGet("getallquizzes")]
        [EndpointSummary("Summary: Returns all Quizzes.")]
        public async Task<IEnumerable<QuizDTO>> GetAllQuizzes()
        {
            var quizzes = await _quizRepository.GetAllQuizzesAsync();
            return quizzes.Select(QuizDTOMapper.ToQuizDTO);
        }

        [HttpGet("{id}")]
        [EndpointSummary("Summary: Returns the Quiz with the specified ID.")]
        // FIX B3 (se bugs.md): 404 i stedet for en crash (500) når ID'et ikke findes
        public async Task<ActionResult<QuizDTO>> GetQuizByID(Guid id)
        {
            var quiz = await _quizRepository.GetQuizByIDAsync(id);
            if (quiz == null) return NotFound();
            return QuizDTOMapper.ToQuizDTO(quiz);
        }

        [HttpGet("mainpage/{mainPageID}")]
        [EndpointSummary("Summary: Returns all Quizzes connected to the specified MainPageID.")]
        public async Task<IEnumerable<QuizDTO>> GetQuizzesByMainPageID(Guid mainPageID)
        {
            var quizzes = await _quizRepository.GetQuizzesByMainPageIDAsync(mainPageID);
            return quizzes.Select(QuizDTOMapper.ToQuizDTO);
        }

        //UPDATE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpPut]
        [EndpointSummary("Summary: Updates the Quiz with the ID specified in the JSON body.")]
        // FIX B1 (se bugs.md): før lavede DTOToQuiz en NY entity med et nyt ID, så intet blev gemt,
        // og metoden var 'void' uden await (fejl blev slugt og klienten fik altid 200).
        // Nu: hent den rigtige række, opdatér felterne, gem med await, og svar 204 eller 404.
        public async Task<IActionResult> Update(QuizDTO quizDTO)
        {
            var quiz = await _quizRepository.GetQuizByIDAsync(quizDTO.ID);
            if (quiz == null) return NotFound();

            quiz.Update(quizDTO.QuizTitle, quizDTO.QuizText, quizDTO.QuizFilePath);
            await _quizRepository.UpdateQuizAsync(quiz);
            return NoContent();
        }

        //DELETE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the Quiz with the specified ID.")]
        // FIX B3 (se bugs.md): 404 når ID'et ikke findes (før: crash på Remove(null)), ellers 204
        public async Task<IActionResult> DeleteQuiz(Guid id)
        {
            var quiz = await _quizRepository.GetQuizByIDAsync(id);
            if (quiz == null) return NotFound();

            await _quizRepository.DeleteQuizAsync(id);
            return NoContent();
        }
    }
}

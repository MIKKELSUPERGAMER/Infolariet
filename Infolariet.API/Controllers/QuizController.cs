using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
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
        public async Task<QuizDTO> GetQuizByID(Guid id)
        {
            var quiz = await _quizRepository.GetQuizByIDAsync(id);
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
        [HttpPut]
        [EndpointSummary("Summary: Updates the Quiz with the ID specified in the JSON body.")]
        public async Task Update(QuizDTO quiz)
        {
            await _quizRepository.UpdateQuizAsync(QuizDTOMapper.DTOToQuizUpdate(quiz));
        }

        //DELETE
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the Quiz with the specified ID.")]
        public async Task<StatusCodeResult> DeleteQuiz(Guid id) //returnerer en statuscode... 
        {
            await _quizRepository.DeleteQuizAsync(id);
            int statusCode = (int)HttpStatusCode.OK;
            return new StatusCodeResult(statusCode);
        }
    }
}

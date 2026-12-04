using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
using Microsoft.AspNetCore.Mvc;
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
        public async Task<QuestionDTO> GetQuestionByID(Guid id)
        {
            var question = await _questionRepository.GetQuestionByIDAsync(id);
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
        [HttpPut]
        [EndpointSummary("Summary: Updates the Question with the ID specified in the JSON body.")]
        public async Task Update(QuestionDTO question)
        {
            await _questionRepository.UpdateQuestionAsync(QuestionDTOMapper.DTOToQuestionUpdate(question));
        }

        //DELETE
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the Question with the specified ID.")]
        public async Task<StatusCodeResult> DeleteQuestion(Guid id) //returnerer en statuscode... 
        {
            await _questionRepository.DeleteQuestionAsync(id);
            int statusCode = (int)HttpStatusCode.OK;
            return new StatusCodeResult(statusCode);
        }
    }
}

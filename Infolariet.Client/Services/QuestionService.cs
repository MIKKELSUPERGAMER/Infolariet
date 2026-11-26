using Infolariet.Client.IServices;
using Infolariet.Shared.DTO;
using System.Net.Http.Json;

namespace Infolariet.Client.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly HttpClient httpClient;
        private string baseAPIURL = "https://localhost:9901/";

        public QuestionService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        //CREATE
        public async Task<int> AddQuestion(QuestionDTO question)
        {
            var response = await httpClient.PostAsJsonAsync(baseAPIURL + "api/question", question);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //READ
        public async Task<List<QuestionDTO>> GetAllQuestions()
        {
            var result = await httpClient.GetFromJsonAsync<List<QuestionDTO>>(baseAPIURL + "api/question/getallquestions");
            return result ?? new List<QuestionDTO>();
        }

        public async Task<QuestionDTO> GetQuestionByID(Guid id)
        {
            var result = await httpClient.GetFromJsonAsync<QuestionDTO>(baseAPIURL + $"api/question/{id}");
            return result ?? throw new InvalidOperationException("The Question with the specified ID was not found.");
        }

        public async Task<List<QuestionDTO>> GetQuestionsByQuizID(Guid quizID)
        {
            var result = await httpClient.GetFromJsonAsync<List<QuestionDTO>>(baseAPIURL + $"api/question/quiz/{quizID}");
            return result ?? new List<QuestionDTO>();
        }

        //UPDATE
        public async Task<int> UpdateQuestion(QuestionDTO question)
        {
            var response = await httpClient.PutAsJsonAsync(baseAPIURL + "api/question", question);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //DELETE
        public async Task<int> DeleteQuestion(Guid id)
        {
            var response = await httpClient.DeleteAsync(baseAPIURL + "api/question/" + id);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }
    }
}

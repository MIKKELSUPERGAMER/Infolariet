using Infolariet.Client.IServices;
using Infolariet.Shared.DTO;
using System.Net.Http.Json;

namespace Infolariet.Client.Services
{
    public class QuizService : IQuizService
    {
        private readonly HttpClient httpClient;
        private string baseAPIURL = "https://localhost:9901/";

        public QuizService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        //CREATE
        public async Task<int> AddQuiz(QuizDTO quiz)
        {
            var response = await httpClient.PostAsJsonAsync(baseAPIURL + "api/quiz", quiz);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //READ
        public async Task<List<QuizDTO>> GetAllQuizzes()
        {
            var result = await httpClient.GetFromJsonAsync<List<QuizDTO>>(baseAPIURL + "api/quiz/getallquizzes");
            return result ?? new List<QuizDTO>();
        }

        public async Task<QuizDTO> GetQuizByID(Guid id)
        {
            var result = await httpClient.GetFromJsonAsync<QuizDTO>(baseAPIURL + $"api/quiz/{id}");
            return result ?? throw new InvalidOperationException("The Quiz with the specified ID was not found.");
        }

        public async Task<List<QuizDTO>> GetQuizzesByMainPageID(Guid mainPageID)
        {
            var result = await httpClient.GetFromJsonAsync<List<QuizDTO>>(baseAPIURL + $"api/quiz/mainpage/{mainPageID}");
            return result ?? new List<QuizDTO>();
        }

        //UPDATE
        public async Task<int> UpdateQuiz(QuizDTO quiz)
        {
            var response = await httpClient.PutAsJsonAsync(baseAPIURL + "api/quiz", quiz);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //DELETE
        public async Task<int> DeleteQuiz(Guid id)
        {
            var response = await httpClient.DeleteAsync(baseAPIURL + "api/quiz/" + id);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }
    }
}

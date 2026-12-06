using Infolariet.Client.IServices;
using Infolariet.Shared.DTO;
using System.Net.Http.Json;

namespace Infolariet.Client.Services
{
    public class QuizService : IQuizService
    {
        private readonly HttpClient httpClient;
        // FIX B7 (se bugs.md): API-adressen stod hårdkodet her. Nu er den HttpClient.BaseAddress,
        // som sættes ét sted (Program.cs + wwwroot/appsettings.json), så URL'erne herunder er relative.

        public QuizService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        //CREATE
        public async Task<int> AddQuiz(QuizDTO quiz)
        {
            var response = await httpClient.PostAsJsonAsync("api/quiz", quiz);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //READ
        public async Task<List<QuizDTO>> GetAllQuizzes()
        {
            var result = await httpClient.GetFromJsonAsync<List<QuizDTO>>("api/quiz/getallquizzes");
            return result ?? new List<QuizDTO>();
        }

        public async Task<QuizDTO> GetQuizByID(Guid id)
        {
            var result = await httpClient.GetFromJsonAsync<QuizDTO>($"api/quiz/{id}");
            return result ?? throw new InvalidOperationException("The Quiz with the specified ID was not found.");
        }

        public async Task<List<QuizDTO>> GetQuizzesByMainPageID(Guid mainPageID)
        {
            var result = await httpClient.GetFromJsonAsync<List<QuizDTO>>($"api/quiz/mainpage/{mainPageID}");
            return result ?? new List<QuizDTO>();
        }

        //UPDATE
        public async Task<int> UpdateQuiz(QuizDTO quiz)
        {
            var response = await httpClient.PutAsJsonAsync("api/quiz", quiz);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //DELETE
        public async Task<int> DeleteQuiz(Guid id)
        {
            var response = await httpClient.DeleteAsync("api/quiz/" + id);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }
    }
}

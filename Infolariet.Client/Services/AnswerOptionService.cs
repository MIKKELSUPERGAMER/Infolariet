using Infolariet.Client.IServices;
using Infolariet.Shared.DTO;
using System.Net.Http.Json;

namespace Infolariet.Client.Services
{
    public class AnswerOptionService : IAnswerOptionService
    {
        private readonly HttpClient httpClient;
        // FIX B7 (se bugs.md): API-adressen stod hårdkodet her. Nu er den HttpClient.BaseAddress,
        // som sættes ét sted (Program.cs + wwwroot/appsettings.json), så URL'erne herunder er relative.

        public AnswerOptionService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        //CREATE
        public async Task<int> AddAnswerOption(AnswerOptionDTO answerOption)
        {
            var response = await httpClient.PostAsJsonAsync("api/answeroption", answerOption);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //READ
        public async Task<List<AnswerOptionDTO>> GetAllAnswerOptions()
        {
            var result = await httpClient.GetFromJsonAsync<List<AnswerOptionDTO>>("api/answeroption/getallansweroptions");
            return result ?? new List<AnswerOptionDTO>();
        }

        public async Task<AnswerOptionDTO> GetAnswerOptionByID(Guid id)
        {
            var result = await httpClient.GetFromJsonAsync<AnswerOptionDTO>($"api/answeroption/{id}");
            return result ?? throw new InvalidOperationException("The AnswerOption with the specified ID was not found.");
        }

        public async Task<List<AnswerOptionDTO>> GetAnswerOptionsByQuestionID(Guid questionID)
        {
            var result = await httpClient.GetFromJsonAsync<List<AnswerOptionDTO>>($"api/answeroption/question/{questionID}");
            return result ?? new List<AnswerOptionDTO>();
        }

        //UPDATE
        public async Task<int> UpdateAnswerOption(AnswerOptionDTO answerOption)
        {
            var response = await httpClient.PutAsJsonAsync("api/answeroption", answerOption);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //DELETE
        public async Task<int> DeleteAnswerOption(Guid id)
        {
            var response = await httpClient.DeleteAsync("api/answeroption/" + id);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }
    }
}

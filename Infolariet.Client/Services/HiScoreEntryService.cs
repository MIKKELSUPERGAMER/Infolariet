using Infolariet.Client.IServices;
using Infolariet.Shared.DTO;
using System.Net.Http.Json;

namespace Infolariet.Client.Services
{
    public class HiScoreEntryService : IHiScoreEntryService
    {
        private readonly HttpClient httpClient;
        // FIX B7 (se bugs.md): API-adressen stod hårdkodet her. Nu er den HttpClient.BaseAddress,
        // som sættes ét sted (Program.cs + wwwroot/appsettings.json), så URL'erne herunder er relative.

        public HiScoreEntryService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        //CREATE
        public async Task<int> AddHiScoreEntry(HiScoreEntryDTO hiScoreEntry)
        {
            var response = await httpClient.PostAsJsonAsync("api/hiscoreentry", hiScoreEntry);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //READ
        public async Task<List<HiScoreEntryDTO>> GetAllHiScoreEntries()
        {
            var result = await httpClient.GetFromJsonAsync<List<HiScoreEntryDTO>>("api/hiscoreentry/getallhiscoreentries");
            return result ?? new List<HiScoreEntryDTO>();
        }

        public async Task<HiScoreEntryDTO> GetHiScoreEntryByID(Guid id)
        {
            var result = await httpClient.GetFromJsonAsync<HiScoreEntryDTO>($"api/hiscoreentry/{id}");
            return result ?? throw new InvalidOperationException("The HiScoreEntry with the specified ID was not found.");
        }

        public async Task<List<HiScoreEntryDTO>> GetHiScoreEntriesByQuizID(Guid quizID)
        {
            var result = await httpClient.GetFromJsonAsync<List<HiScoreEntryDTO>>($"api/hiscoreentry/quiz/{quizID}");
            return result ?? new List<HiScoreEntryDTO>();
        }

        //UPDATE
        public async Task<int> UpdateHiScoreEntry(HiScoreEntryDTO hiScoreEntry)
        {
            var response = await httpClient.PutAsJsonAsync("api/hiscoreentry", hiScoreEntry);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //DELETE
        public async Task<int> DeleteHiScoreEntry(Guid id)
        {
            var response = await httpClient.DeleteAsync("api/hiscoreentry/" + id);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }
    }
}

using Infolariet.Client.IServices;
using Infolariet.Shared.DTO;
using System.Net.Http.Json;

namespace Infolariet.Client.Services
{
    public class HiScoreEntryService : IHiScoreEntryService
    {
        private readonly HttpClient httpClient;
        private string baseAPIURL = "https://localhost:9901/";

        public HiScoreEntryService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        //CREATE
        public async Task<int> AddHiScoreEntry(HiScoreEntryDTO hiScoreEntry)
        {
            var response = await httpClient.PostAsJsonAsync(baseAPIURL + "api/hiscoreentry", hiScoreEntry);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //READ
        public async Task<List<HiScoreEntryDTO>> GetAllHiScoreEntries()
        {
            var result = await httpClient.GetFromJsonAsync<List<HiScoreEntryDTO>>(baseAPIURL + "api/hiscoreentry/getallhiscoreentries");
            return result ?? new List<HiScoreEntryDTO>();
        }

        public async Task<HiScoreEntryDTO> GetHiScoreEntryByID(Guid id)
        {
            var result = await httpClient.GetFromJsonAsync<HiScoreEntryDTO>(baseAPIURL + $"api/hiscoreentry/{id}");
            return result ?? throw new InvalidOperationException("The HiScoreEntry with the specified ID was not found.");
        }

        public async Task<List<HiScoreEntryDTO>> GetHiScoreEntriesByQuizID(Guid quizID)
        {
            var result = await httpClient.GetFromJsonAsync<List<HiScoreEntryDTO>>(baseAPIURL + $"api/hiscoreentry/quiz/{quizID}");
            return result ?? new List<HiScoreEntryDTO>();
        }

        //UPDATE
        public async Task<int> UpdateHiScoreEntry(HiScoreEntryDTO hiScoreEntry)
        {
            var response = await httpClient.PutAsJsonAsync(baseAPIURL + "api/hiscoreentry", hiScoreEntry);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //DELETE
        public async Task<int> DeleteHiScoreEntry(Guid id)
        {
            var response = await httpClient.DeleteAsync(baseAPIURL + "api/hiscoreentry/" + id);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }
    }
}

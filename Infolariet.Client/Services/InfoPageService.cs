using Infolariet.Client.IServices;
using Infolariet.Shared.DTO;
using System.Net.Http.Json;

namespace Infolariet.Client.Services
{
    public class InfoPageService : IInfoPageService
    {
        private readonly HttpClient httpClient;
        // FIX B7 (se bugs.md): API-adressen stod hårdkodet her. Nu er den HttpClient.BaseAddress,
        // som sættes ét sted (Program.cs + wwwroot/appsettings.json), så URL'erne herunder er relative.

        public InfoPageService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        //CREATE
        public async Task<int> AddInfoPage(InfoPageDTO infoPage)
        {
            var response = await httpClient.PostAsJsonAsync("api/infopage", infoPage);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //READ
        public async Task<List<InfoPageDTO>> GetAllInfoPages()
        {
            var result = await httpClient.GetFromJsonAsync<List<InfoPageDTO>>("api/infopage/getallinfopages");
            return result ?? new List<InfoPageDTO>();
        }

        public async Task<InfoPageDTO> GetInfoPageByID(Guid id)
        {
            var result = await httpClient.GetFromJsonAsync<InfoPageDTO>($"api/infopage/{id}");
            return result ?? throw new InvalidOperationException("The InfoPage with the specified ID was not found.");
        }

        public async Task<List<InfoPageDTO>> GetInfoPagesByMainPageID(Guid mainPageID)
        {
            var result = await httpClient.GetFromJsonAsync<List<InfoPageDTO>>($"api/infopage/mainpage/{mainPageID}");
            return result ?? new List<InfoPageDTO>();
        }

        //UPDATE
        public async Task<int> UpdateInfoPage(InfoPageDTO infoPage)
        {
            var response = await httpClient.PutAsJsonAsync("api/infopage", infoPage);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //DELETE
        public async Task<int> DeleteInfoPage(Guid id)
        {
            var response = await httpClient.DeleteAsync("api/infopage/" + id);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }
    }
}

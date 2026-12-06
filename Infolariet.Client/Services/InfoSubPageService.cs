using Infolariet.Client.IServices;
using Infolariet.Shared.DTO;
using System.Net.Http.Json;

namespace Infolariet.Client.Services
{
    public class InfoSubPageService : IInfoSubPageService
    {
        private readonly HttpClient httpClient;
        // FIX B7 (se bugs.md): API-adressen stod hårdkodet her. Nu er den HttpClient.BaseAddress,
        // som sættes ét sted (Program.cs + wwwroot/appsettings.json), så URL'erne herunder er relative.

        public InfoSubPageService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        //CREATE
        public async Task<int> AddInfoSubPage(InfoSubPageDTO infoSubPage)
        {
            var response = await httpClient.PostAsJsonAsync("api/infosubpage", infoSubPage);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //READ
        public async Task<List<InfoSubPageDTO>> GetAllInfoSubPages()
        {
            var result = await httpClient.GetFromJsonAsync<List<InfoSubPageDTO>>("api/infosubpage/getallinfosubpages");
            return result ?? new List<InfoSubPageDTO>();
        }

        public async Task<InfoSubPageDTO> GetInfoSubPageByID(Guid id)
        {
            var result = await httpClient.GetFromJsonAsync<InfoSubPageDTO>($"api/infosubpage/{id}");
            return result ?? throw new InvalidOperationException("The InfoSubPage with the specified ID was not found.");
        }

        public async Task<List<InfoSubPageDTO>> GetInfoSubPagesByInfoPageID(Guid infoPageID)
        {
            var result = await httpClient.GetFromJsonAsync<List<InfoSubPageDTO>>($"api/infosubpage/infopage/{infoPageID}");
            return result ?? new List<InfoSubPageDTO>();
        }

        //UPDATE
        public async Task<int> UpdateInfoSubPage(InfoSubPageDTO infoSubPage)
        {
            var response = await httpClient.PutAsJsonAsync("api/infosubpage", infoSubPage);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //DELETE
        public async Task<int> DeleteInfoSubPage(Guid id)
        {
            var response = await httpClient.DeleteAsync("api/infosubpage/" + id);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }
    }
}

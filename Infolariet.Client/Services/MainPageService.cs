using Infolariet.Client.IServices;
using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System.Net.Http.Json;

namespace Infolariet.Client.Services
{
    public class MainPageService : IMainPageService
    {
        private readonly HttpClient httpClient;
        // FIX B7 (se bugs.md): API-adressen stod hårdkodet her. Nu er den HttpClient.BaseAddress,
        // som sættes ét sted (Program.cs + wwwroot/appsettings.json), så URL'erne herunder er relative.

        public MainPageService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        //CREATE
        public async Task<int> AddMainPage(MainPageDTO mainPage)
        {
            var response = await httpClient.PostAsJsonAsync("api/mainpage", mainPage);
            var responseStatusCode = response.StatusCode; //omdanner response til en statuscode e.g. 200 forhåbenligt!
            return (int)responseStatusCode; //disse statuskoder kan vi så bruge til at informere brugeren om hvad der er fundet sted igennem APIen
        }

        //READ
        public async Task<List<MainPageDTO>> GetAllMainPages()
        {
            var result = await httpClient.GetFromJsonAsync<List<MainPageDTO>>("api/mainpage/getallmainpages");
            return result ?? new List<MainPageDTO>();
        }

        public async Task<MainPageDTO> GetMainPageByID(Guid id)
        {
            var result = await httpClient.GetFromJsonAsync<MainPageDTO>($"api/mainpage/{id}");
            return result ?? throw new InvalidOperationException("The MainPage with the specified ID was not found.");
        }

        //UPDATE
        public async Task<int> UpdateMainPage(MainPageDTO mainPage)
        {
            var response = await httpClient.PutAsJsonAsync("api/mainpage", mainPage);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }

        //DELETE
        public async Task<int> DeleteMainPage(Guid id)
        {
            var response = await httpClient.DeleteAsync("api/mainpage/" + id);
            var responseStatusCode = response.StatusCode;
            return (int)responseStatusCode;
        }
    }
}

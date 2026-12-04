using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Infolariet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HiScoreEntryController : ControllerBase
    {
        private readonly IHiScoreEntryRepository _hiScoreEntryRepository;
        public HiScoreEntryController(IHiScoreEntryRepository hiScoreEntryRepository)
        {
            _hiScoreEntryRepository = hiScoreEntryRepository;
        }
        
        //CREATE
        [HttpPost]
        [EndpointSummary("Summary: Adds a new HiScoreEntry.")]
        public async Task<IActionResult> AddHiScoreEntry(HiScoreEntryDTO hiScoreEntryDTO)
        {
            var hiScoreEntry = HiScoreEntryDTOMapper.DTOToHiScoreEntry(hiScoreEntryDTO);
            await _hiScoreEntryRepository.AddHiScoreEntryAsync(hiScoreEntry);
            return Ok(HiScoreEntryDTOMapper.ToHiScoreEntryDTO(hiScoreEntry));
        }

        //READ
        [HttpGet("getallhiscoreentries")]
        [EndpointSummary("Summary: Returns all HiScoreEntries.")]
        public async Task<IEnumerable<HiScoreEntryDTO>> GetAllHiScoreEntries()
        {
            var hiScoreEntries = await _hiScoreEntryRepository.GetAllHiScoreEntriesAsync();
            return hiScoreEntries.Select(HiScoreEntryDTOMapper.ToHiScoreEntryDTO);
        }

        [HttpGet("{id}")]
        [EndpointSummary("Summary: Returns the HiScoreEntry with the specified ID.")]
        public async Task<HiScoreEntryDTO> GetHiScoreEntryByID(Guid id)
        {
            var hiScoreEntry = await _hiScoreEntryRepository.GetHiScoreEntryByIDAsync(id);
            return HiScoreEntryDTOMapper.ToHiScoreEntryDTO(hiScoreEntry);
        }

        [HttpGet("quiz/{quizID}")]
        [EndpointSummary("Summary: Returns all HiScoreEntries connected to the specified QuizID.")]
        public async Task<IEnumerable<HiScoreEntryDTO>> GetHiScoreEntriesByQuizID(Guid quizID)
        {
            var hiScoreEntries = await _hiScoreEntryRepository.GetHiScoreEntriesByQuizIDAsync(quizID);
            return hiScoreEntries.Select(HiScoreEntryDTOMapper.ToHiScoreEntryDTO);
        }

        //UPDATE
        /*[HttpPut] MAN SKAL UMIDDELBART IKKE KUNNE OPDATERE EN HIGHSCORE ENTRY!
        [EndpointSummary("Summary: Updates the HiScoreEntry with the ID specified in the JSON body.")]
        public async Task Update(HiScoreEntryDTO hiScoreEntry)
        {
            await _hiScoreEntryRepository.UpdateHiScoreEntryAsync(HiScoreEntryDTOMapper.DTOToHiScoreEntryUpdate(hiScoreEntry));
        }*/

        //DELETE
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the HiScoreEntry with the specified ID.")]
        public async Task<StatusCodeResult> DeleteHiScoreEntry(Guid id) //returnerer en statuscode... 
        {
            await _hiScoreEntryRepository.DeleteHiScoreEntryAsync(id);
            int statusCode = (int)HttpStatusCode.OK;
            return new StatusCodeResult(statusCode);
        }
    }
}

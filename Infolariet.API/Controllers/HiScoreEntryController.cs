using Infolariet.Infrastructure.IRepository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
using Microsoft.AspNetCore.Authorization;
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
        // JWT (se bugs.md B6): ingen [Authorize] her, børnene gemmer deres highscore uden login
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
        // FIX B3 (se bugs.md): 404 i stedet for en crash (500) når ID'et ikke findes
        public async Task<ActionResult<HiScoreEntryDTO>> GetHiScoreEntryByID(Guid id)
        {
            var hiScoreEntry = await _hiScoreEntryRepository.GetHiScoreEntryByIDAsync(id);
            if (hiScoreEntry == null) return NotFound();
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
        // FIX B1 (se bugs.md): PUT for highscores er bevidst slået fra af Mikkel (man skal ikke kunne ændre en score).
        // Skal den bruges igen, så gør som de andre controllere: hent rækken, kald hiScoreEntry.Update(...), await, NoContent().
        /*[HttpPut] MAN SKAL UMIDDELBART IKKE KUNNE OPDATERE EN HIGHSCORE ENTRY!
        [EndpointSummary("Summary: Updates the HiScoreEntry with the ID specified in the JSON body.")]
        public async Task Update(HiScoreEntryDTO hiScoreEntry)
        {
            await _hiScoreEntryRepository.UpdateHiScoreEntryAsync(HiScoreEntryDTOMapper.DTOToHiScoreEntryUpdate(hiScoreEntry));
        }*/

        //DELETE
        [Authorize] // JWT (se bugs.md B6): kun en logget-ind admin må ændre data
        [HttpDelete("{id}")]
        [EndpointSummary("Summary: Deletes the HiScoreEntry with the specified ID.")]
        // FIX B3 (se bugs.md): 404 når ID'et ikke findes (før: crash på Remove(null)), ellers 204
        public async Task<IActionResult> DeleteHiScoreEntry(Guid id)
        {
            var hiScoreEntry = await _hiScoreEntryRepository.GetHiScoreEntryByIDAsync(id);
            if (hiScoreEntry == null) return NotFound();

            await _hiScoreEntryRepository.DeleteHiScoreEntryAsync(id);
            return NoContent();
        }
    }
}

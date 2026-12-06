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
        [HttpPut]
        [EndpointSummary("Summary: Updates the HiScoreEntry with the ID specified in the JSON body.")]
        // FIX B1 (se bugs.md): før lavede DTOToHiScoreEntry en NY entity med et nyt ID, så intet blev gemt,
        // og metoden var 'void' uden await (fejl blev slugt og klienten fik altid 200).
        // Nu: hent den rigtige række, opdatér felterne, gem med await, og svar 204 eller 404.
        public async Task<IActionResult> Update(HiScoreEntryDTO hiScoreEntryDTO)
        {
            var hiScoreEntry = await _hiScoreEntryRepository.GetHiScoreEntryByIDAsync(hiScoreEntryDTO.ID);
            if (hiScoreEntry == null) return NotFound();

            hiScoreEntry.Update(hiScoreEntryDTO.Name, hiScoreEntryDTO.AvatarFilePath, hiScoreEntryDTO.Score);
            await _hiScoreEntryRepository.UpdateHiScoreEntryAsync(hiScoreEntry);
            return NoContent();
        }

        //DELETE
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

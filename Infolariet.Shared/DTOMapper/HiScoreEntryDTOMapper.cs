using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTOMapper
{
    public class HiScoreEntryDTOMapper
    {
        public static HiScoreEntryDTO ToHiScoreEntryDTO(HiScoreEntry hiScoreEntry)
        {
            return new HiScoreEntryDTO(
                hiScoreEntry.ID,
                hiScoreEntry.Name,
                hiScoreEntry.AvatarFilePath,
                hiScoreEntry.Score,
                hiScoreEntry.QuizID
            );
        }

        public static HiScoreEntry DTOToHiScoreEntry(HiScoreEntryDTO hiScoreEntryDTO)
        {
            return HiScoreEntry.Create(
                hiScoreEntryDTO.Name,
                hiScoreEntryDTO.AvatarFilePath,
                hiScoreEntryDTO.Score,
                hiScoreEntryDTO.QuizID
                );
        }
    }
}

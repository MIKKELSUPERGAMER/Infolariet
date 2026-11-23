using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record HiScoreEntryDTO(
        Guid ID,
        string Name,
        string AvatarFilePath,
        int Score,
        Guid QuizID
        );
}

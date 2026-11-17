using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record MainPageDTO(
        Guid ID,
        List<InfoPage> InfoPages,
        List<Quiz> Quizzes
    );
}

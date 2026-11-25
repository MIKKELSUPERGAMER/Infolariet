using Infolariet.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Infolariet.Shared.DTO
{
    public record MainPageDTO(
        Guid ID,
        string MainPageTitle,
        string MainPageText,
        string MainPageFilePath,
        Color MainPageColor,
        List<InfoPage> InfoPages,
        List<Quiz> Quizzes
    );
}

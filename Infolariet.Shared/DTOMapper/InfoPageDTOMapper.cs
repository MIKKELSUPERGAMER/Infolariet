using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTOMapper
{
    public class InfoPageDTOMapper
    {
        public static InfoPageDTO ToInfoPageDTO(InfoPage infoPage)
        {
            return new InfoPageDTO(
                infoPage.ID,
                infoPage.InfoPageTitle,
                infoPage.InfoPageText,
                infoPage.InfoPageFilePath,
                infoPage.MainPageID,
                // FIX B5 (se bugs.md): børnene mappes til DTO'er
                infoPage.InfoSubPages.Select(InfoSubPageDTOMapper.ToInfoSubPageDTO).ToList()
            );
        }

        public static InfoPage DTOToInfoPage(InfoPageDTO infoPageDTO)
        {
            // FIX B2 (se bugs.md): Create(...) tager ikke alle felter, så Update(...) sætter resten.
            // Før blev fx farve, billede, tid og point smidt væk ved POST.
            InfoPage infoPage = InfoPage.Create(infoPageDTO.InfoPageTitle, infoPageDTO.InfoPageText, infoPageDTO.MainPageID);
            infoPage.Update(infoPageDTO.InfoPageTitle, infoPageDTO.InfoPageText, infoPageDTO.InfoPageFilePath);
            return infoPage;
        }
    }
}

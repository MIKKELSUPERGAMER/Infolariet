using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTOMapper
{
    public class InfoSubPageDTOMapper
    {
        public static InfoSubPageDTO ToInfoSubPageDTO(InfoSubPage infoSubPage)
        {
            return new InfoSubPageDTO(
                infoSubPage.ID,
                infoSubPage.InfoSubPageTitle,
                infoSubPage.InfoSubPageText,
                infoSubPage.InfoSubPageFilePath,
                infoSubPage.InfoPageID
            );
        }

        public static InfoSubPage DTOToInfoSubPage(InfoSubPageDTO infoSubPageDTO)
        {
            // FIX B2 (se bugs.md): Create(...) tager ikke alle felter, så Update(...) sætter resten.
            // Før blev fx farve, billede, tid og point smidt væk ved POST.
            InfoSubPage infoSubPage = InfoSubPage.Create(infoSubPageDTO.InfoSubPageTitle, infoSubPageDTO.InfoSubPageText, infoSubPageDTO.InfoPageID);
            infoSubPage.Update(infoSubPageDTO.InfoSubPageTitle, infoSubPageDTO.InfoSubPageText, infoSubPageDTO.InfoSubPageFilePath);
            return infoSubPage;
        }

        // FIX B1 (se bugs.md, merge med Mikkels PUT-fix): DTOToInfoSubPageUpdate(...) er fjernet.
        // Den lavede et nyt InfoSubPage-objekt med det gamle ID, men smed fx farve/billedsti væk.
        // PUT bruger nu InfoSubPage.Update(...) på rækken fra databasen (se InfoSubPageController.Update).
    }
}
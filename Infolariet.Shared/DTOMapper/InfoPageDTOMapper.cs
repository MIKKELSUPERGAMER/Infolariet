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
                infoPage.InfoSubPages
            );
        }

        public static InfoPage DTOToInfoPage(InfoPageDTO infoPageDTO)
        {
            return InfoPage.Create(
                infoPageDTO.InfoPageTitle,
                infoPageDTO.InfoPageText,
                infoPageDTO.MainPageID
                );
        }

        public static InfoPage DTOToInfoPageUpdate(InfoPageDTO infoPageDTO)
        {
            return InfoPage.UpdateInfoPage(
                infoPageDTO.ID,
                infoPageDTO.InfoPageTitle,
                infoPageDTO.InfoPageText,
                infoPageDTO.InfoPageFilePath,
                infoPageDTO.MainPageID
                );
        }
    }
}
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
            return InfoSubPage.Create(
                infoSubPageDTO.InfoSubPageTitle,
                infoSubPageDTO.InfoSubPageText,
                infoSubPageDTO.InfoPageID
                );
        }

        public static InfoSubPage DTOToInfoSubPageUpdate(InfoSubPageDTO infoSubPageDTO)
        {
            return InfoSubPage.UpdateInfoSubPage(
                infoSubPageDTO.ID,
                infoSubPageDTO.InfoSubPageTitle,
                infoSubPageDTO.InfoSubPageText,
                infoSubPageDTO.InfoSubPageFilePath,
                infoSubPageDTO.InfoPageID
                );
        }
    }
}
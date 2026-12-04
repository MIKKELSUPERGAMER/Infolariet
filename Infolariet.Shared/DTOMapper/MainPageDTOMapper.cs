using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTOMapper
{
    public class MainPageDTOMapper
    {
        public static MainPageDTO ToMainPageDTO(MainPage mainPage)
        {
            return new MainPageDTO(
                mainPage.ID,
                mainPage.MainPageTitle,
                mainPage.MainPageText,
                mainPage.MainPageFilePath,
                mainPage.MainPageColor,
                mainPage.InfoPages,
                mainPage.Quizzes
            );
        }

        public static MainPage DTOToMainPage(MainPageDTO mainPageDTO)
        {
            return MainPage.Create(
                mainPageDTO.MainPageTitle,
                mainPageDTO.MainPageText
                );
        }

        public static MainPage DTOToMainPageUpdate(MainPageDTO mainPageDTO)
        {
            return MainPage.UpdateMainPage(
                mainPageDTO.ID,
                mainPageDTO.MainPageTitle,
                mainPageDTO.MainPageText,
                mainPageDTO.MainPageFilePath,
                mainPageDTO.MainPageColor
                );
        }
    }
}
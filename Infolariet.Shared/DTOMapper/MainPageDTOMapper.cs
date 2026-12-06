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
                // FIX B5 (se bugs.md): børnene mappes til DTO'er
                mainPage.InfoPages.Select(InfoPageDTOMapper.ToInfoPageDTO).ToList(),
                mainPage.Quizzes.Select(QuizDTOMapper.ToQuizDTO).ToList()
            );
        }

        public static MainPage DTOToMainPage(MainPageDTO mainPageDTO)
        {
            // FIX B2 (se bugs.md): Create(...) tager ikke alle felter, så Update(...) sætter resten.
            // Før blev fx farve, billede, tid og point smidt væk ved POST.
            MainPage mainPage = MainPage.Create(mainPageDTO.MainPageTitle, mainPageDTO.MainPageText);
            mainPage.Update(mainPageDTO.MainPageTitle, mainPageDTO.MainPageText, mainPageDTO.MainPageFilePath, mainPageDTO.MainPageColor);
            return mainPage;
        }

        // FIX B1 (se bugs.md, merge med Mikkels PUT-fix): DTOToMainPageUpdate(...) er fjernet.
        // Den lavede et nyt MainPage-objekt med det gamle ID, men smed fx farve/billedsti væk.
        // PUT bruger nu MainPage.Update(...) på rækken fra databasen (se MainPageController.Update).
    }
}
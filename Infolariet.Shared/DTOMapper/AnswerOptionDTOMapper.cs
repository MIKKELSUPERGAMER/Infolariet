using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTOMapper
{
    public class AnswerOptionDTOMapper
    {
        public static AnswerOptionDTO ToAnswerOptionDTO(AnswerOption answerOption)
        {
            return new AnswerOptionDTO(
                answerOption.ID,
                answerOption.AnswerOptionText,
                answerOption.Correct,
                answerOption.QuestionID,
                answerOption.AnswerOptionFilePath,
                answerOption.Category
            );
        }

        public static AnswerOption DTOToAnswerOption(AnswerOptionDTO answerOptionDTO)
        {
            AnswerOption answerOption = AnswerOption.Create(
                answerOptionDTO.AnswerOptionText,
                answerOptionDTO.Correct,
                answerOptionDTO.QuestionID
                );
            answerOption.SetPictureAndCategory(answerOptionDTO.AnswerOptionFilePath, answerOptionDTO.Category);
            return answerOption;
        }

        // FIX B1 (se bugs.md, merge med Mikkels PUT-fix): DTOToAnswerOptionUpdate(...) er fjernet.
        // Den lavede et nyt AnswerOption-objekt med det gamle ID, men smed fx farve/billedsti væk.
        // PUT bruger nu AnswerOption.Update(...) på rækken fra databasen (se AnswerOptionController.Update).
    }
}
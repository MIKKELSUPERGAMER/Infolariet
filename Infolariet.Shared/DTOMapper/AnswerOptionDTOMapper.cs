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
                answerOption.QuestionID
            );
        }

        public static AnswerOption DTOToAnswerOption(AnswerOptionDTO answerOptionDTO)
        {
            return AnswerOption.Create(
                answerOptionDTO.AnswerOptionText,
                answerOptionDTO.Correct,
                answerOptionDTO.QuestionID
                );
        }

        public static AnswerOption DTOToAnswerOptionUpdate(AnswerOptionDTO answerOptionDTO)
        {
            return AnswerOption.UpdateAnswerOption(
                answerOptionDTO.ID,
                answerOptionDTO.AnswerOptionText,
                answerOptionDTO.Correct,
                answerOptionDTO.QuestionID
                );
        }
    }
}
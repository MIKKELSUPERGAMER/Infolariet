using Infolariet.Shared.DTO;

namespace Infolariet.Client.IServices
{
    public interface IAnswerOptionService
    {
        Task<List<AnswerOptionDTO>> GetAllAnswerOptions();
        Task<AnswerOptionDTO> GetAnswerOptionByID(Guid id);
        Task<List<AnswerOptionDTO>> GetAnswerOptionsByQuestionID(Guid questionID);
        Task<int> AddAnswerOption(AnswerOptionDTO answerOption);
        Task<int> UpdateAnswerOption(AnswerOptionDTO answerOption);
        Task<int> DeleteAnswerOption(Guid id);
    }
}

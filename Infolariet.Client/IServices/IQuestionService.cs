using Infolariet.Shared.DTO;

namespace Infolariet.Client.IServices
{
    public interface IQuestionService
    {
        Task<List<QuestionDTO>> GetAllQuestions();
        Task<QuestionDTO> GetQuestionByID(Guid id);
        Task<List<QuestionDTO>> GetQuestionsByQuizID(Guid quizID);
        Task<int> AddQuestion(QuestionDTO question);
        Task<int> UpdateQuestion(QuestionDTO question);
        Task<int> DeleteQuestion(Guid id);
    }
}

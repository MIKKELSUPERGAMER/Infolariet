using Infolariet.Shared.DTO;

namespace Infolariet.Client.IServices
{
    public interface IQuizService
    {
        Task<List<QuizDTO>> GetAllQuizzes();
        Task<QuizDTO> GetQuizByID(Guid id);
        Task<int> AddQuiz(QuizDTO quiz);
        Task<int> UpdateQuiz(QuizDTO quiz);
        Task<int> DeleteQuiz(Guid id);
    }
}

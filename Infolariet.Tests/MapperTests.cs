using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;

namespace Infolariet.Tests;

// Tester at mapperne flytter alle felter mellem entity og DTO (bugs.md B2 og B5).
public class MapperTests
{
    [Fact]
    public void DTOToMainPage_KeepsColorAndImage()
    {
        var dto = new MainPageDTO(Guid.Empty, "Havet", "Tekst", "images/hav.jpg", "blue", new(), new());

        MainPage mainPage = MainPageDTOMapper.DTOToMainPage(dto);

        Assert.Equal("Havet", mainPage.MainPageTitle);
        Assert.Equal("blue", mainPage.MainPageColor);
        Assert.Equal("images/hav.jpg", mainPage.MainPageFilePath);
    }

    [Fact]
    public void DTOToQuestion_KeepsTimeAndPoints()
    {
        Guid quizID = Guid.NewGuid();
        var dto = new QuestionDTO(Guid.Empty, "Spørgsmål", "images/q.jpg", 45, 3, 250, quizID, new());

        Question question = QuestionDTOMapper.DTOToQuestion(dto);

        Assert.Equal(45, question.QuestionTimeSeconds);
        Assert.Equal(250, question.QuestionPointValue);
        Assert.Equal(3, question.QuestionOrder);
        Assert.Equal(quizID, question.QuizID);
    }

    [Fact]
    public void ToMainPageDTO_MapsChildPagesAndQuizzes()
    {
        MainPage mainPage = MainPage.Create("Skoven", "Velkommen");
        mainPage.InfoPages.Add(InfoPage.Create("Ræven", "Om ræven", mainPage.ID));
        mainPage.Quizzes.Add(Quiz.Create("Skovquiz", "Test dig selv", mainPage.ID));

        MainPageDTO dto = MainPageDTOMapper.ToMainPageDTO(mainPage);

        Assert.Equal(mainPage.ID, dto.ID);
        Assert.Equal("Ræven", Assert.Single(dto.InfoPages).InfoPageTitle);
        Assert.Equal("Skovquiz", Assert.Single(dto.Quizzes).QuizTitle);
    }

    [Fact]
    public void ToQuestionDTO_MapsAnswerOptions()
    {
        Question question = Question.Create("Hvad spiser en ræv?", 1, Guid.NewGuid());
        question.AnswerOptions.Add(AnswerOption.Create("Mus", true, question.ID));
        question.AnswerOptions.Add(AnswerOption.Create("Græs", false, question.ID));

        QuestionDTO dto = QuestionDTOMapper.ToQuestionDTO(question);

        Assert.Equal(2, dto.AnswerOptions.Count);
        Assert.Single(dto.AnswerOptions, a => a.Correct && a.AnswerOptionText == "Mus");
    }
}

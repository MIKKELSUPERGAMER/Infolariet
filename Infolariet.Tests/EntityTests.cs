using Infolariet.Domain.Entity;

namespace Infolariet.Tests;

// Tester reglerne i Domain-klasserne (Create giver standardværdier, Update ændrer felterne).
public class EntityTests
{
    [Fact]
    public void MainPage_Create_SetsDefaultColorAndImage()
    {
        MainPage mainPage = MainPage.Create("Skoven", "Velkommen");

        Assert.NotEqual(Guid.Empty, mainPage.ID);
        Assert.Equal("Skoven", mainPage.MainPageTitle);
        Assert.Equal("forestgreen", mainPage.MainPageColor);
        Assert.Equal("images/jotchua.jpg", mainPage.MainPageFilePath);
    }

    [Fact]
    public void MainPage_Update_ChangesFieldsAndKeepsID()
    {
        MainPage mainPage = MainPage.Create("Skoven", "Velkommen");
        Guid idBefore = mainPage.ID;

        mainPage.Update("Havet", "Ny tekst", "images/hav.jpg", "blue");

        Assert.Equal(idBefore, mainPage.ID);
        Assert.Equal("Havet", mainPage.MainPageTitle);
        Assert.Equal("Ny tekst", mainPage.MainPageText);
        Assert.Equal("images/hav.jpg", mainPage.MainPageFilePath);
        Assert.Equal("blue", mainPage.MainPageColor);
    }

    [Fact]
    public void MainPage_Update_EmptyColorAndImage_KeepsOldValues()
    {
        MainPage mainPage = MainPage.Create("Skoven", "Velkommen");

        mainPage.Update("Skoven", "Velkommen", "", "");

        Assert.Equal("forestgreen", mainPage.MainPageColor);
        Assert.Equal("images/jotchua.jpg", mainPage.MainPageFilePath);
    }

    [Fact]
    public void Question_Create_SetsDefaultTimeAndPoints()
    {
        Question question = Question.Create("Hvad spiser en ræv?", 1, Guid.NewGuid());

        Assert.Equal(30, question.QuestionTimeSeconds);
        Assert.Equal(100, question.QuestionPointValue);
        Assert.Equal(1, question.QuestionOrder);
    }

    [Fact]
    public void Question_Update_ZeroSeconds_KeepsOldTime()
    {
        Question question = Question.Create("Hvad spiser en ræv?", 1, Guid.NewGuid());

        question.Update("Hvad spiser en ræv?", "", 0, 2, 200);

        Assert.Equal(30, question.QuestionTimeSeconds); // 0 sek. ville ødelægge timeren
        Assert.Equal(2, question.QuestionOrder);
        Assert.Equal(200, question.QuestionPointValue);
    }

    [Fact]
    public void AnswerOption_Update_ChangesTextAndCorrect()
    {
        AnswerOption answer = AnswerOption.Create("Mus", false, Guid.NewGuid());

        answer.Update("Mus og fugle", true);

        Assert.Equal("Mus og fugle", answer.AnswerOptionText);
        Assert.True(answer.Correct);
    }

    [Fact]
    public void Admin_ChangePassword_ReplacesHash()
    {
        Admin admin = Admin.Create("admin", "gammel-hash");

        admin.ChangePassword("ny-hash");

        Assert.Equal("ny-hash", admin.PasswordHash);
        Assert.Equal("admin", admin.Username);
    }
}

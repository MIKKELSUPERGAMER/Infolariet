using Infolariet.Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using QuestionPage = Infolariet.Client.Pages.Question;

namespace Infolariet.Client.Tests;

// Tester børnenes spørgsmålsside (/question/{id}): svarknapper, point, "Næste" og nedtællingen.
// Uret er falsk (FakeTimeProvider), så testen spoler tiden frem i stedet for at vente rigtige sekunder.
// Alle services er falske, så der bruges en lille quiz med 2 spørgsmål.
public class QuestionTests : BunitContext
{
    private readonly IQuestionService _questions = Substitute.For<IQuestionService>();
    private readonly IAnswerOptionService _answers = Substitute.For<IAnswerOptionService>();
    private readonly IQuizService _quizzes = Substitute.For<IQuizService>();
    private readonly IMainPageService _mainPages = Substitute.For<IMainPageService>();
    private readonly ScoreService _score = new();
    private readonly FakeTimeProvider _clock = new();

    private static readonly Guid MainPageID = Guid.NewGuid();
    private static readonly QuizDTO Quiz = new(Guid.NewGuid(), "Skovquiz", "", "", MainPageID, new(), new());
    private static readonly QuestionDTO Question1 = new(Guid.NewGuid(), "Hvad spiser en ræv?", "", 30, 1, 100, Quiz.ID, new());
    private static readonly QuestionDTO Question2 = new(Guid.NewGuid(), "Kan en ugle se om natten?", "", 30, 2, 100, Quiz.ID, new());

    public QuestionTests()
    {
        _questions.GetQuestionByID(Question1.ID).Returns(Question1);
        _questions.GetQuestionByID(Question2.ID).Returns(Question2);
        _questions.GetQuestionsByQuizID(Quiz.ID).Returns(new List<QuestionDTO> { Question1, Question2 });
        _quizzes.GetQuizByID(Quiz.ID).Returns(Quiz);
        _mainPages.GetMainPageByID(MainPageID).Returns(new MainPageDTO(MainPageID, "Skoven", "", "", "green", new(), new()));

        _answers.GetAnswerOptionsByQuestionID(Question1.ID).Returns(new List<AnswerOptionDTO>
        {
            new(Guid.NewGuid(), "Mus", true, Question1.ID),
            new(Guid.NewGuid(), "Græs", false, Question1.ID),
            new(Guid.NewGuid(), "Sten", false, Question1.ID),
            new(Guid.NewGuid(), "Is", false, Question1.ID),
        });
        _answers.GetAnswerOptionsByQuestionID(Question2.ID).Returns(new List<AnswerOptionDTO>
        {
            new(Guid.NewGuid(), "Sandt", true, Question2.ID),
            new(Guid.NewGuid(), "Falsk", false, Question2.ID),
        });

        Services.AddSingleton(_questions);
        Services.AddSingleton(_answers);
        Services.AddSingleton(_quizzes);
        Services.AddSingleton(_mainPages);
        Services.AddSingleton<TimeProvider>(_clock);
    }

    private string CurrentUrl => Services.GetRequiredService<NavigationManager>().Uri;

    // ScoreService kommer som CascadingValue fra App.razor i den rigtige app
    private IRenderedComponent<QuestionPage> RenderQuestion(QuestionDTO question) =>
        Render<QuestionPage>(p => p
            .Add(x => x.QuestionID, question.ID.ToString())
            .AddCascadingValue(_score));

    private void ClickAnswer(IRenderedComponent<QuestionPage> page, string text) =>
        page.FindAll(".k-answer").Single(b => b.TextContent.Contains(text)).Click();

    [Fact]
    public void ShowsQuestionTimerPointsAndAllAnswers()
    {
        var page = RenderQuestion(Question1);

        Assert.Contains("Hvad spiser en ræv?", page.Markup);
        Assert.Equal("30", page.Find(".k-timer").TextContent);
        Assert.Equal("100 point", page.Find(".k-points").TextContent);
        Assert.Equal(4, page.FindAll(".k-answer").Count);
    }

    [Fact]
    public void TwoAnswers_UsesTrueFalseLayout()
    {
        var page = RenderQuestion(Question2);

        Assert.Equal(2, page.FindAll(".k-answer-big").Count);
        Assert.Equal("30", page.Find(".k-timer").TextContent); // sandt/falsk har også en nedtælling
    }

    [Fact]
    public void RightAnswer_GivesPoints_AndShowsRigtigt()
    {
        var page = RenderQuestion(Question1);

        ClickAnswer(page, "Mus");

        Assert.Equal(100, _score.Score);
        Assert.Equal("Rigtigt!", page.Find(".fb-title").TextContent);
        Assert.Equal("+100 point", page.Find(".fb-pill").TextContent);
    }

    [Fact]
    public void WrongAnswer_GivesNoPoints_AndShowsTheRightAnswer()
    {
        var page = RenderQuestion(Question1);

        ClickAnswer(page, "Græs");

        Assert.Equal(0, _score.Score);
        Assert.Equal("Godt forsøgt!", page.Find(".fb-title").TextContent);
        Assert.Equal("Svaret var: Mus", page.Find(".fb-pill").TextContent);
    }

    [Fact]
    public void Next_GoesToTheNextQuestion()
    {
        var page = RenderQuestion(Question1);
        ClickAnswer(page, "Mus");

        Assert.Equal("Næste", page.Find(".fb-next").TextContent.Trim());
        page.Find(".fb-next").Click();

        Assert.EndsWith($"/question/{Question2.ID}", CurrentUrl);
    }

    [Fact]
    public void LastQuestion_FærdigGoesToQuizEnd()
    {
        var page = RenderQuestion(Question2);
        ClickAnswer(page, "Sandt");

        Assert.Equal("Færdig", page.Find(".fb-next").TextContent.Trim());
        page.Find(".fb-next").Click();

        Assert.EndsWith($"/quizslut/{Quiz.ID}", CurrentUrl);
    }

    // ---------- rækkefølgen fra API'en ----------

    // Fejlen: API'en sender spørgsmålene i tilfældig rækkefølge (fx 3, 1, 2), og så sprang "Næste" fra 1 til 3,
    // så spørgsmål 2 (et sandt/falsk-spørgsmål) aldrig blev vist
    [Fact]
    public void Next_FollowsQuestionOrder_EvenWhenTheAPISendsThemShuffled()
    {
        QuestionDTO question3 = new(Guid.NewGuid(), "Hvilket dyr er en odder?", "", 30, 3, 100, Quiz.ID, new());
        _questions.GetQuestionByID(question3.ID).Returns(question3);
        _questions.GetQuestionsByQuizID(Quiz.ID).Returns(new List<QuestionDTO> { question3, Question1, Question2 });

        var page = RenderQuestion(Question1);
        ClickAnswer(page, "Mus");
        page.Find(".fb-next").Click();

        Assert.EndsWith($"/question/{Question2.ID}", CurrentUrl);
    }

    // Numrene kan have huller når et spørgsmål er slettet (1, 3, 4). Spørgsmål 4 må ikke blive sprunget over
    [Fact]
    public void Next_WorksWhenANumberIsMissing_AfterADeletedQuestion()
    {
        QuestionDTO question3 = Question2 with { QuestionOrder = 3 };
        QuestionDTO question4 = new(Guid.NewGuid(), "Hvilket dyr er en odder?", "", 30, 4, 100, Quiz.ID, new());
        _questions.GetQuestionByID(Question2.ID).Returns(question3);
        _questions.GetQuestionsByQuizID(Quiz.ID).Returns(new List<QuestionDTO> { Question1, question3, question4 });

        var page = RenderQuestion(Question2);
        ClickAnswer(page, "Sandt");

        Assert.Equal("Næste", page.Find(".fb-next").TextContent.Trim());
        page.Find(".fb-next").Click();
        Assert.EndsWith($"/question/{question4.ID}", CurrentUrl);
    }

    // Svarene kommer også i tilfældig rækkefølge. "Sandt" skal stadig stå på den grønne knap med flueben
    [Fact]
    public void TrueFalse_FalskFirstFromTheAPI_SandtIsStillTheGreenButton()
    {
        _answers.GetAnswerOptionsByQuestionID(Question2.ID).Returns(new List<AnswerOptionDTO>
        {
            new(Guid.NewGuid(), "Falsk", false, Question2.ID),
            new(Guid.NewGuid(), "Sandt", true, Question2.ID),
        });

        var page = RenderQuestion(Question2);
        var buttons = page.FindAll(".k-answer-big");

        Assert.Contains("Sandt", buttons[0].TextContent);
        Assert.Contains("answer-check", buttons[0].InnerHtml);
        Assert.Contains("Falsk", buttons[1].TextContent);
        Assert.Contains("answer-cross", buttons[1].InnerHtml);
    }

    // ---------- nedtælling og "Tiden er gået" ----------

    private void WaitSeconds(int seconds)
    {
        for (int i = 0; i < seconds; i++) _clock.Advance(TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Timer_CountsDownEverySecond()
    {
        var page = RenderQuestion(Question1);

        WaitSeconds(3);

        page.WaitForAssertion(() => Assert.Equal("27", page.Find(".k-timer").TextContent));
    }

    [Fact]
    public void TimeRunsOut_ShowsRedTimeUpScreen_WithNoPoints()
    {
        var page = RenderQuestion(Question1);

        WaitSeconds(30);

        page.WaitForAssertion(() => Assert.Equal("Tiden er gået!", page.Find(".tu-title").TextContent));
        Assert.Equal(0, _score.Score);
        Assert.Empty(page.FindAll(".k-answer")); // svarknapperne er væk
    }

    [Fact]
    public void Answering_StopsTheTimer()
    {
        var page = RenderQuestion(Question1);
        ClickAnswer(page, "Mus");

        WaitSeconds(60);

        Assert.Equal("Rigtigt!", page.Find(".fb-title").TextContent); // stadig feedback, ikke "Tiden er gået"
        Assert.Empty(page.FindAll(".tu-title"));
    }

    [Fact]
    public void TimeUp_Continue_GoesToNextQuestion()
    {
        var page = RenderQuestion(Question1);
        WaitSeconds(30);

        page.WaitForAssertion(() => Assert.Equal("Næste spørgsmål", page.Find(".tu-next").TextContent));
        page.Find(".tu-next").Click();

        Assert.EndsWith($"/question/{Question2.ID}", CurrentUrl);
    }

    [Fact]
    public void TimeUp_OnLastQuestion_ContinueGoesToQuizEnd()
    {
        var page = RenderQuestion(Question2);
        WaitSeconds(30);

        page.WaitForAssertion(() => Assert.Equal("Færdig", page.Find(".tu-next").TextContent));
        page.Find(".tu-next").Click();

        Assert.EndsWith($"/quizslut/{Quiz.ID}", CurrentUrl);
    }

    [Fact]
    public void TimeUp_Quit_GoesBackToTheStation()
    {
        var page = RenderQuestion(Question1);
        WaitSeconds(30);

        page.WaitForAssertion(() => page.Find(".tu-quit").Click());

        Assert.EndsWith($"/mainpage/{MainPageID}", CurrentUrl);
    }

    [Fact]
    public void TimeUp_NoChoiceFor10Seconds_GoesBackToTheStation()
    {
        var page = RenderQuestion(Question1);
        WaitSeconds(30);
        page.WaitForAssertion(() => Assert.Equal("10", page.Find(".tu-clock").TextContent));

        WaitSeconds(9);
        page.WaitForAssertion(() => Assert.Equal("1", page.Find(".tu-clock").TextContent));
        Assert.DoesNotContain("/mainpage/", CurrentUrl); // ikke før tiden er gået

        WaitSeconds(1);
        page.WaitForAssertion(() => Assert.EndsWith($"/mainpage/{MainPageID}", CurrentUrl));
    }

    [Fact]
    public void NewQuestion_RestartsTheTimer()
    {
        var page = RenderQuestion(Question1);
        WaitSeconds(10);
        page.WaitForAssertion(() => Assert.Equal("20", page.Find(".k-timer").TextContent));

        // Blazor genbruger siden når man går til næste spørgsmål; kun QuestionID skifter
        page.Render(p => p.Add(x => x.QuestionID, Question2.ID.ToString()));

        page.WaitForAssertion(() => Assert.Equal("30", page.Find(".k-timer").TextContent));
        WaitSeconds(20); // det gamle spørgsmåls tid (20 sek. tilbage) må ikke udløse "Tiden er gået"
        page.WaitForAssertion(() => Assert.Equal("10", page.Find(".k-timer").TextContent));
        Assert.Empty(page.FindAll(".tu-title"));
    }
}

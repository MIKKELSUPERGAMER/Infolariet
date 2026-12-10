using Infolariet.Client.Pages.Admin;
using Infolariet.Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using QuestionType = Infolariet.Domain.Entity.QuestionType;
using QuestionPage = Infolariet.Client.Pages.Question;

namespace Infolariet.Client.Tests;

// Tester de nye spørgsmålstyper på børnenes spørgsmålsside (Billedvalg, Gæt tallet, Sortér)
// og at admin-editoren gemmer typen. Alle services er falske.
public class QuestionTypeTests : BunitContext
{
    private readonly IQuestionService _questions = Substitute.For<IQuestionService>();
    private readonly IAnswerOptionService _answers = Substitute.For<IAnswerOptionService>();
    private readonly IQuizService _quizzes = Substitute.For<IQuizService>();
    private readonly IMainPageService _mainPages = Substitute.For<IMainPageService>();
    private readonly ScoreService _score = new();

    private static readonly Guid MainPageID = Guid.NewGuid();
    private static readonly QuizDTO Quiz = new(Guid.NewGuid(), "Fjordquiz", "", "", MainPageID, new(), new());

    public QuestionTypeTests()
    {
        _quizzes.GetQuizByID(Quiz.ID).Returns(Quiz);
        _quizzes.GetQuizzesByMainPageID(MainPageID).Returns(new List<QuizDTO> { Quiz });
        _mainPages.GetMainPageByID(MainPageID).Returns(new MainPageDTO(MainPageID, "Fjord", "", "", "blue", new(), new()));

        Services.AddSingleton(_questions);
        Services.AddSingleton(_answers);
        Services.AddSingleton(_quizzes);
        Services.AddSingleton(_mainPages);
        Services.AddSingleton<TimeProvider>(new FakeTimeProvider());
    }

    // Lægger et spørgsmål (eneste i quizzen) og dets svar ind i de falske services
    private IRenderedComponent<QuestionPage> RenderQuestion(QuestionDTO question, params AnswerOptionDTO[] answers)
    {
        _questions.GetQuestionByID(question.ID).Returns(question);
        _questions.GetQuestionsByQuizID(Quiz.ID).Returns(new List<QuestionDTO> { question });
        _answers.GetAnswerOptionsByQuestionID(question.ID).Returns(answers.ToList());
        return Render<QuestionPage>(p => p
            .Add(x => x.QuestionID, question.ID.ToString())
            .AddCascadingValue(_score));
    }

    private static QuestionDTO NewQuestion(QuestionType type, int sliderMax = 0, int sliderAnswer = 0, string unit = "") =>
        new(Guid.NewGuid(), "Spørgsmål", "", 30, 1, 100, Quiz.ID, new(), type, sliderMax, sliderAnswer, unit);

    // ---------- Billedvalg ----------

    [Fact]
    public void PictureChoice_ShowsACardWithPictureForEachAnswer()
    {
        QuestionDTO q = NewQuestion(QuestionType.PictureChoice);
        var page = RenderQuestion(q,
            new(Guid.NewGuid(), "Krabbe", true, q.ID, "images/krabbe.png"),
            new(Guid.NewGuid(), "Kamel", false, q.ID),
            new(Guid.NewGuid(), "Ugle", false, q.ID));

        Assert.Equal(3, page.FindAll(".k-picture-card").Count);
        Assert.Equal("images/krabbe.png", page.Find(".picture-photo").GetAttribute("src"));
        Assert.Equal("30", page.Find(".k-timer").TextContent);
    }

    [Fact]
    public void PictureChoice_RightPicture_GivesPoints()
    {
        QuestionDTO q = NewQuestion(QuestionType.PictureChoice);
        var page = RenderQuestion(q,
            new(Guid.NewGuid(), "Krabbe", true, q.ID),
            new(Guid.NewGuid(), "Kamel", false, q.ID));

        page.FindAll(".k-picture-card").Single(c => c.TextContent.Contains("Krabbe")).Click();

        Assert.Equal(100, _score.Score);
        Assert.Equal("Rigtigt!", page.Find(".fb-title").TextContent);
    }

    // ---------- "Vidste du?" ----------

    [Fact]
    public void AfterAnswering_ShowsVidsteDu_WhenTheQuestionHasIt()
    {
        QuestionDTO q = NewQuestion(QuestionType.PictureChoice) with { QuestionFact = "Krabber går sidelæns." };
        var page = RenderQuestion(q, new AnswerOptionDTO(Guid.NewGuid(), "Krabbe", true, q.ID));

        page.Find(".k-picture-card").Click();

        Assert.Contains("Krabber går sidelæns.", page.Find(".fb-fact").TextContent);
    }

    [Fact]
    public void AfterAnswering_NoVidsteDuBox_WhenTheQuestionHasNone()
    {
        var page = RenderQuestion(NewQuestion(QuestionType.Slider, 200, 60, "liter"));

        page.Find(".slider-answer").Click();

        Assert.Empty(page.FindAll(".fb-fact"));
    }

    // ---------- Gæt tallet ----------

    [Fact]
    public void Slider_ShowsScaleAndUnit_AndStartsInTheMiddle()
    {
        var page = RenderQuestion(NewQuestion(QuestionType.Slider, 200, 60, "liter"));

        Assert.Equal("200", page.Find(".slider-range").GetAttribute("max"));
        Assert.Equal("100 liter", page.Find(".slider-value").TextContent);
    }

    [Fact]
    public void Slider_CloseEnoughGuess_GivesPoints()
    {
        var page = RenderQuestion(NewQuestion(QuestionType.Slider, 200, 60, "liter"));

        page.Find(".slider-range").Input("75"); // 15 fra 60, og 10 % af 200 = 20 er tilladt
        page.Find(".slider-answer").Click();

        Assert.Equal(100, _score.Score);
        Assert.Equal("Rigtigt!", page.Find(".fb-title").TextContent);
    }

    [Fact]
    public void Slider_FarOffGuess_GivesNoPoints_AndShowsTheRightNumber()
    {
        var page = RenderQuestion(NewQuestion(QuestionType.Slider, 200, 60, "liter"));

        page.Find(".slider-range").Input("150");
        page.Find(".slider-answer").Click();

        Assert.Equal(0, _score.Score);
        Assert.Equal("Svaret var: 60 liter", page.Find(".fb-pill").TextContent);
    }

    // ---------- Sortér ----------

    private (IRenderedComponent<QuestionPage> page, AnswerOptionDTO bottle, AnswerOptionDTO paper) RenderSorting()
    {
        QuestionDTO q = NewQuestion(QuestionType.Sorting);
        AnswerOptionDTO bottle = new(Guid.NewGuid(), "Flaske", false, q.ID, "", "Plast");
        AnswerOptionDTO paper = new(Guid.NewGuid(), "Avis", false, q.ID, "", "Papir");
        return (RenderQuestion(q, bottle, paper), bottle, paper);
    }

    private static void Sort(IRenderedComponent<QuestionPage> page, string item, string bin)
    {
        page.FindAll(".k-item").Single(i => i.TextContent.Contains(item)).Click();
        page.FindAll(".k-bin").Single(b => b.TextContent.Contains(bin)).Click();
    }

    [Fact]
    public void Sorting_ShowsTheItems_AndOneBinPerCategory()
    {
        var (page, _, _) = RenderSorting();

        Assert.Equal(2, page.FindAll(".k-item").Count);
        Assert.Equal(new[] { "Plast", "Papir" }, page.FindAll(".k-bin-label").Select(b => b.TextContent));
    }

    [Fact]
    public void Sorting_PuttingAnItemInABin_LeavesAnEmptySpot()
    {
        var (page, _, _) = RenderSorting();

        Sort(page, "Flaske", "Plast");

        Assert.Single(page.FindAll(".k-item"));
        Assert.Single(page.FindAll(".k-slot"));
        Assert.Equal("1", page.Find(".sorting-count").TextContent);
    }

    [Fact]
    public void Sorting_AllRight_GivesPoints()
    {
        var (page, _, _) = RenderSorting();

        Sort(page, "Flaske", "Plast");
        Sort(page, "Avis", "Papir");

        Assert.Equal(100, _score.Score);
        Assert.Equal("Rigtigt!", page.Find(".fb-title").TextContent);
    }

    [Fact]
    public void Sorting_OneWrong_GivesNoPoints_AndShowsHowManyWereRight()
    {
        var (page, _, _) = RenderSorting();

        Sort(page, "Flaske", "Papir");
        Sort(page, "Avis", "Papir");

        Assert.Equal(0, _score.Score);
        Assert.Equal("1 af 2 rigtige", page.Find(".fb-pill").TextContent);
    }

    // ---------- Admin: Ret / nyt spørgsmål ----------

    private IRenderedComponent<EditQuestion> RenderNewQuestionEditor()
    {
        // Før gem: ingen spørgsmål. Efter gem: det nye spørgsmål (editoren leder efter det nye ID)
        QuestionDTO saved = NewQuestion(QuestionType.MultipleChoice);
        _questions.GetQuestionsByQuizID(Quiz.ID).Returns(new List<QuestionDTO>(), new List<QuestionDTO>(), new List<QuestionDTO> { saved });
        return Render<EditQuestion>(p => p.Add(x => x.StationID, MainPageID.ToString()));
    }

    // Vælger en (falsk) billedfil i det første InputFile inde i elementet med den CSS-klasse
    private static void PickImage(IRenderedComponent<EditQuestion> page, string cssClass, string fileName)
    {
        // Filfelterne står i samme rækkefølge på siden som komponenterne
        int index = page.FindAll("input[type=file]").ToList()
            .FindIndex(i => i.ParentElement!.ClassList.Contains(cssClass.TrimStart('.')));
        var input = page.FindComponents<Microsoft.AspNetCore.Components.Forms.InputFile>()[index];
        input.UploadFiles(InputFileContent.CreateFromBinary(new byte[] { 1, 2, 3 }, fileName, contentType: "image/png"));
    }

    [Fact]
    public void Editor_PickingAQuestionImage_ShowsItAndSavesIt()
    {
        var page = RenderNewQuestionEditor();

        page.Find("#question-text").Change("Hvad er det?");
        PickImage(page, ".image-drop", "billede.png");

        Assert.StartsWith("data:image/png;base64,", page.Find(".image-drop .image-preview").GetAttribute("src"));
        page.FindAll("button").Single(b => b.TextContent == "Gem").Click();
        _questions.Received().AddQuestion(Arg.Is<QuestionDTO>(q => q.QuestionFilePath.StartsWith("data:image/png;base64,")));
    }

    [Fact]
    public void Editor_PickingAFileThatIsNotAnImage_ShowsAnError()
    {
        var page = RenderNewQuestionEditor();

        var input = page.FindComponents<Microsoft.AspNetCore.Components.Forms.InputFile>().First();
        input.UploadFiles(InputFileContent.CreateFromText("hej", "noter.txt", contentType: "text/plain"));

        Assert.Contains("kunne ikke bruges", page.Find(".a-hint").TextContent);
        Assert.Empty(page.FindAll(".image-drop .image-preview"));
    }

    private static void ChooseType(IRenderedComponent<EditQuestion> page, string name) =>
        page.FindAll(".type-option").Single(b => b.TextContent.Contains(name)).Click();

    [Fact]
    public void Editor_GuessTheNumber_SavesTypeAndNumbers_AndNoAnswers()
    {
        var page = RenderNewQuestionEditor();

        page.Find("#question-text").Change("Hvor mange liter vand bruger du i et bad?");
        ChooseType(page, "Gæt tallet");
        page.Find("#slider-max").Change("200");
        page.Find("#slider-answer").Change("60");
        page.Find("#slider-unit").Change("liter");
        page.FindAll("button").Single(b => b.TextContent == "Gem").Click();

        _questions.Received().AddQuestion(Arg.Is<QuestionDTO>(q =>
            q.QuestionType == QuestionType.Slider && q.SliderMax == 200 && q.SliderAnswer == 60 && q.SliderUnit == "liter"));
        _answers.DidNotReceive().AddAnswerOption(Arg.Any<AnswerOptionDTO>());
    }

    [Fact]
    public void Editor_Sorting_SavesEachItemWithItsBinAndPicture()
    {
        var page = RenderNewQuestionEditor();

        page.Find("#question-text").Change("Sortér affaldet");
        ChooseType(page, "Sortér");
        page.FindAll(".answer-input")[0].Change("Flaske");
        page.FindAll(".answer-extra input")[0].Change("Plast");
        PickImage(page, ".answer-image", "flaske.png");
        page.FindAll(".answer-input")[1].Change("Avis");
        page.FindAll(".answer-extra input")[1].Change("Papir");
        page.FindAll("button").Single(b => b.TextContent == "Gem").Click();

        _questions.Received().AddQuestion(Arg.Is<QuestionDTO>(q => q.QuestionType == QuestionType.Sorting));
        _answers.Received().AddAnswerOption(Arg.Is<AnswerOptionDTO>(a =>
            a.AnswerOptionText == "Flaske" && a.Category == "Plast" && a.AnswerOptionFilePath.StartsWith("data:image/png;base64,")));
        _answers.Received().AddAnswerOption(Arg.Is<AnswerOptionDTO>(a => a.AnswerOptionText == "Avis" && a.Category == "Papir"));
        _answers.Received(2).AddAnswerOption(Arg.Any<AnswerOptionDTO>());
    }

    [Fact]
    public void Editor_SavesTheVidsteDuText()
    {
        var page = RenderNewQuestionEditor();

        page.Find("#question-text").Change("Kan en ugle se om natten?");
        page.Find("#fact").Change("Ugler kan se 100 gange bedre i mørke end mennesker.");
        page.FindAll("button").Single(b => b.TextContent == "Gem").Click();

        _questions.Received().AddQuestion(Arg.Is<QuestionDTO>(q => q.QuestionFact == "Ugler kan se 100 gange bedre i mørke end mennesker."));
    }

    [Fact]
    public void Editor_Sorting_ItemWithoutBin_IsNotSaved()
    {
        var page = RenderNewQuestionEditor();

        page.Find("#question-text").Change("Sortér affaldet");
        ChooseType(page, "Sortér");
        page.FindAll(".answer-input")[0].Change("Flaske");
        page.FindAll(".answer-input")[1].Change("Avis");
        page.FindAll("button").Single(b => b.TextContent == "Gem").Click();

        Assert.Contains("hvilken spand", page.Find(".a-hint").TextContent);
        _questions.DidNotReceive().AddQuestion(Arg.Any<QuestionDTO>());
    }

    // Fejlen: ved Billedvalg vælger man et billede til hvert svar, men svar uden tekst blev ikke gemt,
    // så spørgsmålet endte uden svar, og børnene så ingen billedknapper
    [Fact]
    public void Editor_PictureChoice_PicturesWithoutText_AreSaved()
    {
        var page = RenderNewQuestionEditor();

        page.Find("#question-text").Change("Hvilket dyr er en odder?");
        ChooseType(page, "Billedvalg");
        PickAnswerImage(page, 0, "odder.png");
        PickAnswerImage(page, 1, "bæver.png");
        page.FindAll("button").Single(b => b.TextContent == "Gem").Click();

        _questions.Received().AddQuestion(Arg.Is<QuestionDTO>(q => q.QuestionType == QuestionType.PictureChoice));
        _answers.Received(2).AddAnswerOption(Arg.Is<AnswerOptionDTO>(a => a.AnswerOptionFilePath.StartsWith("data:image/png;base64,")));
        _answers.Received(1).AddAnswerOption(Arg.Is<AnswerOptionDTO>(a => a.Correct));
    }

    [Fact]
    public void Editor_PictureChoice_OnlyOnePicture_ShowsMessage_AndSavesNothing()
    {
        var page = RenderNewQuestionEditor();

        page.Find("#question-text").Change("Hvilket dyr er en odder?");
        ChooseType(page, "Billedvalg");
        PickAnswerImage(page, 0, "odder.png");
        page.FindAll("button").Single(b => b.TextContent == "Gem").Click();

        Assert.Contains("mindst 2 billeder", page.Find(".a-hint").TextContent);
        _questions.DidNotReceive().AddQuestion(Arg.Any<QuestionDTO>());
    }

    // Vælger et billede til svar nummer "row" (0 = det første)
    private static void PickAnswerImage(IRenderedComponent<EditQuestion> page, int row, string fileName)
    {
        var inputs = page.FindAll("input[type=file]").ToList();
        int index = inputs.Select((input, i) => (input, i))
            .Where(x => x.input.ParentElement!.ClassList.Contains("answer-image"))
            .ElementAt(row).i;
        page.FindComponents<Microsoft.AspNetCore.Components.Forms.InputFile>()[index]
            .UploadFiles(InputFileContent.CreateFromBinary(new byte[] { 1, 2, 3 }, fileName, contentType: "image/png"));
    }

    [Fact]
    public void Editor_TrueFalse_FillsSandtAndFalsk_AndSavesOnlyTwoAnswers()
    {
        var page = RenderNewQuestionEditor();

        page.Find("#question-text").Change("Kan en ugle se om natten?");
        ChooseType(page, "Sandt / falsk");
        page.FindAll("button").Single(b => b.TextContent == "Gem").Click();

        _questions.Received().AddQuestion(Arg.Is<QuestionDTO>(q => q.QuestionType == QuestionType.MultipleChoice));
        _answers.Received().AddAnswerOption(Arg.Is<AnswerOptionDTO>(a => a.AnswerOptionText == "Sandt" && a.Correct));
        _answers.Received().AddAnswerOption(Arg.Is<AnswerOptionDTO>(a => a.AnswerOptionText == "Falsk" && !a.Correct));
        _answers.Received(2).AddAnswerOption(Arg.Any<AnswerOptionDTO>());
    }

    // ---------- Concurrency token (Version) ----------

    private IRenderedComponent<EditQuestion> RenderExistingQuestionEditor(QuestionDTO question)
    {
        _questions.GetQuestionByID(question.ID).Returns(question);
        _answers.GetAnswerOptionsByQuestionID(question.ID).Returns(new List<AnswerOptionDTO>
        {
            new(Guid.NewGuid(), "Krabbe", true, question.ID),
            new(Guid.NewGuid(), "Kamel", false, question.ID),
        });
        return Render<EditQuestion>(p => p.Add(x => x.QuestionID, question.ID.ToString()));
    }

    [Fact]
    public void Editor_SendsTheQuestionsVersionBack_WhenSaving()
    {
        QuestionDTO q = NewQuestion(QuestionType.MultipleChoice) with { Version = Guid.NewGuid() };
        _questions.UpdateQuestion(Arg.Any<QuestionDTO>()).Returns(204);
        var page = RenderExistingQuestionEditor(q);

        page.FindAll("button").Single(b => b.TextContent == "Gem").Click();

        _questions.Received().UpdateQuestion(Arg.Is<QuestionDTO>(d => d.ID == q.ID && d.Version == q.Version));
    }

    [Fact]
    public void Editor_SomeoneElseSavedMeanwhile_ShowsAMessageAndSavesNothingMore()
    {
        QuestionDTO q = NewQuestion(QuestionType.MultipleChoice) with { Version = Guid.NewGuid() };
        _questions.UpdateQuestion(Arg.Any<QuestionDTO>()).Returns(409); // API'en: Version passer ikke
        var page = RenderExistingQuestionEditor(q);

        page.FindAll("button").Single(b => b.TextContent == "Gem").Click();

        Assert.Contains(page.FindAll(".a-hint"), h => h.TextContent.Contains("En anden har gemt spørgsmålet imens"));
        _answers.DidNotReceive().UpdateAnswerOption(Arg.Any<AnswerOptionDTO>());
        Assert.DoesNotContain("admin/stationer", Services.GetRequiredService<NavigationManager>().Uri);
    }
}

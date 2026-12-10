using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;

namespace Infolariet.Tests;

// Tester de nye spørgsmålstyper (Billedvalg, Gæt tallet, Sortér): entity-reglerne og at mapperne tager felterne med.
public class QuestionTypeTests
{
    [Fact]
    public void NewQuestion_IsMultipleChoice()
    {
        Question question = Question.Create("Spørgsmål", 1, Guid.NewGuid());

        Assert.Equal(QuestionType.MultipleChoice, question.QuestionType);
    }

    [Fact]
    public void Slider_KeepsTheRightNumberInsideTheScale()
    {
        Question question = Question.Create("Hvor mange liter?", 1, Guid.NewGuid());

        question.SetQuestionType(QuestionType.Slider, 200, 500, " liter ");

        Assert.Equal(200, question.SliderMax);
        Assert.Equal(200, question.SliderAnswer); // 500 er over skalaen, så den holdes på 200
        Assert.Equal("liter", question.SliderUnit);
    }

    [Fact]
    public void Slider_WithNoMax_Uses100()
    {
        Question question = Question.Create("Gæt", 1, Guid.NewGuid());

        question.SetQuestionType(QuestionType.Slider, 0, 40, "");

        Assert.Equal(100, question.SliderMax);
        Assert.Equal(40, question.SliderAnswer);
    }

    [Fact]
    public void ChangingAwayFromSlider_ClearsTheSliderNumbers()
    {
        Question question = Question.Create("Gæt", 1, Guid.NewGuid());
        question.SetQuestionType(QuestionType.Slider, 200, 60, "liter");

        question.SetQuestionType(QuestionType.Sorting, 200, 60, "liter");

        Assert.Equal(QuestionType.Sorting, question.QuestionType);
        Assert.Equal(0, question.SliderMax);
        Assert.Equal("", question.SliderUnit);
    }

    [Fact]
    public void QuestionMapper_KeepsTypeAndSliderFields_BothWays()
    {
        var dto = new QuestionDTO(Guid.Empty, "Hvor mange liter?", "", 30, 1, 100, Guid.NewGuid(), new(),
            QuestionType.Slider, 200, 60, "liter");

        Question question = QuestionDTOMapper.DTOToQuestion(dto);
        QuestionDTO back = QuestionDTOMapper.ToQuestionDTO(question);

        Assert.Equal(QuestionType.Slider, back.QuestionType);
        Assert.Equal(200, back.SliderMax);
        Assert.Equal(60, back.SliderAnswer);
        Assert.Equal("liter", back.SliderUnit);
    }

    [Fact]
    public void AnswerOptionMapper_KeepsPictureAndBin_BothWays()
    {
        var dto = new AnswerOptionDTO(Guid.Empty, "Flaske", false, Guid.NewGuid(), "images/flaske.png", "Plast");

        AnswerOption answerOption = AnswerOptionDTOMapper.DTOToAnswerOption(dto);
        AnswerOptionDTO back = AnswerOptionDTOMapper.ToAnswerOptionDTO(answerOption);

        Assert.Equal("images/flaske.png", back.AnswerOptionFilePath);
        Assert.Equal("Plast", back.Category);
    }

    [Fact]
    public void QuestionMapper_KeepsVidsteDu_BothWays()
    {
        var dto = new QuestionDTO(Guid.Empty, "Spørgsmål", "", 30, 1, 100, Guid.NewGuid(), new(),
            QuestionFact: "  En ugle kan dreje hovedet 270 grader.  ");

        QuestionDTO back = QuestionDTOMapper.ToQuestionDTO(QuestionDTOMapper.DTOToQuestion(dto));

        Assert.Equal("En ugle kan dreje hovedet 270 grader.", back.QuestionFact); // mellemrum fjernes
    }
}

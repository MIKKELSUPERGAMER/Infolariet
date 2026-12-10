using Infolariet.API.Controllers;
using Infolariet.Domain.Entity;
using Infolariet.Infrastructure.Repository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Infolariet.Tests;

// Tester concurrency token'en (Version) på Question: to admins retter det samme spørgsmål,
// og den der gemmer sidst må ikke overskrive den første uden at vide det.
public class QuestionConcurrencyTests
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    private QuestionController CreateController(TestDb db) => new(new QuestionRepository(db));

    private Guid AddQuestion(string text)
    {
        using var db = new TestDb(_dbName);
        Question question = Question.Create(text, 1, Guid.NewGuid());
        db.Questions.Add(question);
        db.SaveChanges();
        return question.ID;
    }

    // Det en admin har på skærmen: spørgsmålet som DTO (med Version), som det så ud da siden blev åbnet
    private QuestionDTO Load(Guid id)
    {
        using var db = new TestDb(_dbName);
        return QuestionDTOMapper.ToQuestionDTO(db.Questions.Include(q => q.AnswerOptions).Single(q => q.ID == id));
    }

    [Fact]
    public async Task Update_WithTheCurrentVersion_SavesAndGivesANewVersion()
    {
        Guid id = AddQuestion("Hvad spiser en ræv?");
        QuestionDTO loaded = Load(id);

        using (var db = new TestDb(_dbName))
        {
            IActionResult result = await CreateController(db).Update(loaded with { QuestionText = "Hvad spiser en grævling?" });
            Assert.IsType<NoContentResult>(result);
        }

        QuestionDTO after = Load(id);
        Assert.Equal("Hvad spiser en grævling?", after.QuestionText);
        Assert.NotEqual(loaded.Version, after.Version);
    }

    [Fact]
    public async Task Update_TwoAdminsEditTheSameQuestion_SecondGets409AndFirstIsKept()
    {
        Guid id = AddQuestion("Hvad spiser en ræv?");
        QuestionDTO adminA = Load(id);
        QuestionDTO adminB = Load(id); // begge åbner siden før nogen gemmer

        using (var db = new TestDb(_dbName))
            Assert.IsType<NoContentResult>(await CreateController(db).Update(adminA with { QuestionText = "A's tekst" }));

        using (var db = new TestDb(_dbName))
            Assert.IsType<ConflictResult>(await CreateController(db).Update(adminB with { QuestionText = "B's tekst" }));

        Assert.Equal("A's tekst", Load(id).QuestionText);
    }

    [Fact]
    public async Task Repository_SomeoneSavesInBetween_ThrowsConcurrencyException()
    {
        // Rammer det sjældne tilfælde hvor en anden gemmer lige imellem hentning og SaveChanges.
        // Så er det EF's tjek (WHERE Version = @gammel) der stopper det, og controlleren svarer 409
        Guid id = AddQuestion("Hvad spiser en ræv?");

        using var slow = new TestDb(_dbName);
        Question question = slow.Questions.Single(q => q.ID == id);

        using (var fast = new TestDb(_dbName))
        {
            Question other = fast.Questions.Single(q => q.ID == id);
            other.Update("Den hurtige", "", 30, 1, 100);
            fast.SaveChanges();
        }

        question.Update("Den langsomme", "", 30, 1, 100);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => new QuestionRepository(slow).UpdateQuestionAsync(question));
    }
}

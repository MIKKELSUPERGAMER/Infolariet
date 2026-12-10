namespace Infolariet.Domain.Entity
{
    // Hvilken slags skærm et spørgsmål vises på (Figma: "question / ...").
    // Sandt/falsk er "flere valg" med præcis 2 svar, så den har ikke sin egen type.
    public enum QuestionType
    {
        MultipleChoice = 0, // flere valg (og sandt/falsk): svarknapper, ét rigtigt svar
        PictureChoice = 1,  // billedvalg: et billede på hvert svar, ét rigtigt svar
        Slider = 2,         // gæt tallet: barnet trækker en slider, rigtigt hvis tæt nok på
        Sorting = 3,        // sortér: hvert svar er en ting der skal i en bestemt spand (Category)
    }
}

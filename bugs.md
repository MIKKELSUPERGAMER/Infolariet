# Known bugs

This list was written after reviewing the API's create, read, update and delete code (December 2026). Each bug has an ID, such as `B1`, so commits can refer to it. Tick the box (`[x]`) when a bug is fixed, and write the ID in the commit message.

---

## API

### [ ] B1: PUT never saves (all 7 controllers)
**Where:** `Update(...)` in `MainPageController.cs:50`, and `AnswerOptionController`, `HiScoreEntryController`, `InfoPageController`, `InfoSubPageController`, `QuestionController` and `QuizController` (line 57 in each).

**What goes wrong:**
- The controller converts the DTO with `XDTOMapper.DTOToX(...)`, which calls `X.Create(...)`.
- `Create` makes a **new Guid**, so the ID from the DTO is lost.
- EF then tries to update a row that doesn't exist, and nothing is saved.
- The method is also `public void` with no `await`. The client always gets 200, even when the update fails, and errors are swallowed.

**Fix:**
1. Give each entity an `Update(...)` method that sets the fields.
2. In the controller, fetch the entity by ID. Return `NotFound()` if it's missing.
3. Call `entity.Update(...)`, then `await` the repository's update and return `NoContent()`.
4. Change the signature to `public async Task<IActionResult> Update(...)`.

### [ ] B2: POST ignores some fields from the DTO
**Where:** `Infolariet.Shared/DTOMapper/*DTOMapper.cs` (the `DTOToX` methods).

**What goes wrong:**
- **MainPage:** the color and image are dropped. New stations are always `"forestgreen"` and get `images/jotchua.jpg`.
- **Question:** the time, points and image are dropped. New questions always get 30 seconds and 100 points.
- **Quiz, InfoPage, InfoSubPage:** the image path is dropped.

**Fix:** call the entity's `Update(...)` method from B1 right after `Create(...)` in the POST controller, so every field gets set.

### [ ] B3: A wrong ID gives 500 instead of 404
**Where:** `GetXByID` and `DeleteX` in all controllers and repositories. Example: `MainPageRepository.cs:34` and `:48`.

**What goes wrong:**
- On GET, `FindAsync` returns `null`, and the mapper crashes with a `NullReferenceException`.
- On DELETE, `Remove(null)` throws.

**Fix:** check for `null` in the controller and return `NotFound()`. On a successful DELETE, return `NoContent()`.

### [ ] B4: Lists in the DTOs are always empty
**Where:** `GetAll...`, `Get...ByID` and similar methods in `Infolariet.Infrastructure/Repository/*.cs`.

**What goes wrong:** `InfoPages`, `Quizzes`, `Questions`, `AnswerOptions`, `InfoSubPages` and `HiScoreEntries` come back as `[]`, because nothing uses `.Include(...)`. For now, the client pages work around this by calling the "by ID" endpoints, such as `GetQuestionsByQuizID`.

**Fix:** either remove the lists from the DTOs, or `.Include(...)` them. The second option depends on B5.

### [ ] B5: DTOs contain Domain entities
**Where:** `Infolariet.Shared/DTO/*.cs` (for example `List<InfoPage>` in `MainPageDTO`, and `List<AnswerOption>` in `QuestionDTO`).

**What goes wrong:**
- The client has to `@using Infolariet.Domain.Entity` to create a DTO.
- Once B4 is fixed and the lists get filled, JSON can loop forever (Quiz → MainPage → Quizzes → …).
- The entities have private constructors, so they can't be deserialized either.

**Fix:** use DTO lists, such as `List<QuizDTO>`, or remove the lists.

### [ ] B6: No authentication
**Where:** `AdminController.cs` is empty, and no endpoint has `[Authorize]`.

**What goes wrong:**
- Anyone can call POST, PUT and DELETE on all the data.
- `Admin.Password` isn't hashed (see the comment in `Admin.cs`).

**Fix:** add JWT login in `AdminController`, put `[Authorize]` on every endpoint except the GETs the kids' screens need, and hash the password.

---

## Client

### [ ] B7: The API address is hard-coded in every service
**Where:** `baseAPIURL = "https://localhost:9901/"` in all files in `Infolariet.Client/Services/`.

**Fix:** set `BaseAddress` on the `HttpClient` once in `Program.cs`, or read it from `appsettings.json`.

### [ ] B8: MainPageEdit saves the old title
**Where:** `Infolariet.Client/Pages/Admin/MainPageEdit.razor:12`.

**What goes wrong:**
- The button sends `mainPage` instead of `mainPage with { MainPageTitle = NewTitle }`, so the new title is never sent.
- The button has no text.
- The save also hits B1.

### [x] B9: Stations.razor doesn't compile
**Fixed (only fix on this branch):** fixed `showNewForm` and the missing fields, made the cards use the `MainPageDTO` fields (title, color, text), made `EditStation` navigate once to `admin/stationer/{ID}`, removed `StationCard` and added the form CSS. Marked `FIX B9`. B1–B8 and B10 are NOT fixed here, so saving a new station works, but its color is ignored (B2).

**Where:** `Infolariet.Client/Pages/Admin/Stations.razor`. Work in progress since the commit "working on stations".

**What goes wrong:**
- The markup still uses the old `StationCard` fields (`Color`, `Name`, `Icon`, …).
- `showNewForm`, `newTitle`, `newText`, `newColor` and `message` are missing.
- `@using Infolariet.Domain.Entity` is missing.
- `EditStation` navigates twice.

### [ ] B10: Duplicate admin pages
**Where:**
- `QuestionEdit.razor` (an empty stub) does the same job as `EditQuestion.razor`.
- `HomeEdit.razor` and `MainPageEdit.razor` do the same job as `Stations.razor` and `StationTheme.razor`.

**Fix:** agree with the group on which pages to keep, and delete the others.

---

## Missing in the database (not bugs, but blocks the UI)
- **Screens:** there's no `Screen` table, so `/admin/skaerme` can only show example data.
- **Settings:** there's no `Settings` table (idle timeout, read aloud, show high score), so `/admin/indstillinger` can't save.
- **Station icon and background:** there are no `Icon` or `Background` fields on `MainPage`, so `StationTheme` can't save them.

# Known bugs

This list was written after reviewing the API's create, read, update and delete code (December 2026). Each bug has an ID, such as `B1`, so commits can refer to it. Tick the box (`[x]`) when a bug is fixed, and write the ID in the commit message. Every change in the code is marked with a comment like `// FIX B1 (se bugs.md)`, so you can search for the ID to find all the places that were changed.

**How B1–B5 were tested:** the real controllers and repositories were run against EF's in-memory database. There were 17 checks covering POST, GET, PUT and DELETE, 404 for unknown IDs, child lists, and JSON without loops, and all passed. The Docker API must be rebuilt before it has the fixes.

---

## API

### [x] B1: PUT never saves (all 7 controllers)
**Fixed:** Every entity now has an `Update(...)` method (`Infolariet.Domain/Entity/*.cs`). Every controller's PUT fetches the row by ID, calls `Update`, awaits the save and returns `204`, or `404` when the ID doesn't exist. Every change is marked `// FIX B1` in the code. Mikkel fixed PUT in parallel (commit 070c3c7) by building a new object with the old ID. When merging, his `UpdateX`/`DTOToXUpdate` helpers were replaced by `entity.Update(...)`, because they dropped the color and image path. PUT for high scores stays switched off, as Mikkel decided.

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

### [x] B2: POST ignores some fields from the DTO
**Fixed:** The `DTOToX` mappers in `Infolariet.Shared/DTOMapper/` now call `Create(...)` and then `Update(...)`, so every field is saved. An empty image path or color keeps the default from `Create`, and a time of 0 seconds is ignored. Marked `// FIX B2`.

**Where:** `Infolariet.Shared/DTOMapper/*DTOMapper.cs` (the `DTOToX` methods).

**What goes wrong:**
- **MainPage:** the color and image are dropped. New stations are always `"forestgreen"` and get `images/jotchua.jpg`.
- **Question:** the time, points and image are dropped. New questions always get 30 seconds and 100 points.
- **Quiz, InfoPage, InfoSubPage:** the image path is dropped.

**Fix:** call the entity's `Update(...)` method from B1 right after `Create(...)` in the POST controller, so every field gets set.

### [x] B3: A wrong ID gives 500 instead of 404
**Fixed:** `GetXByIDAsync` returns `X?`, and repository deletes skip `null`. Controllers return `404` on GET, PUT and DELETE for an unknown ID, and DELETE returns `204` on success. Marked `// FIX B3`.

**Where:** `GetXByID` and `DeleteX` in all controllers and repositories. Example: `MainPageRepository.cs:34` and `:48`.

**What goes wrong:**
- On GET, `FindAsync` returns `null`, and the mapper crashes with a `NullReferenceException`.
- On DELETE, `Remove(null)` throws.

**Fix:** check for `null` in the controller and return `NotFound()`. On a successful DELETE, return `NoContent()`.

### [x] B4: Lists in the DTOs are always empty
**Fixed:** Repositories now `.Include(...)` one level of children: MainPage → InfoPages and Quizzes, Quiz → Questions and HiScoreEntries, Question → AnswerOptions, InfoPage → InfoSubPages. Grandchildren (e.g. a quiz's questions inside a MainPage) are still empty. Marked `// FIX B4`.

**Where:** `GetAll...`, `Get...ByID` and similar methods in `Infolariet.Infrastructure/Repository/*.cs`.

**What goes wrong:** `InfoPages`, `Quizzes`, `Questions`, `AnswerOptions`, `InfoSubPages` and `HiScoreEntries` come back as `[]`, because nothing uses `.Include(...)`. For now, the client pages work around this by calling the "by ID" endpoints, such as `GetQuestionsByQuizID`.

**Fix:** either remove the lists from the DTOs, or `.Include(...)` them. The second option depends on B5.

### [x] B5: DTOs contain Domain entities
**Fixed:** The DTO lists are now DTO types (`List<InfoPageDTO>`, `List<QuizDTO>`, `List<QuestionDTO>`, `List<AnswerOptionDTO>`, `List<HiScoreEntryDTO>`, `List<InfoSubPageDTO>`), and the mappers convert them. Marked `// FIX B5`.

**Where:** `Infolariet.Shared/DTO/*.cs` (for example `List<InfoPage>` in `MainPageDTO`, and `List<AnswerOption>` in `QuestionDTO`).

**What goes wrong:**
- The client has to `@using Infolariet.Domain.Entity` to create a DTO.
- Once B4 is fixed and the lists get filled, JSON can loop forever (Quiz → MainPage → Quizzes → …).
- The entities have private constructors, so they can't be deserialized either.

**Fix:** use DTO lists, such as `List<QuizDTO>`, or remove the lists.

### [x] B6: No authentication
**Fixed on `alpha`:** JWT login has been added.
- **Login:** `POST api/admin/login` in `AdminController` checks the username and hashed password and returns a token that lasts 8 hours. The code is in `Infolariet.API/Auth/`, and the settings are in the `Jwt` section of `appsettings.json`.
- **Protected endpoints:** every POST, PUT and DELETE has `[Authorize]`, except the high-score POST, which the kids' quiz uses. All GETs stay open.
- **Admin user:** the `Admin` entity now has `Username` and `PasswordHash` (hashed with `PasswordHasher`). Migration `AddAdminLogin` seeds one admin.
- **Login details:** username `admin`, password `admin123` (see `AdminConfiguration.cs`). Change them before going to production.
- **Client:** `AuthService` saves the token in sessionStorage and sends it with every request. `AdminLayout` sends you to the login page when you're not logged in, and "Log ud" logs you out.
- **Note:** the `Jwt:Key` in `appsettings.json` belongs in user secrets or an environment variable in production.

**Where:** `AdminController.cs` is empty, and no endpoint has `[Authorize]`.

**What goes wrong:**
- Anyone can call POST, PUT and DELETE on all the data.
- `Admin.Password` isn't hashed (see the comment in `Admin.cs`).

**Fix:** add JWT login in `AdminController`, put `[Authorize]` on every endpoint except the GETs the kids' screens need, and hash the password.

---

## Client

### [ ] B7: The API address is hard-coded in every service
**Rolled back on `alpha`:** each service keeps Mikkel's own `baseAPIURL = "https://localhost:9901/"`, as before. (The fix, with `HttpClient.BaseAddress` read from `wwwroot/appsettings.json`, is still on `NY-BRANCHE-3/12/26` and `admin-logik`.)

**Where:** `baseAPIURL = "https://localhost:9901/"` in all files in `Infolariet.Client/Services/`.

**Fix:** set `BaseAddress` on the `HttpClient` once in `Program.cs`, or read it from `appsettings.json`.

### [x] B8: MainPageEdit saves the old title
**Fixed:** by Mikkel in commit 070c3c7. `UpdateMainPageHandler()` builds a new DTO with `NewTitle` and `NewText`, and the button says "Gem ændringer". Marked `@* FIX B8 *@`.

**Where:** `Infolariet.Client/Pages/Admin/MainPageEdit.razor:12`.

**What goes wrong:**
- The button sends `mainPage` instead of `mainPage with { MainPageTitle = NewTitle }`, so the new title is never sent.
- The button has no text.
- The save also hits B1.

### [x] B9: Stations.razor doesn't compile
**Fixed:** Fixed the field names (`showNewForm` and the missing fields), switched the cards to the `MainPageDTO` fields, made `EditStation` navigate once to `admin/stationer/{ID}`, removed `StationCard` and added the form CSS. Each card now shows its number of quizzes and info pages. Marked `FIX B9`.

**Where:** `Infolariet.Client/Pages/Admin/Stations.razor`. Work in progress since the commit "working on stations".

**What goes wrong:**
- The markup still uses the old `StationCard` fields (`Color`, `Name`, `Icon`, …).
- `showNewForm`, `newTitle`, `newText`, `newColor` and `message` are missing.
- `@using Infolariet.Domain.Entity` is missing.
- `EditStation` navigates twice.

### [ ] B10: Duplicate admin pages (partly fixed)
**Partly fixed:** `QuestionEdit.razor` now redirects to `/admin/spoergsmaal/{id}` (marked `FIX B10`). `HomeEdit.razor` and `MainPageEdit.razor` are still there, because whether to delete them is a group decision.

**Where:**
- `QuestionEdit.razor` (an empty stub) does the same job as `EditQuestion.razor`.
- `HomeEdit.razor` and `MainPageEdit.razor` do the same job as `Stations.razor` and `StationTheme.razor`.

**Fix:** agree with the group on which pages to keep, and delete the others.

---

## Missing in the database (not bugs, but blocks the UI)
- **Screens:** there's no `Screen` table, so `/admin/skaerme` can only show example data.
- **Settings:** there's no `Settings` table (idle timeout, read aloud, show high score), so `/admin/indstillinger` can't save.
- **Station icon and background:** there are no `Icon` or `Background` fields on `MainPage`, so `StationTheme` can't save them.

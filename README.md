# dotNETBookStore

![Project entity relationship diagram](Pic.jpeg)

## Books task board

Our assignment is the **BOOKS** section of the diagram: `Book`, `Author`, `Genre`, and `BookGenre`. The **USERS** entities (`User`, `Role`, `UserRole`, `Status`) are included only to support login and have no CRUD pages; the other diagram sections are outside our scope.

The Books, Authors, and Genres CRUD flows are implemented and were manually checked by **@ElkhanAbbasov**, as reported on **November 28, 2026**. The checklist below separates that confirmation from remaining planned safeguards and checks. A successful build alone does not verify runtime behavior.

### To do

- [ ] **B04 — BookGenre uniqueness safeguard:** the join entity works with its inherited `Id` primary key, but a unique constraint on `(BookId, GenreId)` is not configured.
- [ ] **B07 — Page-count validation:** reject zero or negative `NumberOfPages` when supplied; the field is optional and currently has no positive-range annotation.

### In progress

Phase 2 (final phase), implemented and awaiting merge. Merge the pull requests in this order:

- [ ] **P01 — Phase 1 feedback:** `ValidateSelections` removed from the Books controller (#20).
- [ ] **P02 — Login tables:** user entities, `v2` migration, and seed users (#21).
- [ ] **P03 — Authentication:** cookie login, register, and logout (#22).
- [ ] **P04 — Authorization:** role rules for books, authors, and genres (#23).
- [ ] **P05 — Session:** Favorite Books page (#24).

To claim remaining work, move its unchecked item here and add your GitHub username, a new branch name, and a PR link. Mark it done after merge and verification.

### Done

- [x] **B01 — Book model:** diagram fields and navigation properties implemented.
- [x] **B02 — Author model:** identifier, first/last names, and books navigation implemented.
- [x] **B03 — Genre model:** identifier, required name, and book-genre navigation implemented.
- [x] **B04 — BookGenre entity:** book/genre foreign keys and navigation properties implemented; database uniqueness safeguard remains above.
- [x] **B05 — Relationships:** author-to-books and book-to-genres relationships represented in entities and the initial migration.
- [x] **B06 — Database setup:** SQLite connection, dependency injection, design-time context factory, initial migration, and seed routine implemented.
- [x] **B07 — Existing validation:** required fields, string limits, price range 0–100, author/genre selection checks, and form validation messages implemented. Positive page-count validation remains above.
- [x] **B08 — Authors CRUD:** service, controller, and list/details/create/edit/delete views implemented; manually checked by the owner.
- [x] **B09 — Genres CRUD:** service, controller, and list/details/create/edit/delete views implemented; manually checked by the owner.
- [x] **B10 — Books list and details:** service, controller, and views implemented; manually checked by the owner.
- [x] **B11 — Create and edit books:** author selection, genre multiselect, validation, and save/update flow implemented; manually checked by the owner.
- [x] **B12 — Delete books:** confirmation and service/controller deletion flow implemented; manually checked by the owner.
- [x] **B13 — Navigation:** Genres, Authors, and Books links and destination controllers/views implemented.
- [x] **B14 — CRUD and restart persistence verification:** @ElkhanAbbasov manually checked every CRUD flow and confirmed that saved data remains available after closing and reopening the application.
- [x] **B15 — Setup documentation:** database initialization and run instructions provided below.
- [x] Solution scaffold, assignment diagram, collaboration workflow, and coding-agent instructions included.

The remaining safeguards came from our planning checklist; confirm any additional submission requirements against the professor's instructions.

## Run locally

Prerequisites: the .NET 8 SDK and the EF Core 8 CLI tool. If `dotnet ef` is unavailable, install it once:

```bash
dotnet tool install --global dotnet-ef --version 8.0.34
```

From the repository root:

```bash
dotnet restore BookstoreMVC.sln
dotnet build BookstoreMVC.sln
cd BookstoreMVC
dotnet ef database update --project ../APP --startup-project .
dotnet run --launch-profile http
```

Open `http://localhost:5155`, then use **Genres**, **Authors**, and **Books** in the navigation. Log in as `admin` to create authors and genres before creating books.

Run database initialization and the application from the `BookstoreMVC` web-project directory so both use the same relative `DB.db` path. Local SQLite databases are generated and ignored by Git; migrations are committed.

After applying the migrations, visit `/SeedDb` once. It creates the roles, statuses, and users that login and register need. **It also replaces all existing records with the sample data.**

| User name | Password | Role |
|---|---|---|
| `admin` | `admin` | Admin |
| `user` | `user` | User |

## Access rules

| Page | Everyone | Logged-in users | Admin |
|---|---|---|---|
| Books, Authors | List | List, details | All operations |
| Genres | No access | No access | All operations |
| Favorite Books (session) | No access | Own list | Own list |

## Collaboration workflow

Every implementation, bug fix, or documentation change must start on a **new branch** created from the latest `main`. Use a separate branch for each task, and do not reuse branches from completed pull requests.

```bash
git switch main
git pull --ff-only origin main
git switch -c feature/your-task-name
```

Use descriptive names such as `feature/book-management`, `fix/book-validation`, or `docs/setup-guide`.

Commit and push your work to the task branch:

```bash
git add .
git commit -m "Describe your change"
git push -u origin feature/your-task-name
```

Open a pull request targeting `main`. Explain what you changed and how you tested it, and request review from **@ElkhanAbbasov**. Make any requested changes on the same task branch.

**Only @ElkhanAbbasov may merge pull requests into `main`.** All changes to `main` must go through a pull request. Collaborators must not push directly to `main` or merge pull requests.

After your pull request is merged, update your local `main` and create a new branch for your next task.

## Instructions for collaborators' coding agents

Copy this prompt into your coding agent before assigning a task:

```text
You are working in https://github.com/ElkhanAbbasov/.NETBookStore.

Follow these rules for every implementation, bug fix, or documentation change:

1. Read README.md and any applicable AGENTS.md instructions.
   Review the Books task board, compare it with the actual code and latest main,
   and check open PRs before deciding what is done or still missing. Do not redo
   completed work or duplicate a task another collaborator has already claimed.
2. Check the working tree before starting. Preserve existing uncommitted work.
3. Start each new task on a NEW branch created from the latest origin/main:
   git fetch origin
   git switch main
   git pull --ff-only origin main
   git switch -c feature/short-task-description

   Use feature/, fix/, or docs/ as appropriate. Never reuse a branch from a merged
   or closed PR. If uncommitted work prevents switching branches safely, resolve
   that with the collaborator before proceeding; never discard their work.

4. Implement the requested change, run relevant checks, and review your diff.
   Do not commit secrets, build output, or unrelated changes.
   Keep the README task board accurate as part of your change:
   - Move your task to In progress with your username and branch/PR link.
   - Check every requirement of that task against the code and relevant checks.
   - Keep incomplete or unverified tasks unchecked and describe what remains.
   - While your PR is open, record completed implementation as awaiting merge;
     do not mark it Done yet. After the owner merges it, reconcile the board
     through a follow-up PR if needed and tick [x] only for verified work on main.
   - Correct stale checklist entries when you have code or verification evidence;
     never tick tasks merely because a file exists or a commit was pushed.
5. Stage only files belonging to your task, commit with a descriptive message,
   and push:
   git add <changed-files>
   git commit -m "Describe the change"
   git push -u origin <your-branch>

6. Open a pull request targeting main. Explain:
   - What changed and why.
   - How you verified it.
   - Any known limitations.
   - Task IDs addressed, verification results, and remaining work from the board.

7. Request review from @ElkhanAbbasov. If GitHub does not allow a formal review
   request, mention the owner in your final report.
8. Address feedback by committing and pushing to the SAME branch while the PR
   remains open.
9. Never push directly to main, force-push main, merge a PR, or change repository
   protections. Only @ElkhanAbbasov may merge.
10. Finish by reporting the PR URL and verification results. Leave the PR open
    for the owner. Summarize what is done, what awaits merge, and what is left.
```

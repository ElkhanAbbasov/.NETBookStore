# dotNETBookStore

![Project entity relationship diagram](Pic.jpeg)

## Books task board

Our assignment is the **BOOKS** section of the diagram: `Book`, `Author`, `Genre`, and `BookGenre`. The professor handles the **USERS** section; it is outside this team's implementation scope. The other diagram sections are not part of our Books work.

This is a shared checklist board. Move a task from **To do** to **In progress** when you start it, add your GitHub username and branch/PR link, and move it to **Done** with `[x]` after it is merged into `main` and verified. Update this board in your task PR. Uncommitted local work does not count as done.

### To do

- [ ] **B14 — Verify the Books flow:** create/edit/delete records, test validation and relationships, and confirm data persists after restarting the app.
- [ ] **B15 — Setup documentation:** document database initialization and how collaborators can run the application.

### In progress

- [ ] **B13 — Navigation** — @ElkhanAbbasov — branch: `feature/bookstore-navigation`. Genres, Authors, and Books links added to the shared layout. Authors and Books controllers/pages still need implementation; those links currently return 404. Runtime navigation verification remains pending.
- [ ] **B10 — Books list and details** — @ElkhanAbbasov — branch: `feature/book-service`. `BookService.Query` projects book fields, author names, sorted genre names, and formatted values; controller/pages and runtime verification remain pending.
- [ ] **B11 — Create and edit books** — @ElkhanAbbasov — branch: `feature/book-service`. Service request mapping, duplicate-name checks, and genre replacement implemented; selection UI, controller validation, and database verification remain pending.
- [ ] **B12 — Delete books** — @ElkhanAbbasov — branch: `feature/book-service`. Service removes book-genre assignments and the book; confirmation UI and runtime verification that authors/genres remain intact are pending.
- [ ] **B08 — Authors CRUD** — @ElkhanAbbasov — branch: `feature/author-service`. `AuthorService` adds ordered queries with book responses, edit mapping, trimmed names, duplicate-name checks, and deletion protection for authors with books. Controller/pages and runtime database verification remain pending.
- [ ] **B09 — Genres CRUD** — @ElkhanAbbasov — branch: `feature/genres-crud-pages`. Service and controller with list, details, create, edit, and delete views implemented, including validation messages and anti-forgery checks. Runtime database verification remains pending. Deleting a genre currently cascades to its BookGenre assignments.
- [ ] **B07 — Validation** — @ElkhanAbbasov — branch: `feature/author-request`. Book and Genre request annotations merged in PR #8. Author request adds required first/last names with 3–25-character limits. Price range 0–5 and at least one genre are validated; positive page-count validation and form validation messages remain pending. Author response model added; service mapping and UI integration still pending.
- [ ] **B06 — Database setup** — @ElkhanAbbasov — branch: `feature/database-context` — PR: #7. Context, SQLite connection, dependency injection, design-time factory, seed routine, and initial migration added; awaiting merge and runtime database verification. Local `DB.db` files are generated and excluded from Git.
- [ ] **B01 — Book model** — @ElkhanAbbasov — branch: `feature/book-genre-models` — PR: #6. Diagram fields and navigation properties added; awaiting merge.
- [ ] **B02 — Author model** — @ElkhanAbbasov — branch: `feature/book-genre-models` — PR: #6. Inherits `Record`; required first/last names with 25-character limits and `Books` navigation implemented; awaiting merge.
- [ ] **B03 — Genre model** — @ElkhanAbbasov — branch: `feature/book-genre-models` — PR: #6. Required `Name` with a 25-character limit and `BookGenres` navigation added; awaiting merge.
- [ ] **B04 — BookGenre model** — @ElkhanAbbasov — branch: `feature/book-genre-models`. Join entity and navigation properties added; composite key or equivalent uniqueness configuration still pending.
- [ ] **B05 — Relationships** — @ElkhanAbbasov — branch: `feature/book-genre-models`. Book, Author, and Genre navigation added; EF Core configuration and database verification still pending.

Move your task here using this format:

```markdown
- [ ] **Bxx — Task title** — @your-username — branch: `feature/task-name` — PR: #number
```

### Done

- [x] Solution and project scaffold (`BookstoreMVC`, `APP`, and `CORE`).
- [x] Assignment diagram included in the README.
- [x] Collaboration workflow and coding-agent instructions documented.
- [x] `main` protected with pull requests and owner-only merges.

Implementation tasks above are the team's starting checklist based on the Books diagram. Adjust them if the professor provides additional requirements.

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
You are working in https://github.com/ElkhanAbbasov/dotNETBookStore.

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

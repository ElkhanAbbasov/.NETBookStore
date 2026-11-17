# dotNETBookStore

![Project entity relationship diagram](Pic.jpeg)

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
5. Stage only files belonging to your task, commit with a descriptive message,
   and push:
   git add <changed-files>
   git commit -m "Describe the change"
   git push -u origin <your-branch>

6. Open a pull request targeting main. Explain:
   - What changed and why.
   - How you verified it.
   - Any known limitations.

7. Request review from @ElkhanAbbasov. If GitHub does not allow a formal review
   request, mention the owner in your final report.
8. Address feedback by committing and pushing to the SAME branch while the PR
   remains open.
9. Never push directly to main, force-push main, merge a PR, or change repository
   protections. Only @ElkhanAbbasov may merge.
10. Finish by reporting the PR URL and verification results. Leave the PR open
    for the owner.
```

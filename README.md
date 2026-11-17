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

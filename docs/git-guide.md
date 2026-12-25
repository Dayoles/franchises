# Git workflow
Create an empty public repo on GitHub first.

    git init -b main
    git add .gitignore
    git commit -m "chore: initialize repository"
    git remote add origin https://github.com/<user>/franchises.git
    git push -u origin main

    git switch -c feature/franchise-module
    git add backend/src
    git commit -m "feat(api): add franchise, branch and product endpoints"
    git add backend/tests
    git commit -m "test(api): cover validations and stock flow"
    git add frontend
    git commit -m "feat(web): add franchise, branch and product screens"
    git add docker-compose.yml .env.example
    git commit -m "build: add docker compose setup"
    git add README.md docs
    git commit -m "docs: add readme and technical report"
    git push -u origin feature/franchise-module

Then open a Pull Request into `main`.

## PR description
**Title:** feat: franchise management module

**What:** REST API, React UI, tests, Docker and docs.

**How to test:** `docker compose up --build`, create franchise, branch and product, update stock.

**Checklist:** [ ] build passes [ ] tests pass [ ] no secrets committed

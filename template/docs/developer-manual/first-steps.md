# First Steps

This article covers what to do once, right after [[ product_name ]] was generated from the Angular web app and ASP.NET Core web API project template: turning it into a repository, publishing it on GitHub, and replacing what the template only provides as a placeholder. The message Copier shows after generating the project lists only the first of these steps. This article covers all of them, in the order they are best done in.

## Creating the Repository

The generated project is complete, but it is not a Git repository yet, and it has no lock files. Install the [tools](development-setup/installing-the-tools.md) first, then, in the root of the project:

```shell
git init --initial-branch=[[ default_branch ]]
npm install
dotnet restore "source/web-api/[[ product_name ]] Web API.slnx"
npm run build:web-api
npm run lint
```

This is the one time `npm install` is right. The template ships no `package-lock.json`, so `npm ci` has nothing to install from yet, and `npm install` resolves the pinned dependencies and writes the lock file. `dotnet restore` does the same for the `packages.lock.json` of every project of the web API. Every later install uses `npm ci` (see [dependency management](conventions/dependency-management.md)).

**Commit all of the lock files with the first commit.** From then on, the project installs with `npm ci`, so every developer gets exactly the locked versions.

Everything should pass right away: the build, the formatter, and the linters.

## Publishing It on GitHub

Create an empty repository on GitHub at <[[ repository_url ]]>, without a read me, a license, or a `.gitignore`, since the project brings its own. Then [set it up](development-setup/setting-up-github.md), with its labels and its repository settings, **before** the first push, so that the issue forms find the labels they preset.

Then push the project, and create the integration branch next to the default branch (see [Git workflow](conventions/git-workflow.md#the-branches)):

```shell
git remote add origin [[ repository_url ]]
git push --set-upstream origin [[ default_branch ]]
git switch --create [[ integration_branch ]]
git push --set-upstream origin [[ integration_branch ]]
```

## Setting up Visual Studio Code

Visual Studio Code is optional, but the repository ships a configuration for it. [Setting up Visual Studio Code](development-setup/setting-up-visual-studio-code.md) covers installing it and its extensions.

## Replacing the Placeholders

The template provides a few things that only exist so that the project works on day one. Replace them with the real thing:

- **The documentation.** The index of the [User Manual](../user-manual/README.md) only says what it is for. Rewrite it for the people who use [[ product_name ]].
- **The logo.** Every generated project ships a browser window with the Angular logo and C# in it as its mark, used in the read me. [Replacing the placeholder](logo-design.md#replacing-the-placeholder) lists the files and the steps.

## What to Read First

- [Architecture](architecture.md) — where things live in the repository, and how the web API is put together.
- [Contributing](contribution-guide.md) — the process every change goes through.
- [Conventions](conventions/README.md) — how the code, the documentation, and the Git history are written.
- [`AGENTS.md`](../../AGENTS.md) — the rules for AI assistants, and which article to read for which task.

## Related

- [Development setup](development-setup/README.md) — installing the tools, and setting up GitHub and Visual Studio Code.
- [Dependency management](conventions/dependency-management.md) — why the template ships no lock files.
- [Logo design](logo-design.md) — the logo that replaces the placeholder.

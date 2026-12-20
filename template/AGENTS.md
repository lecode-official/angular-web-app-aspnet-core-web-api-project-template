# AGENTS.md

Guidance for AI assistants working on [[ product_name ]]. Humans should read the [documentation](docs/README.md) too.

## What This Project Is

[[ product_description ]]

The repository holds the web API of [[ product_name ]], an ASP.NET Core solution, [`source/web-api/[[ product_name ]] Web API.slnx`](source/web-api/), with a host and one project per layer — controllers, services, repositories, and gateways — all targeting `[[ target_framework ]]` with nullable reference types and implicit usings enabled. The layer projects are still empty, so the host is the only code so far, and the web app is added to the repository as it is built.

Start from [docs/developer-manual/architecture.md](docs/developer-manual/architecture.md).

## Golden Rules

- **Match the surrounding code and the documented conventions** ([docs/developer-manual/conventions/](docs/developer-manual/conventions/README.md)).
- **Formatting is owned by dprint** ([docs/developer-manual/tooling/formatting-dprint.md](docs/developer-manual/tooling/formatting-dprint.md)), which covers C#, XML (including `.csproj` and `.slnx`), Markdown, JSON, YAML, and TOML. Run `npm run format` before finishing. The Roslyn plugin drives whitespace only.
- **Run `npm run lint` and `npm run build:web-api` before finishing.** The docs and this file are Markdown and are linted too.
- **Respect the layers of the web API.** Each layer only talks to the one below it, the services own the interfaces of the repositories they need, and the host is the only composition root ([docs/developer-manual/architecture.md](docs/developer-manual/architecture.md)).
- **C# structure**: an empty first line, file-scoped namespaces, `#region` blocks on every type in the documented order, an XML documentation comment on **every member, including `private` ones**, `<inheritdoc/>` where a member implements or overrides, `sealed` classes by default, explicit `this.` on member access, expression-bodied members where the implementation is a single expression, and `camelCase` private fields with no underscore. Full detail: [C# style](docs/developer-manual/conventions/csharp-style.md).
- **Nullable reference types and implicit usings are enabled everywhere.** Write genuinely null-safe code rather than silencing the compiler with `!`. A `!` that is genuinely needed carries a `// !` justification comment ([C# style](docs/developer-manual/conventions/csharp-style.md#nullability-and-implicit-usings)).
- **Markdown headings are title case** at every level, in every file ([docs/developer-manual/conventions/markdown-style.md](docs/developer-manual/conventions/markdown-style.md)). Preserve the real casing of code spans, brand names (`dprint`), and acronyms.
- **No comments in Markdown files.** A Markdown file has to read well without a renderer, so it never contains an HTML comment (`<!-- -->`). An explanation belongs in the prose, or in the article about the thing it explains ([docs/developer-manual/conventions/markdown-style.md](docs/developer-manual/conventions/markdown-style.md#no-comments)).
- **Wrap code in backticks** in prose everywhere — the docs, this file, and commit messages. XML documentation comments are the one exception: they are XML, not Markdown, so use `<see cref="..."/>` for identifiers and `<c>` for code instead.
- **Prose uses periods, not semicolons.** In prose — the docs, XML documentation comments, this file — end each sentence with a period rather than joining two with a semicolon. Plain `//` comments do the reverse: sentences are separated by semicolons and the last one takes no terminal punctuation.
- **No line exceeds 150 characters, and none stops short of it either** — comments, documentation comments, and split string literals are filled up to the limit and broken only when the next word does not fit ([docs/developer-manual/conventions/line-length.md](docs/developer-manual/conventions/line-length.md)). Markdown is exempt: never hard-wrap prose.
- **Files and directories are kebab-case**, except well-known and tool-mandated names. Inside a C# project's own source tree they switch to PascalCase, one type per file. A project file is named after the project's root namespace, and a solution file after the product and the part of the product it holds ([docs/developer-manual/conventions/file-and-naming-conventions.md](docs/developer-manual/conventions/file-and-naming-conventions.md)).
- **Every dependency is pinned to an exact version — never a range.** Package versions live in `Directory.Packages.props` (Central Package Management), never in a project file. Every project sets `RestorePackagesWithLockFile`, so a package change must be followed by `dotnet restore`, and a change to `package.json` by `npm install`, and the resulting lock files committed alongside it ([docs/developer-manual/conventions/dependency-management.md](docs/developer-manual/conventions/dependency-management.md)).
- **Raise the version before opening a pull request**, in the `"version"` field of `package.json`, and add the release to `CHANGELOG.md` ([docs/developer-manual/conventions/versioning.md](docs/developer-manual/conventions/versioning.md)).
- **Write commit messages by the rules** ([docs/developer-manual/conventions/commit-messages.md](docs/developer-manual/conventions/commit-messages.md)) — the 50/72 rule, a title-cased, past-tense subject, and a prose body. State whether AI was involved and, if it was, what exactly the AI did. When you did any of the work, add a co-author trailer with your tool's no-reply address that names the exact model and version you are, not just the product, for example:

  ```text
  Co-Authored-By: Claude Opus 5.5 Medium <noreply@anthropic.com>
  ```

- **Never run a Git command that changes state or history unless asked for that exact thing** — `git commit`, `git push`, `git tag`, `git rebase`, `git reset`, `git cherry-pick`, and `git add`/`git restore --staged` alike. Edit the files and stop. Each instruction authorizes only itself: "write a commit message" means write it and stop, so the user can review it before anything is committed, and "commit this" does not authorize a push ([docs/developer-manual/conventions/git-workflow.md](docs/developer-manual/conventions/git-workflow.md)).
- **"Start the next issue" and "finish the issue" each name a whole sequence.** The first picks the issue, skipping and reporting one that is assigned to someone else, assigns it, creates and checks out its linked branch, implements it, and writes the commit message. The second commits, pushes, opens the pull request, assigns it to the user, merges it once its checks pass, closes the issue, and deletes the branch. Both are spelled out in [docs/developer-manual/conventions/git-workflow.md](docs/developer-manual/conventions/git-workflow.md#ask-for-the-thing-you-want).
- **The staging area is the user's review record**, not a step on the way to a commit. Staging or unstaging on their behalf destroys it.
- **Delegating to subagents is pre-approved.** [`.claude/settings.json`](.claude/settings.json) allows the agent tool by default, so use one whenever a task genuinely benefits from parallel or isolated work, without asking first.

## When Working on X, Read Y

- **Repository layout, the layers and modules of the web API, the solution, the projects** → [docs/developer-manual/architecture.md](docs/developer-manual/architecture.md).
- **C# source code** → [docs/developer-manual/conventions/csharp-style.md](docs/developer-manual/conventions/csharp-style.md) and [comments and documentation comments](docs/developer-manual/conventions/comments-and-documentation.md).
- **Setting up a freshly generated project, or replacing the placeholder documentation and logo** → [docs/developer-manual/first-steps.md](docs/developer-manual/first-steps.md).
- **Installing the SDK, Node.js, Betterleaks, `jq`, or the editor** → [docs/developer-manual/development-setup/installing-the-tools.md](docs/developer-manual/development-setup/installing-the-tools.md) and [setting up Visual Studio Code](docs/developer-manual/development-setup/setting-up-visual-studio-code.md).
- **The labels or the repository settings, and the scripts that set them up** → [docs/developer-manual/development-setup/setting-up-github.md](docs/developer-manual/development-setup/setting-up-github.md).
- **Linting, formatting, spell checking, secret scanning, editor setup** → [docs/developer-manual/tooling/](docs/developer-manual/tooling/README.md).
- **The Claude Code hooks that run after you edit a file** → [docs/developer-manual/tooling/claude-code-hooks.md](docs/developer-manual/tooling/claude-code-hooks.md).
- **The logo and the brand assets in `design/`, or the static files in `docs/assets/`** → [docs/developer-manual/logo-design.md](docs/developer-manual/logo-design.md) and [docs/assets/README.md](docs/assets/README.md).
- **Markdown and documentation style** → [docs/developer-manual/conventions/markdown-style.md](docs/developer-manual/conventions/markdown-style.md).
- **Line length, or filling a comment or a split string literal to the limit** → [docs/developer-manual/conventions/line-length.md](docs/developer-manual/conventions/line-length.md).
- **Naming a new file or directory** → [docs/developer-manual/conventions/file-and-naming-conventions.md](docs/developer-manual/conventions/file-and-naming-conventions.md).
- **Adding or upgrading a dependency** → [docs/developer-manual/conventions/dependency-management.md](docs/developer-manual/conventions/dependency-management.md).
- **Writing commit messages** → [docs/developer-manual/conventions/commit-messages.md](docs/developer-manual/conventions/commit-messages.md).
- **Preparing or making a release: the release issue, the release branch, and the release pull request** → [docs/developer-manual/conventions/github-workflow.md](docs/developer-manual/conventions/github-workflow.md#releases).
- **Releasing, the release tags, or raising the version** → [docs/developer-manual/conventions/versioning.md](docs/developer-manual/conventions/versioning.md).
- **Writing a changelog entry, or the date of an unreleased version** → [docs/developer-manual/conventions/changelog-entries.md](docs/developer-manual/conventions/changelog-entries.md).
- **Branches, branch names, committing, pushing, rebasing, or anything else touching Git** → [docs/developer-manual/conventions/git-workflow.md](docs/developer-manual/conventions/git-workflow.md).
- **Issues, their titles, labels, milestones, the issue forms, pull requests, the pull request template, merging a pull request, or GitHub Releases** → [docs/developer-manual/conventions/github-workflow.md](docs/developer-manual/conventions/github-workflow.md).
- **A formatting-only commit, or `.git-blame-ignore-revs`** → [docs/developer-manual/conventions/git-blame.md](docs/developer-manual/conventions/git-blame.md).
- **Opening an issue, submitting a pull request, the AI-contribution policy** → [CONTRIBUTING.md](CONTRIBUTING.md).
- **How people use [[ product_name ]]** → [docs/user-manual/](docs/user-manual/README.md).

## Conventions in Brief

Files start with an empty line, use file-scoped namespaces, and always group members into `#region` blocks (`Constructors`, `Private Fields`, `Public Methods`, and so on), even in small files, ordered constructors, constants, fields, properties, methods, then interface implementations — with no access modifier in an interface-implementation region's name. Every member, including `private` ones, is documented with XML comments that explain *why*, not just what, and marks up keywords like `null` or `sealed` with `<see langword="..."/>`. Sealed types compose the framework types they wrap instead of inheriting from them. Markdown headings are title case everywhere, code is wrapped in backticks, and prose ends sentences with periods. Plain code comments do the reverse, and every comment is filled to the line limit. Full detail: [docs/developer-manual/conventions/](docs/developer-manual/conventions/README.md).

## Keep the Documentation up to Date

**This is important.** Whenever you change, add, remove, or discover something about the project, update the relevant [`docs/`](docs/README.md) article **and** this `AGENTS.md` in the same change:

- Keep the "When Working on X" routing table above accurate.
- Keep the indexes accurate — every article must be listed. An article is listed in the index of its manual, the [Developer Manual index](docs/developer-manual/README.md) or the [User Manual index](docs/user-manual/README.md), and an article in the development setup, tooling, or conventions section also in that section's index, [development setup](docs/developer-manual/development-setup/README.md), [tooling](docs/developer-manual/tooling/README.md), or [conventions](docs/developer-manual/conventions/README.md). The [documentation index](docs/README.md) lists only the two manuals.
- A change to what people who use [[ product_name ]] see updates the User Manual, not only the Developer Manual (how the codebase itself is built) — the two serve different audiences, and the same change often needs a separate edit to each.
- If a change introduces a topic that does not fit an existing article, add a new small, single-topic article, link it from the relevant index, and reference it here if relevant.
- If a change invalidates something a doc says, fix the doc — do not leave it stale.

Treat the docs as part of the code: a change is not done until the docs and this file reflect it.

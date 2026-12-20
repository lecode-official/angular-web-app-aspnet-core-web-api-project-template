# AGENTS.md

Guidance for AI assistants working on this Copier template. Humans should read the [documentation](docs/README.md) too.

## What This Project Is

This repository is a [Copier](https://copier.readthedocs.io/) template that generates full-stack web apps with an Angular frontend and an ASP.NET Core web API. It is **not** itself a web app, and it is not a renderable project either — it is split in two:

- **The root** — `copier.yml`, this file, [`README.md`](README.md), the community files ([`CONTRIBUTING.md`](CONTRIBUTING.md), [`CODE_OF_CONDUCT.md`](CODE_OF_CONDUCT.md), [`SECURITY.md`](SECURITY.md), [`CONTRIBUTORS.md`](CONTRIBUTORS.md)), [`docs/`](docs/README.md), [`licenses/`](licenses/), [`scripts/`](scripts/), and the linter configuration that checks *these* files. None of it is ever copied into a generated project.
- **[`template/`](template/)** — the template body. `copier.yml` sets `_subdirectory: template`, so this is the only directory Copier walks.

Start from [docs/project-template/template-structure.md](docs/project-template/template-structure.md). That split is the single most important thing to understand before changing anything here.

The template is kept in sync with the other project templates of its author, as described in [keep in sync with the other templates](#keep-in-sync-with-the-other-templates).

## Golden Rules

- **Know which side of the split you are editing.** A change under `template/` changes every project generated from now on. A change at the root changes only this repository. Confusing the two is the mistake to watch for.
- **The delimiters are remapped**: `[[ expression ]]`, `[% block %]`, `[# comment #]`. Plain `{{ }}` is literal text in a template file, which is what lets the Angular templates keep their interpolations, and the GitHub Actions workflows their `${{ … }}` expressions, unescaped ([docs/project-template/authoring.md](docs/project-template/authoring.md)).
- **Never add an `[% if false %]` block.** It is the workaround this layout exists to remove — documentation about the template belongs at the root, not hidden inside the body. `grep -rn "if false" template/` returning nothing is a check worth keeping.
- **Never introduce an unsafe feature.** `_tasks`, `_migrations` and `_jinja_extensions` all force every consumer to render with `--trust`. The license handling deliberately uses a Jinja `include` instead, precisely to avoid that ([docs/project-template/licensing.md](docs/project-template/licensing.md)). If `copier copy` starts demanding `--trust`, something regressed.
- **Follow the conventions of the side you are on.** Root files follow [docs/conventions/](docs/conventions/README.md). Body files follow the generated project's own [conventions](template/docs/developer-manual/conventions/README.md) to the letter, plus what [docs/conventions/](docs/conventions/README.md) adds about writing them as templates.
- **Verify by rendering, not only by linting.** No linter in this repository checks the body, and no hook fires when you edit it. The `Tests` workflow renders it, but only after a push, so render locally first. A file can be valid as a template and broken once rendered ([docs/conventions/testing.md](docs/conventions/testing.md)).
- **Run `npm run lint` before finishing.** It checks this repository's own files, not the body's.
- **Never run a Git command that changes state or history unless asked for that exact thing** — `git commit`, `git push`, `git rebase`, `git reset`, `git tag`, and `git add`/`git restore --staged`/`git mv`/`git rm` alike. Edit the files and stop. Each instruction authorizes only itself, and the staging area is the user's review record ([docs/conventions/git-workflow.md](docs/conventions/git-workflow.md)).
- **"Start the next issue" and "finish the issue" each name a whole sequence.** The first picks the issue, skipping and reporting one that is assigned to someone else, assigns it, creates and checks out its linked branch, implements it, and writes the commit message. The second commits, pushes, opens the pull request, assigns it to the user, merges it once its checks pass, closes the issue, and deletes the branch. Both are spelled out in [docs/conventions/git-workflow.md](docs/conventions/git-workflow.md#ask-for-the-thing-you-want).
- **Write commit messages by the rules** in [docs/conventions/commit-messages.md](docs/conventions/commit-messages.md), including what any AI involvement actually did and a co-author trailer that names the exact model and version, not just the product.

## When Working on X, Read Y

- **The two-level layout, or anything about how Copier walks this repository** → [docs/project-template/template-structure.md](docs/project-template/template-structure.md).
- **Adding, changing, or removing a question or its validator** → [docs/project-template/questions.md](docs/project-template/questions.md).
- **The generated project's placeholder logo, or the attribution of the Angular logo in it** → [docs/project-template/licensing.md](docs/project-template/licensing.md#the-angular-logo-in-the-placeholder-logo) and [template/docs/developer-manual/logo-design.md](template/docs/developer-manual/logo-design.md).
- **Anything touching `LICENSE` or `licenses/`** → [docs/project-template/licensing.md](docs/project-template/licensing.md). Check its table before substituting anything into a license text.
- **Adding a file to the body, or verifying a change** → [docs/project-template/authoring.md](docs/project-template/authoring.md) and [docs/conventions/testing.md](docs/conventions/testing.md).
- **What a consumer does with the template, the files an update leaves alone, or the messages after copying and updating** → [docs/project-template/rendering-and-updating.md](docs/project-template/rendering-and-updating.md).
- **What a project does by hand when it updates to a release** → [docs/project-template/migration-guide.md](docs/project-template/migration-guide.md).
- **The template's own continuous integration, `.github/workflows/linters.yml`, `.github/workflows/tests.yml`, `.github/workflows/pull-requests.yml`, `.github/workflows/dependabot-security-updates.yml`, and `.github/workflows/release.yml`** → [docs/conventions/testing.md](docs/conventions/testing.md#continuous-integration).
- **Dependabot, keeping the root's and the body's tools in step with each other, or the Copier version the workflow pins** → [docs/conventions/dependency-management.md](docs/conventions/dependency-management.md).
- **C# in the body, and placeholders in code** → [docs/conventions/csharp-style.md](docs/conventions/csharp-style.md).
- **Comments, or deciding where an explanation belongs** → [docs/conventions/comments-and-documentation.md](docs/conventions/comments-and-documentation.md).
- **Markdown, including placeholders in body Markdown and tables** → [docs/conventions/markdown-style.md](docs/conventions/markdown-style.md).
- **Line length, or a placeholder that changes a line's width** → [docs/conventions/line-length.md](docs/conventions/line-length.md).
- **Naming a file or directory, or putting a placeholder in a path** → [docs/conventions/file-and-naming-conventions.md](docs/conventions/file-and-naming-conventions.md).
- **Writing commit or tag messages** → [docs/conventions/commit-messages.md](docs/conventions/commit-messages.md).
- **Branches, branch names, rebasing, committing, staging, tagging, or anything else touching Git** → [docs/conventions/git-workflow.md](docs/conventions/git-workflow.md).
- **Issues, their titles, labels, milestones, the issue forms, pull requests, the pull request template, merging a pull request, or GitHub Releases** → [docs/conventions/github-workflow.md](docs/conventions/github-workflow.md).
- **Preparing or making a release: the release issue, the release branch, and the release pull request** → [docs/conventions/github-workflow.md](docs/conventions/github-workflow.md#releases).
- **Releasing a template version: the version number, the tag, the GitHub Release, the `Release` workflow, and `.github/scripts/prepare-release.py`** → [docs/conventions/versioning.md](docs/conventions/versioning.md).
- **Writing a changelog entry, or the date of an unreleased version** → [docs/conventions/changelog-entries.md](docs/conventions/changelog-entries.md).
- **Adding or upgrading a dependency, at the root or in the body** → [docs/conventions/dependency-management.md](docs/conventions/dependency-management.md).
- **Installing what working on the template needs** → [docs/development-setup/installing-the-tools.md](docs/development-setup/installing-the-tools.md).
- **The labels, the repository settings, or the branch protection on GitHub, and the scripts that create them** → [docs/development-setup/setting-up-github.md](docs/development-setup/setting-up-github.md).
- **Installing Visual Studio Code and its extensions** → [docs/development-setup/setting-up-visual-studio-code.md](docs/development-setup/setting-up-visual-studio-code.md).
- **Formatting, linting, spell checking, secret scanning, or the editor setup** → [docs/tooling/](docs/tooling/README.md).
- **The Claude Code hooks, at the root or in the body** → [docs/tooling/claude-code-hooks.md](docs/tooling/claude-code-hooks.md).
- **The conventions the *generated* project follows** → [template/docs/developer-manual/](template/docs/developer-manual/README.md). Those are the rules for the code the template emits, and they are what a change to `template/` has to keep satisfying.

## Keep the Documentation up to Date

**This is important.** A change here is not done until the documentation reflects it:

- The documentation describes the template as it is, not as it is planned.
- A new or changed question, default, or validator updates the tables in [docs/project-template/questions.md](docs/project-template/questions.md), including its validation rule and what it feeds. A new SDK release raises the `dotnet_sdk_version` default and the bands in its help, and the SDK versions in the render matrix of `.github/workflows/tests.yml`.
- A new license updates the table in [docs/project-template/licensing.md](docs/project-template/licensing.md) **and** `scripts/refresh-licenses.py`, and gets an entry in the render matrix of `.github/workflows/tests.yml`.
- A renamed job that a ruleset requires (`Lint Template Repository`, `Tests Passed`, `Check Source Branch`) updates the branch protection script in [docs/development-setup/setting-up-github.md](docs/development-setup/setting-up-github.md#branch-protection).
- A change that a generated project has to carry over by hand, such as a change to the read me, to the logo, or to another file the template only creates, adds a hint to `_message_after_update` in `copier.yml` and a step to the release's section of [docs/project-template/migration-guide.md](docs/project-template/migration-guide.md), as [writing the update message](docs/project-template/rendering-and-updating.md#writing-the-update-message) describes.
- A new or changed `_exclude` pattern that only applies to an update updates the list in [docs/project-template/rendering-and-updating.md](docs/project-template/rendering-and-updating.md#files-the-template-only-creates).
- A change to a Dependabot configuration updates [docs/conventions/dependency-management.md](docs/conventions/dependency-management.md). A new ecosystem in a Dependabot configuration gets its own `Dependabot:` label, in both the GitHub workflow article and the label script of the development setup.
- A new article under `template/docs/` is listed in two places, both hand-maintained: the generated project's documentation index, and its section index.
- A new article at the root goes into the section directory under `docs/` it belongs to, and is listed in [docs/README.md](docs/README.md) and in that section's `README.md`. A new section, and a new article in the project template section, is also listed in [README.md](README.md).
- A new route to an article updates the "When Working on X" list above.

Treat the docs as part of the template: a change is not done until they reflect it.

## Keep in Sync With the Other Templates

This template is one of several project templates that are developed side by side and kept in sync with each other, so that every project generated from any of them works the same way. They share their conventions, their tooling, and much of their documentation. The other templates are:

- [C# library project template](https://github.com/lecode-official/csharp-library-project-template)

Keeping them in sync follows these rules:

- **Everything general is synchronized.** Conventions, tooling, configuration, and documentation that are not specific to one template are the same in all of them. They are copied verbatim wherever possible, and adapted only where they have to be. A general change here is carried over to the other templates, and a general change in one of them is carried over here.
- **The tools run in the same versions.** The npm packages, the dprint plugins, Betterleaks, Node.js, and the pins of `scripts/refresh-licenses.py` are the same in all of the templates, on both sides of the split, and they are raised together, so that a linter never lets one template pass what another one rejects.
- **A change that adds something another template already has brings it over**, such as the generated project's tooling or the continuous integration, together with its documentation, verbatim wherever it applies, and with the links and the routes above that point to it.
- **A general problem or feature gets an issue in every template it applies to.** When a bug report or a feature request here would apply to another template too, open the issue for it in that template's repository as well, at the same time, and link the issues to each other.
- **Mention the other templates only here and in the issues.** The documentation is also read by developers who use this template, and an article about another template would only confuse them, while this file is read by AI assistants alone. So the documentation, the comments, the changelog, the commit messages, and the pull requests never refer to the other templates, unless there is a very good reason. An issue may, and it says clearly what is copied from another template and what is adapted.

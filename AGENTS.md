# AGENTS.md

Guidance for AI assistants working on this Copier template.

## What This Project Is

This repository is a [Copier](https://copier.readthedocs.io/) template that generates full-stack web apps with an Angular frontend and an ASP.NET Core web API. It is **not** itself a web app, and it is not a renderable project either — it is split in two:

- **The root** — `copier.yml`, this file, [`README.md`](README.md), the community files ([`CONTRIBUTING.md`](CONTRIBUTING.md), [`CODE_OF_CONDUCT.md`](CODE_OF_CONDUCT.md), [`SECURITY.md`](SECURITY.md), [`CONTRIBUTORS.md`](CONTRIBUTORS.md)), and the linter configuration that checks *these* files. None of it is ever copied into a generated project.
- **[`template/`](template/)** — the template body. `copier.yml` sets `_subdirectory: template`, so this is the only directory Copier walks.

That split is the single most important thing to understand before changing anything here.

The template is kept in step with the [C# library project template](https://github.com/lecode-official/csharp-library-project-template), which it shares its conventions, its tooling, and much of its documentation with. Whatever is not specific to C# libraries is copied from there verbatim, and only adapted where it has to be.

## Golden Rules

- **Know which side of the split you are editing.** A change under `template/` changes every project generated from now on. A change at the root changes only this repository. Confusing the two is the mistake to watch for.
- **The delimiters are remapped**: `[[ expression ]]`, `[% block %]`, `[# comment #]`. Plain `{{ }}` is literal text in a template file, which is what lets the Angular templates keep their interpolations, and the GitHub Actions workflows their `${{ … }}` expressions, unescaped.
- **Never add an `[% if false %]` block.** It is the workaround this layout exists to remove — documentation about the template belongs at the root, not hidden inside the body. `grep -rn "if false" template/` returning nothing is a check worth keeping.
- **Never introduce an unsafe feature.** `_tasks`, `_migrations` and `_jinja_extensions` all force every consumer to render with `--trust`. If `copier copy` starts demanding `--trust`, something regressed.
- **Follow the conventions of the side you are on.** Root files follow the conventions of this repository. Body files follow the generated project's own conventions to the letter, plus what the root conventions add about writing them as templates.
- **Verify by rendering, not only by linting.** No linter in this repository checks the body, and no hook fires when you edit it. A file can be valid as a template and broken once rendered.
- **Run `npm run lint` before finishing.** It checks this repository's own files, not the body's.
- **Never run a Git command that changes state or history unless asked for that exact thing** — `git commit`, `git push`, `git rebase`, `git reset`, `git tag`, and `git add`/`git restore --staged`/`git mv`/`git rm` alike. Edit the files and stop. Each instruction authorizes only itself, and the staging area is the user's review record.
- **"Start the next issue" and "finish the issue" each name a whole sequence.** The first picks the issue, skipping and reporting one that is assigned to someone else, assigns it, creates and checks out its linked branch, implements it, and writes the commit message. The second commits, pushes, opens the pull request, assigns it to the user, merges it once its checks pass, closes the issue, and deletes the branch.
- **Write commit messages by the rules** of the 50/72 rule, a title-cased subject in the past tense, and a body that explains why, including what any AI involvement actually did and a co-author trailer that names the exact model and version, not just the product.

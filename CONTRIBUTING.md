# Contributing to the Angular Web App and ASP.NET Core Web API Project Template

Thanks for your interest in contributing. This document covers the process. The template is split between the root of this repository and the template body in `template/`, and every change has to respect that split (see [`AGENTS.md`](AGENTS.md)).

All participation is governed by the [Code of Conduct](CODE_OF_CONDUCT.md). Security vulnerabilities are handled separately — see [`SECURITY.md`](SECURITY.md) instead of filing a public issue.

## Open an Issue First

Before forking the repository and starting work, open an issue describing what you want to do, with the bug report or the feature request form that GitHub offers. This aligns your idea with where the template is already headed, and it can save you from doing work that overlaps with something already planned. A change to the template body reaches every project generated from it, so a new tool, question, or convention is worth discussing before it is built.

## Fork, Branch, and Pull Request

Fork the repository and work on a feature or fix branch, named `feature/` or `fix/` followed by a short description in lowercase words separated by hyphens. Pull requests are always welcome once the corresponding issue has been discussed. Its description starts from the pull request template, which asks for what changed and why, the disclosure of any AI involvement, and the issue it resolves. To help the pull request merge quickly:

- **Follow the conventions of the side you change.** Root files follow the conventions of this repository. Files in the template body follow the generated project's own conventions, plus what the root conventions add about writing them as templates.
- **Keep the documentation in step.** A new question, file, or convention is not done until the articles that describe it are updated, which applies to human contributors just as much as to AI assistants.
- **Verify the change by rendering the template**, not only by linting it. Render a project, then run its linters, its builds, and its tests. A file can be valid as a template and broken once rendered.
- **Run `npm run lint` before opening the pull request.** It checks this repository's own files.
- **Write commit messages by the template's rules**, including whether the change affects projects generated from the template.

## Using AI to Contribute

Using AI tools to help write a contribution is fine, but two rules apply, without exception:

- **Disclose it.** Say in the pull request description, and in the commit messages themselves, whether AI was involved and what exactly it did — the same rule that governs every commit to this repository. An undisclosed AI contribution is treated as a violation of this policy, not as a neutral omission.
- **Review it yourself, fully, before submitting.** You are responsible for every line of a contribution as if you had written it by hand: you have to understand it, be able to explain and defend it, and have actually rendered the template and run the relevant linters, builds, and tests against it. AI is a tool you use, not a substitute for that responsibility.

A pull request that is raw, unreviewed AI output — one the contributor cannot explain or has not verified — **will be rejected**, disclosed or not. This is not about rejecting AI assistance, it is about rejecting contributions nobody has actually taken responsibility for.

## Update the Template's Records

A pull request that adds a contribution is expected to also update the records that track the template's history:

- **[`CONTRIBUTORS.md`](CONTRIBUTORS.md)** — add yourself, in alphabetical order, if this is your first contribution. You may use your real name or a pseudonym, and you may link to your profile.
- **[`CHANGELOG.md`](CHANGELOG.md)** — document what changed, under the version it will ship in, from the point of view of a consumer deciding whether to run `copier update`.
- **`docs/`** — if your change affects how the template is used, rendered, or worked on, update or add the relevant article. A new article goes into the section it belongs to and is listed in the documentation index and in its section's index.

## Licensing of Contributions

The template is licensed under the MIT license (see [`LICENSE`](LICENSE)). By contributing, you agree that your contribution is licensed under the same terms. This is not legal advice — read the [license file](LICENSE) for the actual terms.

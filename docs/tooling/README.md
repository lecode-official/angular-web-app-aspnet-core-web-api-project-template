# Tooling

This section covers the tools used to work on the template: the formatter, the linters, the secret scanner, the editor setup, and the Claude Code hooks. Each article covers the tool as this repository configures it for its own files, and how the same tool reaches the template body.

1. [Visual Studio Code Integration](editor-integration.md)
2. [Code Formatting (dprint)](formatting-dprint.md)
3. [Markdown Linting (MarkdownLint)](linting-markdownlint.md)
4. [Spell Checking (CSpell)](spell-checking-cspell.md)
5. [Secret Scanning (Betterleaks)](secret-scanning-betterleaks.md)
6. [Claude Code Hooks](claude-code-hooks.md)

Installing the tools is covered by the [development setup](../development-setup/README.md).

## Two Configurations for Every Tool

Every tool here exists twice, once for each side of the [split](../project-template/template-structure.md):

- **The root's configuration** checks the template's own files, though not every tool checks all of them. dprint formats and checks every Markdown, JSON, YAML and TOML file, the configuration files themselves included. MarkdownLint checks the Markdown: the articles under `docs/`, `README.md`, `AGENTS.md` and `CHANGELOG.md`. CSpell checks only the Markdown, `copier.yml` and the scripts. Betterleaks scans every file but the ones Git ignores, and, unlike the others, the body too (see [Betterleaks](secret-scanning-betterleaks.md#the-roots-configuration)). The configuration lives at the root: [`dprint.json`](../../dprint.json), [`.markdownlint.yml`](../../.markdownlint.yml), [`.markdownlint-cli2.yaml`](../../.markdownlint-cli2.yaml), [`.cspell.json`](../../.cspell.json) and [`.betterleaks.toml`](../../.betterleaks.toml), except for [`.github/.markdownlint.yml`](../../.github/.markdownlint.yml), which extends the root's MarkdownLint configuration for the pull request template (see [MarkdownLint](linting-markdownlint.md#the-pull-request-template)).
- **The body's configuration** is a template file like any other. It checks the generated project, and only ever runs in a render. It lives where the generated project expects it, at the root of the body: `template/dprint.json`, `template/.cspell.json`, `template/.markdownlint.yml`, `template/.markdownlint-cli2.yaml`, `template/.github/.markdownlint.yml`, `template/.betterleaks.toml`, the editor setup in `template/.vscode/`, and the hooks in `template/.claude/settings.json`.

Every root configuration but Betterleaks' excludes `template/`, because the files in it are Jinja templates rather than valid documents of their own type, and `licenses/`, because those texts are verbatim copies that must never be touched. So apart from the secret scan, no tool in this repository checks the body. A render does (see [testing](../conventions/testing.md)).

Formatting and linting are kept separate: **dprint owns all formatting, and the linters only check quality.** No lint rule that would reformat a file is ever enabled.

## How to Run

```shell
npm run format     # format the root's files with dprint
npm run lint       # dprint check, then MarkdownLint, then CSpell, then Betterleaks
```

Each tool also has its own script, `lint:dprint`, `lint:markdownlint`, `lint:cspell` and `lint:betterleaks`. `npm run lint` runs them with `run-s --continue-on-error`, from the `npm-run-all2` package, rather than joining them with `&&`. So every tool runs even after one of them fails, a single run reports everything that is wrong, and the command still exits with an error if any of them failed. Joining them with `;` would do neither reliably. A shell returns only the last command's exit code, so a dprint or MarkdownLint failure would go unreported, and `cmd.exe`, which npm uses on Windows, does not treat `;` as a separator at all.

## Related

- [Conventions](../conventions/README.md) — what the tools and the reviewers enforce.
- [Testing](../conventions/testing.md) — rendering a change.
- [Tooling](../../template/docs/developer-manual/tooling/README.md) — the generated project's tooling, which the body configures.

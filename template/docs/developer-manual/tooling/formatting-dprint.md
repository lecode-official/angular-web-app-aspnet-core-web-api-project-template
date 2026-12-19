# Code Formatting (dprint)

This article covers code formatting, which is owned entirely by [dprint](https://dprint.dev).

Configuration lives in [`dprint.json`](../../../dprint.json). dprint formats Markdown, JSON, YAML and TOML. A plugin for a file type the repository has no use for can be removed, together with its configuration section.

## Running It

```shell
npm run format            # the whole repository, in place
```

To check formatting without modifying anything:

```shell
npx dprint check "**/*"
```

dprint is pinned in [`package.json`](../../../package.json) and locked in `package-lock.json` like the other tools (see [dependency management](../conventions/dependency-management.md)), so `npx` resolves the pinned version out of `node_modules/.bin` rather than downloading one. Visual Studio Code is configured to run dprint on save (see [editor integration](editor-integration.md)).

## dprint Owns Formatting — Linters Must Not

Because dprint is the single source of truth for formatting, the linters are configured to disable any rule that would reformat code. Every such disabled rule carries a comment in its configuration saying which dprint setting owns that decision instead. When adding a lint rule, never enable one that conflicts with dprint.

## Some JSON Files Are Trailing-Comma JSONC

Several JSON files in this repository are authored as JSONC, with `//` comments and trailing commas, including files whose extension has to stay `.json` for the tool that reads them — [`.cspell.json`](../../../.cspell.json), `dprint.json` itself, and the `.vscode/*.json` files. Each one is listed explicitly in `json.jsonTrailingCommaFiles` in [`dprint.json`](../../../dprint.json).

Since `jsonTrailingCommaFiles` **replaces** the plugin's defaults rather than extending them, adding a new JSONC-style file means listing it there and keeping every existing entry in place. A file that is not listed has its trailing commas removed, which breaks nothing — but a file that *is* listed and is read by a strict JSON parser does break, which is why `.claude/settings.json` is deliberately absent from the list.

## Related

- [Line length](../conventions/line-length.md) — the 150-character limit dprint enforces, and where it is also a lower limit.
- [Git blame](../conventions/git-blame.md) — keeping a repository-wide reformat out of `git blame`.
- [Tooling](README.md) — the full tool set.

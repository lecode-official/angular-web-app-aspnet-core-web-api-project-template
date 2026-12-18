# Spell Checking (CSpell)

This article covers spell checking at the root.

## The Root's Configuration

[CSpell](https://cspell.org/) checks the template's own files against the root's [`.cspell.json`](../../.cspell.json). The template's documentation is written in American English only, so unlike a generated project, the root installs no further language dictionaries. It enables the keyword dictionaries of the languages the repository talks about, such as `csharp`, `python`, `bash` and `node`, plus a set of general technical dictionaries.

It ignores `template/`, whose files are Jinja templates, `licenses/`, whose texts are verbatim, and itself, because its `flagWords` would otherwise report it as full of spelling mistakes.

## Running It

```shell
npm run lint:cspell
```

The script checks the root's Markdown, [`copier.yml`](../../copier.yml) and the Python scripts under [`scripts/`](../../scripts/), and under `.github/scripts/` once there are any. The editor extension and the Claude Code hook check every file you open or edit, so a word in a configuration file is flagged there even though the script does not cover it.

## Handling Findings

When a legitimate technical term or proper noun is flagged, add it to the `words` list rather than rewording the text to avoid it. Do not disable the check, and do not add a real misspelling.

A word in the root's files goes into the root's [`.cspell.json`](../../.cspell.json). A word that only a template author would ever write never goes into a body file, which is one more reason the template's reasoning lives at the root (see [comments and documentation](../conventions/comments-and-documentation.md#two-audiences)).

## Related

- [MarkdownLint](linting-markdownlint.md) — the companion Markdown linter.
- [Tooling](README.md) — the full tool set.

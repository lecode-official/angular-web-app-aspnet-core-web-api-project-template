# Line Length

This article covers the 150-character line limit: where it is enforced, where it does not apply, and why it is also a *lower* limit for everything a formatter cannot rewrap.

## 150 Characters, in Every Language

No line of code exceeds 150 characters. The limit lives in [`dprint.json`](../../../dprint.json) as `lineWidth`, and dprint applies it to every language it formats — JSON, YAML, and TOML. [`.editorconfig`](../../../.editorconfig) states it as `max_line_length` for the editors that read it. The limit applies just as much to the languages dprint does not format, where nothing enforces it automatically.

This is a hard limit, not a target. There are exactly two exceptions:

- **Markdown is exempt.** dprint's `textWrap` is `never` and MarkdownLint's line-length rule is off, so prose is never hard-wrapped — see [Markdown style](markdown-style.md) and [MarkdownLint](../tooling/linting-markdownlint.md). Do not manually wrap a Markdown line, whatever its length.
- **A line that genuinely cannot be broken.** A URL, a base64 blob, a long single string literal, a command in a task definition. Configuration files collect most of these, which is why they are the usual place to find an overlong line. dprint itself sometimes cannot break a line to fit, as the comment in `dprint.json` says. Leave those alone rather than mangling them. An unbreakable line is an exception, never a license to stop caring about the rest.

## It Is Also a Lower Limit

dprint reflows code, but it never reflows the inside of a comment or a string. Those are the author's job, and the rule is symmetrical:

**A comment or a string literal split over several lines is filled to the limit. Break only when the next word would not fit.**

So a comment line that stops at column 100 while the next word would have fit at column 120 is wrong, and so is a string constant whose pieces are split short of the limit. This matters because the alternative is invisible drift: every author wraps at a slightly different width, and every later edit re-wraps the paragraph differently, so a one-word change shows up as a five-line diff.

The same applies to the `//` comments in the JSONC configuration files, and to the `#` comments in the YAML and TOML files and in `.editorconfig`.

## Two Things That Are Never Reflowed

- **Preformatted lines.** An indented block inside a comment — a usage example, a command, a sample payload — keeps its own line breaks. Indentation is the signal.
- **List items.** A `-` item in a comment starts its own paragraph and is filled independently. A continuation line of a list item is indented under the item's text.

## Related

- [Formatting (dprint)](../tooling/formatting-dprint.md) — the formatter that owns everything else about layout.
- [Markdown style](markdown-style.md) — the exempt case.

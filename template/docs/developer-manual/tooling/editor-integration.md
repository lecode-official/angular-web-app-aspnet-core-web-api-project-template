# Visual Studio Code Integration

This article covers the Visual Studio Code setup under [`.vscode/`](../../../.vscode/). Installing the editor and its extensions is covered by [setting up Visual Studio Code](../development-setup/setting-up-visual-studio-code.md).

## Shared and Local Configuration

The workspace configuration is split with the [Workspace Config Plus](https://marketplace.visualstudio.com/items?itemName=Swellaby.workspace-config-plus) extension (`Swellaby.workspace-config-plus`, recommended in [`extensions.json`](../../../.vscode/extensions.json)). For `settings`, `tasks`, and `launch`, the extension reads two source files and merges them into the file Visual Studio Code actually loads:

- `settings.shared.json`, `tasks.shared.json`, `launch.shared.json` — checked into Git, apply to every developer.
- `settings.local.json`, `tasks.local.json`, `launch.local.json` — per-developer, ignored by Git (see [`.gitignore`](../../../.gitignore)).
- `settings.json`, `tasks.json`, `launch.json` — **generated** by the extension from the two layers above.

The local layer wins over the shared layer, so each developer can override or extend the shared configuration without touching it. The project has nothing to debug yet, so it has no `launch.shared.json`, but a `launch.local.json` works all the same.

The extension is effectively mandatory. Without it installed, no `settings.json` is generated at all, and every shared setting silently does nothing — the editor simply behaves as though the repository had no configuration.

### Rules

- **Never edit a generated file.** `settings.json`, `tasks.json`, and `launch.json` are produced by the extension and overwritten on every change, so any manual edit is lost. They are also Git-ignored, and `settings.shared.json` additionally marks them read-only through `files.readonlyInclude`, so the editor refuses the edit rather than letting it be silently discarded.
- **Change a `*.shared.json` file only for things useful to every developer.** A shared change is committed and affects the whole team, so it has to be genuinely common: a project-wide setting, a build or debug configuration, a lint integration.
- **Everything personal goes in the matching `*.local.json` file.** Icon themes, personal editor tweaks, local-only tasks — those belong in the local layer, never in the shared one.

## Settings

[`settings.shared.json`](../../../.vscode/settings.shared.json) is the shared layer. What it does, and why:

- **A 150-character editor ruler**, matching dprint's `lineWidth` (see [line length](../conventions/line-length.md)), so the limit is visible while typing rather than discovered by the formatter.
- **File associations**, mapping `.cspell.json`, `dprint.json`, and `.vscode/*.json` to JSONC, so that the comments in them are highlighted as comments rather than reported as syntax errors, and `.betterleaksignore` to the ignore file format of `.gitignore`, which it shares, so that its comments are highlighted.
- **Explorer, watcher, and search exclusions**, hiding `node_modules` and operating system clutter, so that neither shows up in the explorer or in a search result.
- **File nesting**, collapsing the configuration files under `.editorconfig` and `package.json`, the community files under `README.md`, and the generated editor files under their shared counterparts. Nesting matches file names regardless of their case and in every directory, so a documentation article is never named like a nested file. That is why the changelog article is [`changelog-entries.md`](../conventions/changelog-entries.md) rather than `changelog.md`, which would be nested under the `README.md` next to it.
- **Branch protection** on `[[ default_branch ]]` and `[[ integration_branch ]]`, which stops a commit through the editor's own Git UI — not through the terminal (see [Git workflow](../conventions/git-workflow.md)).
- **Git behavior**: always open the merge editor on a conflict, allow force-push (this project amends regularly), fetch all branches and prune on pull, and push tags and rebase rather than merge when syncing.
- **The 50/72 rule for commit messages**: the commit message box of the source control view warns about a subject longer than 50 characters and a body line longer than 72, and an editor that is used to write a commit message, such as the one `git commit` opens with Visual Studio Code as Git's editor, shows rulers at both widths (see [commit messages](../conventions/commit-messages.md)).
- **CSpell**, importing [`.cspell.json`](../../../.cspell.json) and raising the diagnostic level from information to error, so a spelling mistake looks like the problem it is. `ignorePaths` and `useGitignore` are reset, because the extension's defaults would otherwise override the imported configuration.
- **MarkdownLint**, pointed at [`.markdownlint.yml`](../../../.markdownlint.yml). It also loads the [link rule](linting-markdownlint.md#link-checking) through [`.markdownlint-cli2.yaml`](../../../.markdownlint-cli2.yaml), but only in a trusted workspace, since the rule is JavaScript.
- **dprint as the default formatter**, with format-on-save on and format-on-type off.

## Tasks

[`tasks.shared.json`](../../../.vscode/tasks.shared.json) mirrors the npm commands as tasks: Install Dependencies, Format, Check Formatting, Lint Markdown, Lint Spelling, Scan for Secrets, and the combined Lint. The tasks depend on Install Dependencies, so none of them can run against a stale or missing `node_modules`. Scan for Secrets is the exception, because Betterleaks is not an npm package and needs nothing from `node_modules`.

Run a task by opening the command palette (<kbd>Cmd</kbd> + <kbd>Shift</kbd> + <kbd>P</kbd> / <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>P</kbd>), selecting "Tasks: Run Task", and picking the task. Lint is the default task of the `test` group, so "Tasks: Run Test Task" runs it directly.

Every linter task carries a problem matcher, so findings land in the Problems panel instead of only in the terminal. MarkdownLint, CSpell, and Betterleaks have no built-in matcher, so the tasks define custom patterns inline — and the aggregate Lint task repeats all three, because a task only reports through the matchers it declares itself. Betterleaks prints each finding as a framed block of lines, so its matcher is a multiline pattern over the six lines that always start a block, since the script redacts every secret: the rule, an empty line, the line number, the markers under the secret, another empty line, and the file.

## Extensions

[`extensions.json`](../../../.vscode/extensions.json) recommends the extensions that back all of the above, plus a few editing conveniences and `.gitignore` language support.

Which engine an extension uses matters, because it decides whether the editor and the command line can disagree:

- **MarkdownLint and CSpell bundle their engines.** They read the same configuration files, so the rules stay consistent, but their engine version can differ slightly from the pinned one that `npm run lint` runs. MarkdownLint's link rule is not bundled: the extension loads it from `node_modules`, so it only runs once `npm install` has.
- **dprint does not bundle an engine.** It runs a `dprint` executable, together with the plugins declared in [`dprint.json`](../../../dprint.json). This project pins `dprint` as a devDependency, so once `npm install` has run, the project-local executable is what the extension finds, which is what keeps the editor in step with the command line. Before that, it falls back to a globally installed `dprint`, and the version is then whatever that happens to be.

## Related

- [Tooling](README.md) — the tools these settings configure.
- [Formatting (dprint)](formatting-dprint.md), [MarkdownLint](linting-markdownlint.md), [CSpell](spell-checking-cspell.md) — the individual tools.
- [Setting up Visual Studio Code](../development-setup/setting-up-visual-studio-code.md) — what the editor is, and installing it and its extensions.

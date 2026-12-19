# Dependency Management

This article covers how dependencies — the linters and the code formatter from [tooling](../tooling/README.md) — are pinned and locked in this repository.

## Exact Versions, Never Ranges

Every dependency is pinned to an exact version — never a floating range, a minimum-version range, or a wildcard:

- The dprint plugins in [`dprint.json`](../../../dprint.json) are pinned to an exact release URL.
- `dprint`, `cspell`, its `@cspell/dict-*` dictionary packages, `markdownlint-cli2`, its link rule `markdownlint-rule-relative-links`, and `npm-run-all2` are pinned exactly in [`package.json`](../../../package.json).
- The Node.js version is pinned in [`.nvmrc`](../../../.nvmrc), and the npm version in the `packageManager` field of `package.json`.
- Betterleaks, which is not an npm package, is installed separately by every developer (see [secret scanning](../tooling/secret-scanning-betterleaks.md)).

An upgrade is always a deliberate, visible change to a version string, never something that happens silently on the next install.

## Node.js Dependencies

The linters and the code formatter are npm packages, declared as `devDependencies` in [`package.json`](../../../package.json) and locked in `package-lock.json`, together with `npm-run-all2`, whose `run-s` runs the linters one after the other for `npm run lint` (see [tooling](../tooling/README.md)). The Node.js version itself is pinned in [`.nvmrc`](../../../.nvmrc), which `nvm use` selects.

Restore them with `npm ci`, never `npm install` — `npm ci` fails instead of silently updating the lock file when it would no longer match `package.json`. The only exception is the very first install, before any `package-lock.json` exists: `npm install` writes it, and it is committed straight away.

Install scripts are blocked by default. The one package that genuinely needs one, `dprint`, is listed explicitly in the `allowScripts` map, keyed by exact name and version. A version bump means updating that key too, or the script silently stops being allowed.

## Raising Every Dependency Before a Release

Nothing that is pinned is ever upgraded implicitly. So every release has an issue that raises every dependency to its newest release, as the last item of its order (see [planning a release](github-workflow.md#planning-a-release)). It works through this list:

- **The npm packages** in `package.json`, including `packageManager`, the Node.js version in `.nvmrc` and the `engines` that go with it, and the dprint plugins in `dprint.json`, whose new versions can format differently, so every file is checked with them.

Each new version's release notes are read for anything that breaks, and a major release that needs more than a version bump gets an issue of its own instead.

## Related

- [Installing the tools](../development-setup/installing-the-tools.md) — running these installs on a fresh machine.
- [Tooling](../tooling/README.md) — what each of these dependencies does.
- [Versioning](versioning.md) — how the project's own version moves.

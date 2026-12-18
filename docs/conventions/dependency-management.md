# Dependency Management

This article covers how the dependencies of this repository are pinned, and how they are kept in step with the C# library project template.

## Exact Versions, Never Ranges

Every dependency is pinned to an exact version, at the root and in the body alike. Never a floating range, a minimum-version range, or a wildcard. An upgrade is always a deliberate, visible change to a version string, never something that happens silently on the next install.

## The Root's Own Dependencies

The root needs very little, and all of it is pinned:

- **The linters and the formatter** are `devDependencies` in the root [`package.json`](../../package.json), pinned exactly and locked in `package-lock.json`. Install them with `npm ci`, never `npm install`, so that a lock file that no longer matches fails instead of being silently rewritten.
- **`dprint`'s install script** is the one that is allowed to run, through the `allowScripts` map, keyed by exact name and version. A version bump means updating that key too, or the script silently stops being allowed.
- **The dprint plugins** in the root [`dprint.json`](../../dprint.json) are pinned to an exact release URL.
- **The verbatim license texts** are pinned to a tagged release of the SPDX license list, through `SPDX_LICENSE_LIST_VERSION` in [`scripts/refresh-licenses.py`](../../scripts/refresh-licenses.py). The choosealicense.com texts have no release tags, so they are pinned to a commit of the repository's `gh-pages` branch through `CHOOSE_A_LICENSE_COMMIT` instead. Review the diff of every refresh before keeping it (see [licensing](../project-template/licensing.md#where-the-texts-come-from)).
- **Copier itself** is not pinned for consumers, since it runs on their machines, but `_min_copier_version` in [`copier.yml`](../../copier.yml) declares the oldest release the template works with. Raise it in the same change that starts relying on a newer Copier feature, or that finds an older release to misbehave.
- **Betterleaks**, which the root's linters run, is not an npm package. The local action [`.github/actions/install-betterleaks`](../../.github/actions/install-betterleaks/action.yml) pins its version, currently `2.0.3`, and the SHA-256 checksum of its archive. Dependabot sees neither, so raise both by hand, and take the checksum from the checksums file of the new release (see [Betterleaks](../tooling/secret-scanning-betterleaks.md)).

## Dependabot at the Root

[`.github/dependabot.yml`](../../.github/dependabot.yml) checks two ecosystems at the root once a week, groups each one's updates into a single pull request, labels it with the `Dependabot:` label of its ecosystem, and opens it against `development`, like every other pull request (see [GitHub workflow](github-workflow.md#dependabot-pull-requests)):

- **`github-actions`**, for the actions of the root's own workflows. Its pull request updates both the commit SHA and the version in the comment.
- **`npm`**, for the formatter and the linters in the root `package.json`.

It does not reach into `template/`, whose dependencies are raised deliberately and verified by rendering. A root npm pull request is therefore never complete on its own. The root runs the same tool versions as the C# library project template (see below), so check that every version it raises matches that template's, and update the `allowScripts` key of `dprint` when its version changes.

## Keep the Tools in Step with the C# Library Project Template

The root runs the same tools on its Markdown as the root of the C# library project template, `dprint`, `markdownlint-cli2` with its link rule `markdownlint-rule-relative-links`, and `cspell`, with the same dprint plugins for Markdown, JSON, YAML and TOML. `markdownlint-cli2` brings its own copy of the `markdownlint` library, so the root does not declare that one directly. It also runs them the same way, through the `run-s` command of `npm-run-all2`, which `npm run lint` uses, and it scans its files for secrets with the same release of Betterleaks. Their versions are the same in both templates, and they are raised together. So are the two pins of `scripts/refresh-licenses.py`, which vendors the license texts of both templates from the same sources.

The reason is that the two templates share their conventions and much of their documentation, and a rule that behaves differently between two versions of a linter would let one template pass what the other rejects. Check both `package.json` files and both `dprint.json` files whenever you bump one of them.

## Raising Every Dependency Before a Release

Dependabot only covers the root's own actions and npm packages, and Dependabot pull requests only arrive once a week. So every release has an issue that raises every dependency to its newest release, as the last item of its order (see [planning a release](github-workflow.md#planning-a-release)). It works through this list:

- **The open Dependabot pull requests**, which are completed as described [above](#dependabot-at-the-root), assigned to the release's milestone and to the user who approves them, and merged (see [GitHub workflow](github-workflow.md#dependabot-pull-requests)).
- **The npm packages** of the root `package.json`, including `packageManager`.
- **The dprint plugins** in the root's `dprint.json`, whose new versions can format differently, so the root is formatted and checked with them.
- **Betterleaks**, in the root's local action, with its checksum.

Each new version is raised in step with the C# library project template, its release notes read for anything that breaks, and the root linted with it. A major release that needs more than a version bump gets an issue of its own instead.

## Related

- [Installing the tools](../development-setup/installing-the-tools.md) — installing the root's dependencies.
- [Betterleaks](../tooling/secret-scanning-betterleaks.md) — the secret scanner that is not an npm package.
- [GitHub workflow](github-workflow.md) — the Dependabot pull requests and the dependency issue of a release.
- [Licensing](../project-template/licensing.md) — the vendored license texts and where they are pinned.

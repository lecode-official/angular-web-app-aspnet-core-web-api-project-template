# Architecture

This article covers how the repository is laid out.

## Repository Layout

The repository is organized into a few top-level directories:

- [`docs/`](../README.md) — this documentation.
- [`design/`](../../design/) — logo and brand assets. See the [logo design](logo-design.md) guide that governs them.
- [`.github/`](../../.github/) — the issue forms and the pull request template (see [GitHub workflow](conventions/github-workflow.md)).

Top-level files round out the repository. [`README.md`](../../README.md) is the project's front door, [`CHANGELOG.md`](../../CHANGELOG.md) records what changed in each version, [`CONTRIBUTORS.md`](../../CONTRIBUTORS.md) lists everyone who has contributed, and [`LICENSE`](../../LICENSE) is the full text of the license. [`CONTRIBUTING.md`](../../CONTRIBUTING.md), [`CODE_OF_CONDUCT.md`](../../CODE_OF_CONDUCT.md) and [`SECURITY.md`](../../SECURITY.md) round out the community-facing files a repository host recognizes by name. The configuration of the code formatter and the linters lives at the repository root too, where each tool discovers it on its own, next to [`package.json`](../../package.json), which installs them, and [`.nvmrc`](../../.nvmrc), which pins the Node.js version they run on (see [tooling](tooling/README.md)).

## Versioning and Licensing

[`CHANGELOG.md`](../../CHANGELOG.md) is the human-readable history of what each version changed. It is not generated from Git history, so it is updated by hand (see [changelog](conventions/changelog-entries.md)). Where the version number lives, and when it is raised, is covered in [versioning](conventions/versioning.md).

The project is licensed under `[[ license ]]`, and [`LICENSE`](../../LICENSE) carries the full text of that license.

## Related

- [File and naming conventions](conventions/file-and-naming-conventions.md) — why the directories and the files are named the way they are.
- [Tooling](tooling/README.md) — the linters, the code formatter, and the editor setup.
- [Contributing](contribution-guide.md) — how to propose and submit changes.

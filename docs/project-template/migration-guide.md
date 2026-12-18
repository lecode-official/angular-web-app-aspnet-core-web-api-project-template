# Migration Guide

This article covers what a generated project does by hand when it updates to a newer release of the template, in addition to what `copier update` does on its own. The message Copier shows after an update lists these steps briefly and links here.

There is one section per pair of consecutive releases, newest first. A project that skipped releases works through every section from the release it was generated from or last updated to, up to the release it updates to, oldest first. `.copier-answers.yml` records that release as `_commit`.

## Every Update

Some steps apply to every update, whatever changed (see [rendering and updating](rendering-and-updating.md#updating-a-project)):

- **Resolve the conflicts.** Copier applies the difference between the two releases to the project, and leaves a change that collides with the project's own as conflict markers in the file, or as a `.rej` file next to it.
- **Read the changelog.** The [changelog](../../CHANGELOG.md) of every release in between lists what changed, from the point of view of a generated project.
- **Update the files the project owns by hand.** Copier never updates the [files the template only creates](rendering-and-updating.md#files-the-template-only-creates), such as `README.md`. The sections below say when one of them changed, and how to carry the change over.

No release has a section of its own yet. The first release, v1.0.0, has no earlier release to update from.

## Related

- [Rendering and updating](rendering-and-updating.md) — what `copier update` does, and what it leaves alone.
- [Versioning](../conventions/versioning.md) — the releases this guide moves between.
- [Changelog](../conventions/changelog-entries.md) — how the template's changelog records each release.

# Versioning

This article covers the version number: what it means here, when it is raised, everywhere it has to be raised at once, and how a release is tagged. The [changelog](changelog-entries.md) that records each release has an article of its own.

## One Number for the Whole Repository

Every place in the repository that carries the version carries the same one (see [below](#everything-that-has-to-move-together)), and they are raised together, **even when only one part of the project changed**. The alternative is several numbers that drift apart, and then "which version is deployed" has no answer, only a list.

That an untouched part now claims a new version costs nothing. What it buys is that one number identifies one state of the whole repository, in every place the number appears.

## Raise It Before the Pull Request

The bump belongs **in the branch, in the change itself, before the pull request** — not as a step after the merge, and not when the release is deployed.

The version on the default branch is the only record of what was released, and a bump that happens anywhere else is a bump that eventually does not happen at all. That is how a repository ends up sitting at `1.0.0` while it grows an entire new subsystem.

## Semantic Versioning, and Against What

The project follows [Semantic Versioning](https://semver.org). That only means something once it is clear what counts as the public surface. It is whatever other systems and other people depend on:

- The interfaces other systems call, such as the routes of an HTTP API, the requests they accept, and the responses they return.
- What whoever deploys [[ product_name ]] has to provide, such as its configuration settings and the services it needs to run.

Against that surface:

- **Major** — something that works today stops working: an endpoint removed or renamed, a request that is no longer accepted, a response that lost a field or changed its meaning, or a deployment that has to change its configuration before the new version starts.
- **Minor** — a new capability that takes nothing away: a new endpoint, a new optional field, a new feature in the web app, or a new optional setting with a default.
- **Patch** — a fix or an internal change that the surface does not notice, including documentation, tooling, and refactoring.

When a change is both, the highest one wins. A release that adds three capabilities and removes one is major, not minor.

## Everything That Has to Move Together

The version lives in these places, and nowhere else by default:

- **`package.json`** — the `"version"` field. The npm manifest is private and only declares the tooling, so nothing publishes it, but it is a manifest of this repository all the same, and it carries the same number rather than one of its own. `package-lock.json` repeats it, and `npm install` keeps the two in step.
- **`CHANGELOG.md`** — the release's own heading and date line (see [changelog](changelog-entries.md)).
- **Any version literal in the source** — a version a running program reports about itself.

A file that is added to the repository and carries the version, such as a manifest, is added to this list in the same change, so that the list stays the one place that says where the version has to move.

## The Release Tags

Every release has an annotated Git tag named exactly like the version, prefixed with `v` (`v0.1.0`, `v0.2.0`, and so on), pointing at the merge commit that brought the release into `[[ default_branch ]]`. The [Git workflow](git-workflow.md#tags) explains what a tag is and the rules every tag follows. A release is not complete until its tag exists and is pushed.

The tag points at the merge commit, so it is created after the release pull request is merged. Before it is created, check that the tag does not exist yet, that the release's date paragraph in the [changelog](changelog-entries.md) is set, and that the version is the same everywhere [it has to be](#everything-that-has-to-move-together). Two texts are written from the changelog:

- **The tag message** follows the [tag message](commit-messages.md#tag-messages) rules: the subject `Release vX.Y.Z (Month D, YYYY)`, with the date from the changelog, and the release's bullets, wrapped at 72 characters without breaking a code span.
- **The release notes** are the same bullets exactly as the changelog has them, unwrapped, since GitHub wraps them itself. The GitHub Release is titled `Release vX.Y.Z`.

Both go into files, and the tag is pushed explicitly, since pushing a branch does not carry its tags along:

```shell
git tag -a v0.1.0 <merge-commit> -F /tmp/release/tag-message.txt
git push origin v0.1.0
gh release create v0.1.0 --verify-tag --title "Release v0.1.0" --notes-file /tmp/release/release-notes.md
```

The GitHub Release is always created from the existing tag. Typing a new tag name into GitHub's release form makes GitHub create the tag itself, and a tag GitHub creates is always lightweight, so the release would lose its tag message. `--verify-tag` makes the GitHub CLI fail instead.

To read the messages back:

```shell
git tag -n99 -l 'v*'   # every release tag with its full message
git tag -n99 v0.1.0    # one tag's message
git show v0.1.0        # the message plus the commit it points at
```

A tag that turns out to be wrong is deleted with `git tag -d v0.1.0` and recreated. Do that only while the tag is still local. Once it is pushed, other clones have it and it is treated as immutable — release a new version instead.

After the release pull request is merged, `[[ integration_branch ]]` is fast-forwarded to `[[ default_branch ]]` (see [bringing the integration branch back in step](git-workflow.md#bringing-the-integration-branch-back-in-step)). Creating and pushing a tag, and the fast-forward, only happen when they were asked for (see [Git workflow](git-workflow.md#the-working-tree-belongs-to-the-author)).

## Related

- [Git workflow](git-workflow.md) — what a tag is, bringing `[[ integration_branch ]]` back in step after a release, and who runs which Git commands.
- [Commit messages](commit-messages.md) — how the bump is described, and the [tag message](commit-messages.md#tag-messages) rules.
- [Changelog](changelog-entries.md) — the release's entry, which the tag message repeats.
- [GitHub workflow](github-workflow.md) — the release issue, the release pull request, and the milestone.
- [Dependency management](dependency-management.md) — the lock file that moves with `package.json`.

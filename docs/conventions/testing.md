# Testing

This article covers how a change to the template is tested, locally and in continuous integration.

## Rendering Is the Test Suite

The template has no test project of its own. Its test is a render: generate a project from the working tree, then run that project's own linters and build, exactly as a consumer would on day one. [Authoring](../project-template/authoring.md#verifying-a-change) has the commands.

A change is not done until a render of it is green. A render that fails its linters or its build is a defect in the template, even when the failing file is one the change never touched, because it fails the same way in every project generated from now on.

## Which Renders to Run

One render with the default answers catches most mistakes. A change that touches something an answer feeds needs more than one:

- **A product name with spaces and a dot**, such as `Render.Test Web App`. It is the answer most likely to break a file name, a quoted shell command, or a link, so render with it whenever a change uses the product name. For a change to the web API, render once with a root namespace of its own that contains a dot too, and leaves out the default's `WebApi` suffix, such as `Example.RenderTest`, since it names every project.
- **Every answer a change branches on,** for a change inside an `[% if %]` block: every choice of a multiple-choice question, and both answers of a yes-or-no question. A change to `template/LICENSE` or `licenses/` is rendered once per license.
- **Each serviced SDK band**, for a change to `template/global.json` or the workflows. `dotnet_sdk_version` is a free string, so render once with the newest version of each band its help text names (see [questions](../project-template/questions.md#dotnet_sdk_version)).
- **An update, for a structural change.** When a file is moved, renamed or restructured, render a project from the last tag, commit it in its own Git repository, and run `copier update --vcs-ref HEAD` in it against your working tree. The conflicts you see there are the conflicts every consumer will see.
- **The minimum Copier version, for a change that depends on how Copier behaves**, such as a new `_exclude` pattern or a new Copier setting. Render and update once more with the version `_min_copier_version` in [`copier.yml`](../../copier.yml) declares, for example through `uvx --from copier==<version> copier`, and update from the oldest release as well as from the last one. Copier's behavior on an update can depend on what the old release contained.

An update is rendered like this, with the same answers as a fresh render. The template is given by its absolute path, because Copier records it in the project's `.copier-answers.yml`, and `copier update` reads it from there:

```shell
copier copy --defaults --vcs-ref v1.0.0 --data product_name="Render Test" \
    --data product_description="A scratch render." --data author="Example" \
    --data repository_url=https://example.com/x --data maintainer_url=https://example.com \
    "$PWD" /tmp/update-test

cd /tmp/update-test
git init && git add --all && git commit --message "Rendered v1.0.0"
copier update --defaults --vcs-ref HEAD --conflict inline
git status
```

`git status` then shows what the update changed. None of it may be a file the template only creates (see [rendering and updating](../project-template/rendering-and-updating.md#files-the-template-only-creates)), no file may contain conflict markers, and the project still has to pass its linters and its build.

After every render, check that no placeholder survived, and that none was rendered as a Python list (see [Markdown style](markdown-style.md)):

```shell
grep -rn '\[\[' /tmp/render-test
grep -rnE "\['[^']*'\]\(" /tmp/render-test
```

## Continuous Integration

Two workflows automate the checks above, on every pull request, including one from a fork, and on every push to `main` and `development`. One lints, the other tests. A push to a work branch is checked by its pull request rather than on its own, so that no job has to be skipped to avoid checking a pull request twice: GitHub counts a skipped job as a passed check, which would defeat a required check of the same name (see [branch protection](../development-setup/setting-up-github.md#branch-protection)). Open a draft pull request to have a work branch checked before it is ready.

The [`Linters`](../../.github/workflows/linters.yml) workflow has one job:

- **Lint Template Repository** runs `npm ci`, installs the pinned release of Betterleaks through the local action `.github/actions/install-betterleaks`, and runs `npm run lint` on this repository's own files. It checks out the full history, and scans every commit of it for secrets with `betterleaks git` (see [Betterleaks](../tooling/secret-scanning-betterleaks.md)). It fails if `grep -rn 'if false' template/` finds anything, and runs the release script of the `Release` workflow as a dry run. A dry run fails on a changelog the script cannot read, or on a code span too long for a line of the tag message, but only reports a release that is not ready yet, which is what the changelog looks like between two releases.

The [`Tests`](../../.github/workflows/tests.yml) workflow has two jobs:

- **Render** renders the body without `--trust`, once per answer set of its matrix. The answer sets are the default answers, whose license is `UNLICENSED` and whose SDK is `10.0.405`; a product name with spaces and a dot, `Render.Test Web App`, with the MIT license, the `10.0.116` SDK, and answers of its own for every question whose default is derived from another answer, among them the root namespace `Example.RenderTest`, and for both branch names, `trunk` and `next`; one set for each remaining license, so that together they cover every license and both serviced SDK bands; and the default answers once more with the minimum Copier version, the one `_min_copier_version` in [`copier.yml`](../../copier.yml) declares. Each render is checked for surviving placeholders and for link labels rendered as Python lists, then installed with `npm install` and linted, with Betterleaks installed through the same local action, and its web API is built with `dotnet build` in Release, with warnings treated as errors, so that a warning in the body, which every generated project would start with, fails the job.
- **Tests Passed** fails unless every render job succeeded. It sums them up in a single check, so that branch protection requires this one check rather than every job of the matrix, and a new answer set needs no change to the rulesets.

The workflow does not update a project rendered from the last release yet, since there is no release to update from before the first one.

A third workflow, [`Pull Requests`](../../.github/workflows/pull-requests.yml), has a single job, **Check Source Branch**, which fails a pull request into `main` unless it comes from `development` (see [GitHub workflow](github-workflow.md#pull-requests)). It runs again when a pull request is edited, since changing its base branch is an edit.

A fourth workflow, [`Dependabot Security Updates`](../../.github/workflows/dependabot-security-updates.yml), has a single job, **Retarget Security Update**, which points a pull request that Dependabot opens against `main`, which is what a security update is, at `development`, and gives it the `Dependabot:` label of its ecosystem (see [GitHub workflow](github-workflow.md#dependabot-pull-requests)). It runs on `pull_request_target`, since a workflow Dependabot triggers on `pull_request` gets a read-only token, and so it runs as it is on `main`, with `pull-requests: write` as its only permission. It never checks out or runs the code of the pull request, which is what makes `pull_request_target` safe here: it reads the ecosystem with `dependabot/fetch-metadata`, which also verifies that every commit of the pull request comes from Dependabot, and changes the pull request through the REST API. An ecosystem without a label in its `case` statement still has its pull request pointed at `development`, and then fails the job, so a new ecosystem in `.github/dependabot.yml` gets its label there too.

A fifth workflow, [`Release`](../../.github/workflows/release.yml), has a single job, **Create Release**, which tags the merge commit of a pull request into `main` once it is merged, and creates the GitHub Release from the tag (see [versioning](versioning.md#creating-the-tag)). It runs [`.github/scripts/prepare-release.py`](../../.github/scripts/prepare-release.py), which reads the newest release from the changelog, fails unless its date is set and the version in `package.json` and `package-lock.json` is its own, and writes the tag message and the release notes. The job then fails if the tag already exists, and otherwise creates and pushes the annotated tag as `github-actions[bot]` and creates the GitHub Release with `gh release create --verify-tag`, with `contents: write` as its only permission. It cannot run before a real release, so the dry run above tests only its script, and a step that turns out to be broken is fixed in the next release.

Copier is installed at the exact version `PINNED_COPIER_VERSION` names, or, for the minimum version, at the version the workflow reads from `_min_copier_version`, so that the tested floor cannot fall behind the declared one (see [dependency management](dependency-management.md#the-roots-own-dependencies)).

The workflows are a safety net, not a substitute for rendering locally. They check only what is pushed, they render only the answer sets of the matrix, and they report a problem only after the change has left your machine. Render and check a change locally before pushing it, as described above.

## Related

- [Authoring](../project-template/authoring.md) — the render commands.
- [Questions](../project-template/questions.md) — the answers worth varying between renders.
- [Tooling](../tooling/README.md) — the linters the `Linters` workflow runs on this repository's own files.
- [Setting up GitHub](../development-setup/setting-up-github.md#branch-protection) — the rulesets that require the checks of the workflows.

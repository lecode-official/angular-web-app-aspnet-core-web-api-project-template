# Testing

This article covers how a change to the template is tested.

## Rendering Is the Test Suite

The template has no test project of its own. Its test is a render: generate a project from the working tree, then run that project's own linters, exactly as a consumer would on day one. [Authoring](../project-template/authoring.md#verifying-a-change) has the commands.

A change is not done until a render of it is green. A render that fails its linters is a defect in the template, even when the failing file is one the change never touched, because it fails the same way in every project generated from now on.

## Which Renders to Run

One render with the default answers catches most mistakes. A change that touches something an answer feeds needs more than one:

- **A product name with spaces and a dot**, such as `Render.Test Web App`. It is the answer most likely to break a file name, a quoted shell command, or a link, so render with it whenever a change uses the product name.
- **Every answer a change branches on,** for a change inside an `[% if %]` block: every choice of a multiple-choice question, and both answers of a yes-or-no question. A change to `template/LICENSE` or `licenses/` is rendered once per license.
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

`git status` then shows what the update changed. None of it may be a file the template only creates (see [rendering and updating](../project-template/rendering-and-updating.md#files-the-template-only-creates)), no file may contain conflict markers, and the project still has to pass its linters.

After every render, check that no placeholder survived, and that none was rendered as a Python list (see [Markdown style](markdown-style.md)):

```shell
grep -rn '\[\[' /tmp/render-test
grep -rnE "\['[^']*'\]\(" /tmp/render-test
```

## Related

- [Authoring](../project-template/authoring.md) — the render commands.
- [Questions](../project-template/questions.md) — the answers worth varying between renders.
- [Tooling](../tooling/README.md) — the linters that check this repository's own files.

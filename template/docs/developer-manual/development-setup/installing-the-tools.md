# Installing the Tools

This article covers what to install before working on [[ product_name ]] locally. Installation instructions are kept general here. Each tool links to its official instructions, which cover every operating system and stay up to date.

Not every section is needed for every task: the GitHub CLI is only needed to run the scripts that work on GitHub directly.

## Git

Install [Git](https://git-scm.com/downloads), then clone the repository and work in its root:

```shell
git clone [[ repository_url ]]
cd [[ product_slug ]]
```

## The GitHub CLI

The [GitHub CLI](https://cli.github.com/), `gh`, is optional. It is only needed to run the scripts that work on GitHub directly, such as the ones in [setting up GitHub](setting-up-github.md), and it is a convenient way to create branches from issues and to open and merge pull requests (see [GitHub workflow](../conventions/github-workflow.md)). After installing it, sign in once:

```shell
gh auth login
```

## Related

- [Setting up GitHub](setting-up-github.md) — the labels and the repository settings.

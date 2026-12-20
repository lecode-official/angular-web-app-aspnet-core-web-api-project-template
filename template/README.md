# <img src="docs/assets/images/header-logo-light.svg#gh-light-mode-only" alt="Logo" height="40" align="top"> <img src="docs/assets/images/header-logo-dark.svg#gh-dark-mode-only" alt="Logo" height="40" align="top"> [[ product_name ]]

[[ product_description ]]

## Project Structure

- **[`source/web-api/`](source/web-api/)** — the web API, an ASP.NET Core solution with a host and one project per layer: controllers, services, repositories, and gateways. See [architecture](docs/developer-manual/architecture.md).
- **[`docs/`](docs/README.md)** — the project documentation. Start with [`docs/README.md`](docs/README.md).
- **[`design/`](design/)** — logo and brand assets. See the [logo design](docs/developer-manual/logo-design.md) guide that governs them.

## Development

### Developer Setup

Building and working on [[ product_name ]] requires Git, the .NET SDK at the exact version pinned in [`global.json`](global.json), Node.js with npm, which runs the linters and the code formatter, and Betterleaks, which scans for secrets. Visual Studio Code is recommended, and the GitHub CLI is optional. The [development setup](docs/developer-manual/development-setup/README.md) covers installing all of it, setting up the repository on GitHub, and setting up Visual Studio Code.

### Building

```shell
npm run build:web-api
```

The build settings every project shares live in the root `Directory.Build.props` and in `source/web-api/Directory.Build.props`, which also redirects every project's `bin` and `obj` into `build/web-api/<project folder name>/` instead of next to the source. See [architecture](docs/developer-manual/architecture.md).

### Running

```shell
npm run start:web-api
```

runs the web API on <http://localhost:5100>.

### Dependencies

Every dependency is pinned to an exact version — NuGet packages, the dprint plugins, the linters, the .NET SDK, and Node.js itself. NuGet package versions are declared once, in `Directory.Packages.props`, and every project sets `RestorePackagesWithLockFile`, so a package change is followed by `dotnet restore` and the resulting `packages.lock.json` files are committed alongside it. See [dependency management](docs/developer-manual/conventions/dependency-management.md).

### Code Formatting & Linting

The project separates *formatting* from *linting*: a single formatter, [dprint](https://dprint.dev), owns all code formatting, while the linters only check for quality issues. This split is deliberate — no lint rule that would reformat code is ever added.

#### Formatting

[dprint](https://dprint.dev) is configured in [`dprint.json`](dprint.json) and formats C#, XML (including `.csproj` and `.slnx`), Markdown, JSON, YAML, and TOML. Visual Studio Code is set up to format on save. It can also be invoked manually:

```shell
# Formats the entire code base
npm run format
```

#### Linting

The linter configuration lives at the repository root, where each tool discovers it on its own:

- **MarkdownLint** ([`.markdownlint.yml`](.markdownlint.yml)) — lints the Markdown files across the repository, including this read me, and checks that their relative links point to files and headings that exist.
- **CSpell** ([`.cspell.json`](.cspell.json)) — checks the spelling of code, comments, and documentation.
- **Betterleaks** ([`.betterleaks.toml`](.betterleaks.toml)) — finds secrets, such as API keys and tokens, before they are committed. It is not an npm package, so it is installed separately.

```shell
# Runs the code formatter in check mode and every linter
npm run lint

# Runs a single linter
npm run lint:dprint
npm run lint:markdownlint
npm run lint:cspell
npm run lint:betterleaks
```

`npm run lint` runs its steps with `run-s --continue-on-error`, so one failing linter does not hide the findings of the others, and the command still fails when any of them does.

## Use of AI

This project is developed with the help of AI, and that is disclosed rather than hidden. The heart of the project — its architecture, its public API, and the implementation of its core — is written by hand. AI is a tool used for the work around that core, never a substitute for it, and everything an AI produces is reviewed and, where necessary, rewritten before it is committed. Concretely, AI is used for:

- **Documentation** — writing and revising the documentation, the read me files, and code comments.
- **Design assets** — generating logo designs and other visual assets.
- **Boilerplate** — generating repetitive, mechanical code, project scaffolding, and configuration files.
- **Difficult bugs** — tracking down bugs where a second pair of eyes helps.
- **Architecture** — discussing design and architecture decisions as a sounding board. The decisions themselves are always made by a human.

Every commit message states whether AI was involved and, if it was, what exactly the AI did. Such commits additionally carry a `Co-Authored-By` trailer for every AI model involved, naming the exact model and version, for example `Co-Authored-By: Claude Opus 5.5 Medium <noreply@anthropic.com>`, so that the extent of AI involvement, and what produced it, can be traced through the Git history. Commits without such a note were written entirely by hand. See [commit messages](docs/developer-manual/conventions/commit-messages.md).

If you are contributing to the project yourself, see [`CONTRIBUTING.md`](CONTRIBUTING.md) for the AI-assistance rules that apply to contributions.

## Contributing

If you would like to contribute, there are multiple ways to help out — bug reports, feature requests, or code. See [`CONTRIBUTING.md`](CONTRIBUTING.md) for the full process, including how AI-assisted contributions are handled. Participation is governed by the [Code of Conduct](CODE_OF_CONDUCT.md).

## Security

To report a security vulnerability, please do not open a public issue — see [`SECURITY.md`](SECURITY.md) for how to report it privately.

## License

[[ product_name ]] is licensed under `[[ license ]]`. The full text is in [`LICENSE`](LICENSE). **This is no legal advice and you should read the [license file](LICENSE) for more information.**

The logo contains the Angular logo, © Google LLC, which is licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) instead (see [attribution](design/README.md#attribution)).

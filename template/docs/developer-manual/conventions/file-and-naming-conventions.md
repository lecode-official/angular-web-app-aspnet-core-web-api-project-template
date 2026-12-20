# File and Naming Conventions

This article covers how files and directories are named throughout the repository.

## Kebab-Case by Default

Files and directories are named in **kebab-case** — lowercase words separated by hyphens — for example `web-api`, `developer-manual`, `first-steps.md`, `bug-report.yml`. This applies repository-wide: the project directories under [`source/web-api/`](../../../source/web-api/), the [`docs/`](../../README.md) tree, and every Markdown article.

## Well-Known Exceptions

Files with a conventional, tool- or ecosystem-mandated name keep that name instead of being renamed to kebab-case. This covers two kinds of file:

- **Files everyone recognizes by their standard name**: `README.md`, `AGENTS.md`, `LICENSE`, `CHANGELOG.md`, `CONTRIBUTORS.md`, `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `SECURITY.md`.
- **Files whose name is dictated by the tool that reads them**: `.copier-answers.yml`, `.editorconfig`, `.gitignore`, `.gitattributes`, `.git-blame-ignore-revs`, `.nvmrc`, `dprint.json`, `.cspell.json`, `.markdownlint.yml`, `.markdownlint-cli2.yaml`, `.betterleaks.toml`, `.betterleaksignore`, `package.json`, `global.json`, `Directory.Build.props`, `Directory.Packages.props`, `packages.lock.json`, `Properties/launchSettings.json`, `.github/ISSUE_TEMPLATE/`, `.github/pull_request_template.md`. Renaming these would simply stop the tool from finding them.

## PascalCase Inside a C# Project

Inside a C# project's own source tree, directories and files switch to **PascalCase** — a type named `TaskService` in the services project lives in `source/web-api/services/Tasks/TaskService.cs`, inside the `Tasks` folder of its module. This follows the standard .NET convention of naming a file after the single type it contains, and grouping related types into a PascalCase namespace folder.

The project's own top-level folder still follows the repository's kebab-case rule. The switch to PascalCase only happens once you are inside the project, looking at its namespaces and types.

## Project Files Are Named After Their Root Namespace

A `.csproj` file is named after the root namespace of the project it holds, which is the root namespace of the web API, `[[ root_namespace ]]`, followed by the part of the web API the project holds:

- The host — `source/web-api/host/[[ root_namespace ]].Host.csproj`
- A layer — `source/web-api/services/[[ root_namespace ]].Services.csproj`, and likewise for the controllers, the repositories, and the gateways

A project's file name is also its assembly name and the namespace of its code (see [namespaces and assembly names](#namespaces-and-assembly-names)), so it always has to be a valid namespace. A project file's base name therefore deliberately does **not** match its directory name. The directory says where the project sits in the repository. The file says what the project is called.

## Solution Files Are Named After the Product

A `.slnx` file is named after the product, spaces included, followed by the part of the product the solution holds:

- The web API — `source/web-api/[[ product_name ]] Web API.slnx`

A solution is opened by people and never referenced by code, so it takes the product's display name rather than a namespace. The suffix keeps the solutions of different parts of the product apart, so that a solution for another part, added later, never has the same name as the solution of the web API. Only a solution that holds the whole product would take the product name alone.

## Namespaces and Assembly Names

- The **namespace** of a project is its file's base name, `[[ root_namespace ]].Services` for the services project, and a folder inside the project adds a segment, as in `[[ root_namespace ]].Services.Tasks`.
- The **assembly name** is the project file's base name as well, so the assembly of the services project is `[[ root_namespace ]].Services.dll`.

## One Type per File

A C# file declares one top-level type, and is named after it. A type that only supports another one gets a file of its own, or becomes a nested type of the type it supports. See [C# style](csharp-style.md).

## Related

- [Architecture](../architecture.md) — where these directories and files sit in the repository.
- [C# style](csharp-style.md) — the naming rules that apply once you are inside a C# file.
- [Markdown style](markdown-style.md) — how the articles inside them are written.

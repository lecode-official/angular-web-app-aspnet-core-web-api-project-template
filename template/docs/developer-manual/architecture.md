# Architecture

This article covers how the repository is laid out, how the web API is structured into layers and modules, and how its .NET projects are configured.

## Repository Layout

The repository is organized into a few top-level directories:

- [`source/web-api/`](../../source/web-api/) — the web API, an ASP.NET Core solution.
- [`docs/`](../README.md) — this documentation.
- [`design/`](../../design/) — logo and brand assets. See the [logo design](logo-design.md) guide that governs them.
- [`.github/`](../../.github/) — the issue forms and the pull request template (see [GitHub workflow](conventions/github-workflow.md)).

Top-level files round out the repository. [`README.md`](../../README.md) is the project's front door, [`CHANGELOG.md`](../../CHANGELOG.md) records what changed in each version, [`CONTRIBUTORS.md`](../../CONTRIBUTORS.md) lists everyone who has contributed, and [`LICENSE`](../../LICENSE) is the full text of the license. [`CONTRIBUTING.md`](../../CONTRIBUTING.md), [`CODE_OF_CONDUCT.md`](../../CODE_OF_CONDUCT.md) and [`SECURITY.md`](../../SECURITY.md) round out the community-facing files a repository host recognizes by name. [`global.json`](../../global.json) pins the exact .NET SDK version, and [`Directory.Build.props`](../../Directory.Build.props) and [`Directory.Packages.props`](../../Directory.Packages.props) hold the build settings and the package versions of every .NET project (see [shared build settings](#shared-build-settings)). The configuration of the code formatter and the linters lives at the repository root too, where each tool discovers it on its own, next to [`package.json`](../../package.json), which installs them, and [`.nvmrc`](../../.nvmrc), which pins the Node.js version they run on (see [tooling](tooling/README.md)).

## Layers and Tiers

A **tier** is a part of the system that is deployed and runs on its own, such as the web API, the web app, or the database. A **layer** is a part of the code inside one tier. The rest of this article is about the layers of the web API.

## The Layers of the Web API

The web API is split into four closed layers. Each layer only talks to the one directly below it, never past it:

- **Controllers** — the presentation layer. The controllers of the HTTP interface, which are classes deriving from `ControllerBase` rather than minimal APIs, their request and response models, and authentication. No business logic.
- **Services** — the business logic, also called use cases. The business rules, the invariants, and the authorization rules, such as who may change a resource. A service works with IDs for identities, and may use any number of repositories.
- **Repositories** — the persistence of one entity each. A repository gives a collection-like view of its entity, and combines the data sources it needs, such as the database and a cache, keeping them consistent. It holds no business rules, only reading, writing, and the validation that keeps its sources consistent.
- **Gateways** — the data access. A gateway is a thin wrapper around one external source, such as the database, a cache, or an external service.

The names are the conventional ones, but not the only ones in use. Elsewhere, a gateway is also called an adapter or a client, a service a use case or an application service, and a controller an endpoint.

## The Dependency Rule

The service layer owns the interfaces of the repositories it needs, written in terms of its own domain model, and the repository layer implements them. So the repositories depend on the services, not the other way around, although the services call the repositories:

- **The business rules decide what they need from storage**, instead of adapting to what a repository happens to offer.
- **A service can be tested without any persistence**, against a fake of the interface it owns.
- **One model translation goes away**, since a repository returns the domain model of the service directly.

The same applies to a gateway that has to be replaceable: the layer that uses it owns its interface.

## A Model at Every Boundary That Protects Something

Three kinds of models cross a boundary, and each one protects something:

- **The request and response models** of the controllers are the public contract of the API. They change only when the contract does.
- **The domain model** of the services is what the business rules are written against.
- **The row models** of the gateways mirror the data sources.

They are mapped onto each other with [Mapperly](https://mapperly.riok.app/), which generates the mappers at compile time. No model is added only for symmetry. Where two neighboring models would be identical and nothing needs protecting, one of them is used on both sides.

## Modules

The code is sliced by business area first, and by layer second. Every business area is a module, with its own part of each layer and an explicit public API, so that a feature stays within its module and modules cannot tangle. A module is a folder, and a namespace, in each layer project, such as `<Module>/` in the controllers project and `<Module>/` in the services project. Code that several modules share lives in a module of its own.

The layers are enforced by the project references (see [solution and projects](#solution-and-projects)): a layer project cannot use a type of a layer it does not reference. Within a layer project, the boundaries between the modules are a convention.

One project per layer is deliberately where the web API starts, because a project per module and layer would multiply the projects long before there are enough modules to justify them. When the web API outgrows it, because a layer project has become too large to build and find one's way around in, or because the boundaries between its modules need to be enforced rather than agreed on, a layer project can be split into one project per module. The module's folder becomes a project of its own, in a directory of the same name, such as `source/web-api/services/tasks/[[ root_namespace ]].Services.Tasks.csproj`. Its namespace stays what the folder's namespace was, so the code that uses it does not change. The dependency rule stays the same as well: a module project references the projects of the layers its layer references, and the module projects whose public API it uses. The boundaries between the modules then become project references too, which the compiler enforces.

## Transactions

A transaction is decided explicitly, never left to chance:

- **A unit of work spans the repositories one service call uses**, and one service call changes one aggregate.
- **A change that has to reach more than one source**, such as the database and a cache, goes through an outbox instead of hoping that both writes succeed.

## Thin Services Are Accepted

For plain CRUD, a service often only forwards a call to its repository. That is accepted on purpose: the layer is still the place where a business rule goes once one appears, and skipping it would let a controller reach past it. Only a list that needs a read-optimized query, such as a paged list, gets a query of its own, and the service still scopes it to the caller.

## Solution and Projects

[`source/web-api/[[ product_name ]] Web API.slnx`](../../source/web-api/) is the solution file, in the newer XML-based `.slnx` format rather than the classic `.sln` format. It groups five projects, the host and one per layer, each in a directory of its own under `source/web-api/`:

- **`host/`** — `[[ root_namespace ]].Host`, which references every layer.
- **`controllers/`** — `[[ root_namespace ]].Controllers`, which references the services.
- **`services/`** — `[[ root_namespace ]].Services`, which references no other project.
- **`repositories/`** — `[[ root_namespace ]].Repositories`, which references the services and the gateways.
- **`gateways/`** — `[[ root_namespace ]].Gateways`, which references no other project.

The **host** is the application that is run and deployed. Its `Program.cs` configures the web server and the middleware pipeline, and it is the composition root: the one place that references every layer and registers its types with the dependency injection container, so that no layer has to know about the implementations of the layer below it. Its project file registers the controllers project as an application part explicitly, so that every controller added to it is found. The Web SDK would otherwise decide that by itself, but only again when the list of references changes, so the first controller of a project that was built before would not be found until a clean build. Its launch profile, `Properties/launchSettings.json`, starts it on <http://localhost:5100> in the `Development` environment, for `dotnet run` and for the debugger alike.

The **controllers** project references ASP.NET Core through a framework reference, since a class library does not reference it on its own. The **repositories** project references the services project although the services call the repositories, as [the dependency rule](#the-dependency-rule) describes.

All five target `[[ target_framework ]]`, enable `<Nullable>` and `<ImplicitUsings>`, and set `<GenerateDocumentationFile>`, so that a missing XML documentation comment on a public member is reported (see [C# style](conventions/csharp-style.md)). None of them is packable: the web API is deployed as an application, never published as a NuGet package.

## Shared Build Settings

[`Directory.Build.props`](../../Directory.Build.props) at the repository root holds the build settings every .NET project shares, which is the dependency audit (see [dependency management](conventions/dependency-management.md#vulnerability-audit)). MSBuild only imports the `Directory.Build.props` closest to a project, so [`source/web-api/Directory.Build.props`](../../source/web-api/Directory.Build.props) imports the root one explicitly before it adds the settings of the web API's projects: the target framework, nullable reference types, implicit usings, the documentation file, the lock files, the assembly metadata, and the build output below.

[`Directory.Packages.props`](../../Directory.Packages.props) turns on Central Package Management: it declares the version of every NuGet package, and the project files reference packages without a version (see [dependency management](conventions/dependency-management.md)).

## Build Output

[`source/web-api/Directory.Build.props`](../../source/web-api/Directory.Build.props) redirects every project's `bin`/`obj` output out of its own folder and into the repository root's `build/web-api/<project folder name>/` instead — `build/web-api/host/`, `build/web-api/controllers/`, and so on — so that the source tree stays free of build output. It uses `$([System.IO.Path]::GetFileName($(MSBuildProjectDirectory)))` to read each project's own folder name at evaluation time, so the one file covers every project without listing them individually.

The entire `build/` directory is generated and covered by [`.gitignore`](../../.gitignore) — nothing under it is ever committed.

## Versioning and Licensing

[`CHANGELOG.md`](../../CHANGELOG.md) is the human-readable history of what each version changed. It is not generated from Git history, so it is updated by hand (see [changelog](conventions/changelog-entries.md)). Where the version number lives, and when it is raised, is covered in [versioning](conventions/versioning.md).

The project is licensed under `[[ license ]]`, and [`LICENSE`](../../LICENSE) carries the full text of that license.

## Related

- [C# style](conventions/csharp-style.md) — the coding conventions for the source.
- [File and naming conventions](conventions/file-and-naming-conventions.md) — why the directories and the project files are named the way they are.
- [Dependency management](conventions/dependency-management.md) — the pinned SDK, the package versions, and the lock files.
- [Tooling](tooling/README.md) — the linters, the code formatter, and the editor setup.
- [Contributing](contribution-guide.md) — how to propose and submit changes.

# Dependency Management

This article covers how dependencies — NuGet packages, but also the linters and the code formatter from [tooling](../tooling/README.md) — are pinned and locked in this repository.

## Exact Versions, Never Ranges

Every dependency is pinned to an exact version — never a floating range, a minimum-version range, or a wildcard. NuGet package versions are declared in one place, [`Directory.Packages.props`](../../../Directory.Packages.props) (Central Package Management), and look like this:

```xml
<PackageVersion Include="Humanizer" Version="2.14.1" />
```

not `Version="2.*"` or `Version="[2.14.1,)"`. A project file references the package without a version, `<PackageReference Include="Humanizer" />`, so two projects can never depend on different versions of the same package. The web API does not depend on any NuGet package yet, so the file only turns Central Package Management on. The same rule applies outside NuGet:

- The dprint plugins in [`dprint.json`](../../../dprint.json) are pinned to an exact release URL.
- `dprint`, `cspell`, its `@cspell/dict-*` dictionary packages, `markdownlint-cli2`, its link rule `markdownlint-rule-relative-links`, and `npm-run-all2` are pinned exactly in [`package.json`](../../../package.json).
- The Node.js version is pinned in [`.nvmrc`](../../../.nvmrc), and the npm version in the `packageManager` field of `package.json`.
- Betterleaks, which is not an npm package, is installed separately by every developer (see [secret scanning](../tooling/secret-scanning-betterleaks.md)).
- [`global.json`](../../../global.json) pins the exact .NET SDK version.

An upgrade is always a deliberate, visible change to a version string, never something that happens silently on the next install or restore.

## The Pinned SDK

[`global.json`](../../../global.json) pins the SDK to `[[ dotnet_sdk_version ]]` with `"rollForward": "disable"`, so a machine with a different patch level **fails outright** rather than silently substituting another toolchain. Even a newer patch does not satisfy it.

That is deliberate: it is what keeps the lock files below meaningful, since a different SDK can resolve a different dependency graph. Two settings soften the edges — `errorMessage` replaces the default SDK-not-found message with one that says where to get the right version, and `allowPrerelease: false` stops a preview SDK from ever being resolved.

Install the exact version from the [.NET downloads page](https://dotnet.microsoft.com/download/dotnet/10.0), or point `sdk.paths` at a repository-local SDK.

## Lock Files

Every project of the web API sets:

```xml
<RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>
```

which makes `dotnet restore` generate and verify a `packages.lock.json` next to the project, recording the exact resolved version and content hash of every direct and transitive dependency. These files are committed.

With them in place, `dotnet restore --locked-mode` fails loudly if the resolved graph would differ from what is locked — because a transitive dependency's range allows a newer release, for instance — instead of silently picking up a different set of packages than the last person who restored.

**When a package reference or a package version changes, run `dotnet restore` and commit the resulting `packages.lock.json` files alongside the change to the project file or `Directory.Packages.props`.** They move together.

## Vulnerability Audit

Every restore audits the dependencies for known vulnerabilities, and [`Directory.Build.props`](../../../Directory.Build.props) sets `NuGetAuditMode` to `all`, so the transitive dependencies are audited as well, not only the direct ones. A vulnerable package is reported as a warning. Upgrade the package, or the direct dependency that pulls it in, rather than suppressing the warning.

## Node.js Dependencies

The linters and the code formatter are npm packages, declared as `devDependencies` in [`package.json`](../../../package.json) and locked in `package-lock.json`, together with `npm-run-all2`, whose `run-s` runs the linters one after the other for `npm run lint` (see [tooling](../tooling/README.md)). The Node.js version itself is pinned in [`.nvmrc`](../../../.nvmrc), which `nvm use` selects.

Restore them with `npm ci`, never `npm install` — `npm ci` fails instead of silently updating the lock file when it would no longer match `package.json`. The only exception is the very first install, before any `package-lock.json` exists: `npm install` writes it, and it is committed straight away. The same goes for the `packages.lock.json` files, which the first `dotnet restore` writes.

Install scripts are blocked by default. The one package that genuinely needs one, `dprint`, is listed explicitly in the `allowScripts` map, keyed by exact name and version. A version bump means updating that key too, or the script silently stops being allowed.

## Raising Every Dependency Before a Release

Nothing that is pinned is ever upgraded implicitly. So every release has an issue that raises every dependency to its newest release, as the last item of its order (see [planning a release](github-workflow.md#planning-a-release)). It works through this list:

- **The NuGet packages** in `Directory.Packages.props`, with the lock files restored again.
- **The .NET SDK** in `global.json`, to the newest patch of its feature band, which also carries the newest security fixes of the runtime.
- **The npm packages** in `package.json`, including `packageManager`, the Node.js version in `.nvmrc` and the `engines` that go with it, and the dprint plugins in `dprint.json`, whose new versions can format differently, so every file is checked with them.

Each new version's release notes are read for anything that breaks, and a major release that needs more than a version bump gets an issue of its own instead.

## Related

- [Installing the tools](../development-setup/installing-the-tools.md) — running these installs on a fresh machine.
- [Tooling](../tooling/README.md) — what each of these dependencies does.
- [Architecture](../architecture.md) — where the project files that set these properties live.
- [Versioning](versioning.md) — how the project's own version moves.

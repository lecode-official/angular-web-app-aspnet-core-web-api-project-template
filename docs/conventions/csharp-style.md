# C# Style

This article covers how the C# files added to the template body are styled. The root of this repository holds no C# at all: every `.cs`, `.csproj` and `.slnx` file lives under [`template/source/web-api/`](../../template/source/web-api/), and becomes the generated project's code.

## The Generated Project's Rules Apply Unchanged

A C# file in the body follows the generated project's [C# style](../../template/docs/developer-manual/conventions/csharp-style.md) exactly, with no exception for being a template:

- An empty first line, then a file-scoped namespace, with additional `using` directives in a `#region Using Directives` block above it.
- `#region` blocks on every type, whatever its size, in the documented order: constructors, constants, fields, properties, methods, then interface implementations.
- An XML documentation comment on every member, including `private` ones (see [comments and documentation](comments-and-documentation.md)).
- Explicit access modifiers, explicit return types, and explicit type annotations instead of `var`.
- `sealed` classes by default, explicit `this.` on member access, expression-bodied members where the implementation is a single expression, and `camelCase` private fields without an underscore.
- Nullable reference types honored rather than silenced with `!`.

The reason is that the body's C# is the only C# a generated project starts with, and a generated project's first developer reads it as the pattern to follow. A file in the body that departs from the conventions is therefore not a local blemish. It is the example every generated project copies.

## Placeholders in C# Code

Only a few answers are safe inside C# code and the project files around it, because a placeholder is substituted textually and the result has to compile for every answer a consumer might give:

- **`[[ root_namespace ]]` is the only placeholder that becomes an identifier.** It names every project, as in `[[ root_namespace ]].Host`, and so every assembly and root namespace. A namespace declaration or `using` directive in the body derives from it in the same way, as in `[[ root_namespace ]].Services`. Its validator only accepts PascalCase identifiers separated by dots, which is what makes it valid. `Program.cs` uses top-level statements and declares no namespace of its own.
- **`[[ product_name ]]` never becomes an identifier.** It may contain spaces and dots. It is fine inside a string literal, in the project files' metadata, such as the `AssemblyTitle` of each project and the shared `Product`, and in the name of the solution file, which no code refers to.
- **Anything else stays out of code.** If a C# file seems to need another answer, it usually belongs in a project file or in `source/web-api/Directory.Build.props` instead, where the answers already feed `Product`, `Authors`, `Copyright` and the rest (see [questions](../project-template/questions.md)).

A placeholder inside a documentation comment changes that line's rendered width, which the [line length](line-length.md) article deals with.

## Ship Placeholders, Not Features

The C# in the body exists so that a freshly generated project builds and runs on day one, and so that its layers are in place before the first feature arrives. It is deliberately minimal: the host starts the web API and maps the controllers, and the projects of the other layers are empty.

Anything added to it has to be something every generated web app wants, because every consumer either keeps it or deletes it. A type that only some web apps need is a type most consumers delete by hand after every render, and a type they keep is one the template now has to maintain for them through `copier update`.

## Nothing Formats or Compiles a Body File in Place

A project file in the body is not a valid project until it is rendered: a project named `[[ root_namespace ]].Host.csproj` builds an assembly of that name, and a C# file with `namespace [[ root_namespace ]].Services;` in it does not parse. The root's [dprint configuration](../tooling/formatting-dprint.md) excludes `template/` for that reason, and the root's [Claude Code hooks](../tooling/claude-code-hooks.md) skip it too. Your editor's C# extension will report diagnostics against these files that mean nothing.

So formatting and compiling happen in a render:

1. Render a project, as described in [authoring](../project-template/authoring.md#verifying-a-change).
2. Run `npm run format` and `dotnet build source/web-api` in the rendered project.
3. Port any change the formatter made back into the template file by hand.

A body file that the generated project's own `dprint check` would reformat is a defect in the template, even if no tool in this repository reports it, because every generated project then fails its linters in a file nobody touched.

## Related

- [C# style](../../template/docs/developer-manual/conventions/csharp-style.md) — the full rule set of the generated project.
- [Comments and documentation](comments-and-documentation.md) — the documentation-comment wording and placement rules.
- [Line length](line-length.md) — what a placeholder does to a line's width.
- [File and naming conventions](file-and-naming-conventions.md) — placeholders in the file names around the code.
- [Architecture](../../template/docs/developer-manual/architecture.md) — the layers the projects stand for.

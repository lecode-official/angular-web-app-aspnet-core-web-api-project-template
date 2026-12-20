# C# Style

This article covers the conventions for the C# code of the web API in [`source/web-api/`](../../../source/web-api/). It is about style and structure on top of the language itself — for the repository layout the code lives in, see [architecture](../architecture.md).

## File Layout

Every file starts with an empty line, so that its first line of code, a comment, or a directive is set off from the top of the file. The empty line is part of the layout, not stray whitespace, so it is never removed.

Every file declares a file-scoped namespace (`namespace [[ root_namespace ]].Services;`), not a namespace block. Beyond the usings that `ImplicitUsings` already brings in, additional `using` directives are wrapped in a `#region Using Directives` block at the top of the file, above the namespace declaration. Without such directives, the namespace declaration comes right after the leading empty line.

Every type groups its members into `#region` blocks, regardless of file size — even a type with a single constructor and a single property uses regions. There is no size threshold below which regions are skipped.

Regions appear in this order: constructors, then constants, then fields, then properties, then methods, then interface implementations. Within the constants/fields/properties/methods categories, group first by kind (for example static methods before instance methods) and, within a kind, order by access modifier: `private` before `internal` before `protected` before `public` — so `#region Private Fields` precedes `#region Public Fields` when both exist. Typical region names are `#region Constructors`, `#region Private Fields`, `#region Public Constants` (for `const` members, kept separate from `#region Public Fields`), `#region Public Properties`, `#region Public Static Methods`, `#region Public Methods`, and `#region Protected Methods`. A region for the members that implement a specific interface, inside the *implementing* type, is named `#region <InterfaceName> Implementation` with **no** access modifier in the name (it is always `#region IHost Implementation`, never `#region Public IHost Implementation`), because an implementing member's accessibility is dictated by the interface, not chosen per member.

Inside an interface declaration itself, access modifiers are meaningful and follow the same rules as a class: an abstract member (one without a body) is implicitly, and must be declared, `public`. A member with a default implementation, however, may instead be declared `protected` or `private`, letting a default `public` method delegate a piece of its behavior to a `protected` method that implementers can override without replacing the whole implementation, or to a `private` helper that only other default implementations in the interface can call. Because the modifier carries real information here, interface regions are named the same way class regions are — `#region Public Methods`, `#region Protected Methods` — instead of dropping the modifier:

```csharp
public interface ITest
{
    #region Public Properties

    public string Name { get; }

    #endregion

    #region Public Methods

    public void Run() => this.OnRunning();

    #endregion

    #region Protected Methods

    protected void OnRunning() { }

    #endregion
}
```

## Documentation Comments

Every member has an XML documentation comment — public ones because `GenerateDocumentationFile` is enabled for every project, so the compiler reports a missing one, but `private` members are documented exactly the same way, for the same reason every other convention on this page exists: someone reading the source needs it. A `<summary>` explains not just what a member does, but why it exists and how it relates to the rest of the design — the reasoning belongs next to the code, not only in a commit message. Parameters and return values are documented with `<param>` and `<returns>`. When a member implements an interface member or overrides a base member and has nothing to add beyond what is already documented there, use `<inheritdoc/>` instead of repeating the text.

Prose inside documentation comments follows the same punctuation rule as the rest of the documentation: periods, not semicolons (see [Markdown style](markdown-style.md)).

A `<returns>` element always starts with "Returns", for example `<returns>Returns the exit code produced by the executed command.</returns>`.

C# keywords mentioned in documentation-comment prose — `null`, `true`, `false`, `default`, `sealed`, `internal`, and so on — are marked up with `<see langword="..."/>` rather than written as plain text or in a code span, for example `<see langword="null"/>` or `<see langword="sealed"/>`.

A documentation comment is XML, not Markdown, so backticks stay literal instead of rendering as a code span (see [code spans](markdown-style.md#code-spans-for-identifiers-paths-and-file-names) for the general rule). Reference a type or member with `<see cref="..."/>` (for example `<see cref="ControllerBase"/>`) so that it becomes a clickable link in IDE tooltips, and wrap anything else that is code — a file name, a literal value, a short snippet — in `<c>...</c>`.

## Plain Comments

A plain `//` comment inside a method body is not prose — it explains a non-obvious *why* (a hidden constraint, an ordering requirement, a workaround) that the code next to it does not already make clear. It follows the opposite punctuation rule from documentation comments and the rest of the documentation: sentences are separated by semicolons, and the last one takes no terminal punctuation.

```csharp
// The fallback is only registered if the consumer did not register one of their own, so that the type stays usable out of the box while still
// letting a caller replace the behavior entirely simply by registering their own implementation
```

Do not write a comment that only restates what the code already says. If removing it would not confuse a future reader, it should not be there.

## Members and Types

The rules that hold for every member, before the C#-specific ones below:

- **Every member declares its scope explicitly.** Write `private`, `protected`, `internal`, or `public`, even where it is the language default.
- **Every method declares its return type explicitly**, including `void`.
- **Keep explicit type annotations even where the type could be inferred.** An annotation is documentation, and it is the part a reader gets for free — so prefer `string[] arguments = [...]` over `var arguments = [...]`.
- **Model an absent value explicitly.** A nullable type means `null` is a real, handled case, not an oversight.
- **Type arguments are never broken across lines**, in any context — an implements or extends clause, an annotation, a constructor call, a method call.
- **A file declares exactly one top-level type.** A type that only supports another one still gets a file of its own, or becomes a nested type of the type it supports.

And the C#-specific ones:

- **Classes are `sealed` by default.** A type is only left unsealed when it is deliberately designed as a base class for extension. Where a type needs to reuse behavior from a sealed framework type it cannot inherit from (for example, a concrete host or builder from `Microsoft.Extensions.Hosting`), it wraps that type and forwards to it (composition) instead.
- **Prefer expression-bodied members** (`=>`) for members whose implementation is a single expression, including constructors, property getters, and simple methods.
- **Access instance members through `this.`** explicitly, even in a constructor or method where the name would resolve unambiguously without it.
- **Async methods are suffixed `Async`** and return `Task` or `Task<T>`. They accept a `CancellationToken` (typically the last parameter) whenever the work they do can meaningfully be canceled.
- **Prefer factory methods over public constructors** when a type has invariants to establish or work to do beyond simple field assignment. An `internal` constructor paired with a `public static` creation method (or a dedicated builder type) keeps construction explicit and controllable.
- **Interfaces are prefixed with `I`** (`IDisposable`), following the standard .NET convention.
- **Interface members declare their access modifier explicitly** (`public string Name { get; }`), even where it is `public`, the default for an interface member, matching the explicit style used elsewhere in this codebase (`this.`, `sealed`). A member with a default implementation may also be `protected` or `private` (see [file layout](#file-layout)).
- **Private fields are `camelCase`** with no leading underscore and no `_` prefix.

## Smaller Idioms

A few smaller idioms complete the rules above:

- **An `await` never uses `ConfigureAwait`.** The web API is an application, and ASP.NET Core has no synchronization context, so `ConfigureAwait(false)` would change nothing and only add noise.
- **Null checks use pattern matching**, `value is null` and `value is not null`, never `==` or `!=`.
- **An empty string is written as `string.Empty`**, never `""`.
- **Argument lists, array initializers, and collection initializers have no trailing comma.**
- **Arguments are validated with throw helpers** such as `ArgumentNullException.ThrowIfNull` and its siblings, not with an `if` statement that throws.
- **Primary constructors are not used**, because their parameters cannot carry XML documentation comments of their own.

## Nullability and Implicit Usings

Every project enables `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>` (see [architecture](../architecture.md)). Write code that is genuinely null-safe rather than silencing the analyzer with `!`. A nullable parameter or return type should mean that `null` is a real, handled case.

Where the null-forgiving operator `!` is genuinely needed, because the compiler cannot see a guarantee that the code relies on, it carries a justification comment: a plain comment that starts with `// !`, followed by a space, and says why the value cannot be `null`. It goes on the line above the statement, or, for a declaration, between the documentation comment and the declaration, so that the documentation comment stays the first thing above the member it documents.

```csharp
/// <summary>
/// Gets the name of the resource.
/// </summary>
// ! Every caller sets the name through the object initializer, which the required modifier cannot express here
public string Name { get; init; } = null!;
```

## Formatting

C# **is** formatted by [dprint](../tooling/formatting-dprint.md), through the Roslyn plugin configured in [`dprint.json`](../../../dprint.json). The plugin drives whitespace, newlines, and indentation only — it has no equivalent of the `csharp_style_*` or `dotnet_*` analyzer preferences. `.csproj` and `.slnx` files are formatted too, as XML, through an explicit association in the same configuration.

Indentation and basic whitespace also come from [`.editorconfig`](../../../.editorconfig) (4 spaces and no tabs, in `.csproj` and `.slnx` files too, LF line endings, and the 150-character maximum line length), which most editors, including Visual Studio Code, apply automatically.

## Enforcement

The compiler reports a missing documentation comment on a public member, since every project writes its documentation file, and dprint keeps the whitespace in shape. Everything else on this page is checked in review.

## Related

- [Comments and documentation comments](comments-and-documentation.md) — the required wording for every documentation comment.
- [Architecture](../architecture.md) — where these files live in the repository.
- [File and naming conventions](file-and-naming-conventions.md) — what the files and directories around them are called.
- [Line length](line-length.md) — the 150-character limit, which is also a lower limit for comments.
- [Markdown style](markdown-style.md) — the punctuation rule for prose versus plain comments governs both.
- [Formatting (dprint)](../tooling/formatting-dprint.md) — the formatter and its Roslyn plugin.

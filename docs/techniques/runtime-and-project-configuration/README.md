# Runtime and project configuration

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Advanced · **Applicability:** Narrow Special Case · **Risk:** Implementation Dependent · **Obscurity:** Uncommon

Project configuration can remove source from one file by moving it elsewhere. That is valid only when the competition explicitly provides or excludes the configuration.


<details>
<summary>On this page</summary>

- [Top-level statements](#top-level-statements)
- [Implicit and global usings](#implicit-and-global-usings)
- [Static imports and aliases](#static-imports-and-aliases)
- [Interactive environments and wrappers](#interactive-environments-and-wrappers)
- [Unsafe and low-level features](#unsafe-and-low-level-features)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Top-level statements

### Baseline

```csharp
class P{static void Main(){F();}}
```

### Golfed variant

```csharp
F();
```

C# 9 top-level statements remove an explicit `Program` type and `Main` method in a normal executable project. The generated entry point and permitted ordering are compiler features, not an interactive-script assumption. This comparison is valid only for a whole-program profile that permits top-level statements.

## Implicit and global usings

### Baseline

```csharp
using System;Console.WriteLine(1);
```

### Golfed variant

```csharp
Console.WriteLine(1);
```

The shorter source is valid only when the build supplies the `System` global using. An SDK project may provide namespaces automatically or declare a global using outside the measured file. A program score must state whether these facilities are supplied and whether the project file is counted.

## Static imports and aliases

For repeated output calls, compare full qualification with a static import.

### Baseline

```csharp
System.Console.WriteLine(x);System.Console.WriteLine(y);
```

### Golfed variant

```csharp
using static System.Console;WriteLine(x);WriteLine(y);
```

A type alias is another alternative:

```csharp
using M=System.Math;
```

can shorten repeated type qualification. Both pay an up-front cost and have a break-even point that must be measured across the complete program.

The advanced [break-even analysis](../advanced-and-obscure/break-even-aliasing.md) compares static imports, type aliases, and cached delegates with their complete declaration costs.

## Interactive environments and wrappers

REPLs, challenge platforms, and function-submission judges can provide imports, arguments, output capture, or helper functions. Their submissions are separate measurement profiles and must not be presented as standalone `.cs` programs.

The dated [code.golf C# profile](../../reference/code-golf-platform-profile.md)
records that platform's actual global usings, referenced assemblies, unsafe
setting, compiler/runtime version, and invariant-globalization environment.

## Unsafe and low-level features

Pointers, `stackalloc`, `Span<T>`, `MemoryMarshal`, and `Unsafe` are research candidates until a complete example demonstrates a source-length benefit. Their availability can depend on compiler options, packages, and runtime version.

## Boundaries and related techniques

- Top-level statements and implicit usings depend on the project profile.
- Imports count when the challenge measures a complete source file.
- Aliases can introduce ambiguous or frozen overload selection.
- Unsafe code requires an explicit compilation option and compatible runner.

See [break-even aliasing](../advanced-and-obscure/break-even-aliasing.md),
[modern language shortcuts](../advanced-and-obscure/modern-language-shortcuts.md),
and the [reference environment](../../reference/reference-environment.md).
For site-specific work, compare it with the [current code.golf profile](../../reference/code-golf-platform-profile.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Explicit `Main` to top-level statement | program | 33 | 4 | 29 |
| Explicit `System` import to implicit using | program | 34 | 21 | 13 |
| Static import across two calls | program | 56 | 54 | 2 |

## Entry metadata

- **Entry title:** Runtime and project configuration
- **Status:** `syntax-reviewed`
- **Categories:** `runtime-and-project-configuration`
- **Mechanisms:** `environment`, `compiler`
- **Minimum C#:** 9.0
- **Minimum runtime:** .NET 5
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/fundamentals/program-structure/top-level-statements>
  - <https://learn.microsoft.com/dotnet/core/project-sdk/overview#implicit-using-directives>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/using-directive>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/unsafe-code>

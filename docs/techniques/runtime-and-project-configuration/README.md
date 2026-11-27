# Runtime and project configuration

> **Level:** Advanced · **Applicability:** Narrow Special Case · **Risk:** Implementation Dependent · **Obscurity:** Uncommon

Project configuration can remove source from one file by moving it elsewhere. That is valid only when the competition explicitly provides or excludes the configuration.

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

## Unsafe and low-level features

Pointers, `stackalloc`, `Span<T>`, `MemoryMarshal`, and `Unsafe` are research candidates until a complete example demonstrates a source-length benefit. Their availability can depend on compiler options, packages, and runtime version.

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
- **Sources:** None recorded.

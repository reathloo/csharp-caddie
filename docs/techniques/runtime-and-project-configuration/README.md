---
title: Runtime and project configuration
status: syntax-reviewed
categories: [runtime-and-project-configuration]
mechanisms: [environment, compiler]
language-min: "9.0"
runtime-min: ".NET 5"
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [program]
level: advanced
applicability: narrow-special-case
risk: implementation-dependent
obscurity: uncommon
impact: structural
sources: []
---

# Runtime and project configuration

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


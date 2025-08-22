# C# Caddie

**The open encyclopedia of C# code-golf techniques.**

C# Caddie explains how short C# programs are built: which language rule makes
a transformation work, what it saves, and where it stops being correct.

```csharp
a=a+1;  // 6 bytes
a++;    // 4 bytes
```

The easy saving is two bytes. The useful knowledge is why the two statements
are equivalent here, and why they are not interchangeable in every expression.

> [!IMPORTANT]
> This is an advanced, documentation-first reference. `syntax-reviewed` means
> the example was checked against C# rules but may not have been compiled in the
> repository. Every assumption is part of the technique.

## Choose your route

| If you want to… | Start here |
|---|---|
| learn the scoring and correctness model | [Getting started](docs/getting-started/README.md) |
| find a technique for a specific problem | [Technique catalog](docs/techniques/catalog.md) |
| browse by language mechanism | [Technique map](docs/techniques/README.md) |
| study unusual compiler and runtime tricks | [Advanced techniques](docs/techniques/advanced-and-obscure/README.md) |
| see several techniques working together | [Combinations](docs/combinations/README.md) |
| avoid attractive but invalid rewrites | [Pitfalls](docs/pitfalls/README.md) |

## How to read an entry

Each entry follows the same route:

1. compare an exact **Baseline** with a **Golfed variant**;
2. identify the C# or .NET rule that permits the rewrite;
3. restrict it to an explicit equivalence domain;
4. compare characters and UTF-8 bytes at the same scope;
5. follow related techniques and combinations.

The short classification line below each page title tells you how difficult,
general, risky, and obscure the technique is. Detailed environment and source
metadata stays at the bottom so it does not interrupt the explanation.

## What this project optimizes

| Measured scope | What must be counted |
|---|---|
| Expression | the exact expression |
| Statement | the statement and required punctuation |
| Function | the complete submitted function or lambda |
| Program | the complete source under a declared build profile |

Characters and UTF-8 bytes are recorded separately. Scores from different
scopes cannot be compared directly. Start with
[challenge contracts and measurement](docs/getting-started/concepts-and-measurement.md)
before trusting a local saving.

## Reference profile

- **Language:** C# 14
- **Runtime:** .NET 10
- **Source:** UTF-8 without BOM, LF line endings
- **Stable corpus:** no preview features

A page may support older versions. Its minimum requirements appear in the final
`Entry metadata` section.

## Current state

The repository contains foundational guides, compiler-checked advanced entries,
multi-technique case studies, and an active research queue. The next evidence
layer is reproducible snippet compilation, behavioral comparison, and generated
byte measurements.

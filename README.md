# C# Caddie

**The open encyclopedia of C# code-golf techniques.**

[Start learning](docs/getting-started/README.md) ·
[Explore exceptional techniques](docs/techniques/exceptional-leverage.md) ·
[Browse the catalog](docs/techniques/catalog.md) ·
[Reproduce evidence](verification/README.md)

> [!WARNING]
> **Project status: pre-1.0 research preview.** The structure and advanced
> corpus are usable, but not every documented technique has reproducible
> behavioral verification yet. Evidence labels describe the current confidence
> of each entry.

C# Caddie explains how short C# programs are built: which language rule or
mathematical transformation makes a technique work, what it saves, and where
it stops being correct. Read the encyclopedia directly on GitHub; no setup is
needed unless you want to run the verification tools.

## Beyond local syntax

The specialist collection follows transformations that can remove entire
tables, loops, and intermediate structures:

| Starting structure | Alternative representation |
|---|---|
| a dynamic-programming array | [parallel digits of one `BigInteger`](docs/techniques/advanced-and-obscure/big-integer-digit-vectorization.md) |
| a finite transition table | [an algebraic state encoding](docs/techniques/advanced-and-obscure/algebraic-state-encodings.md) |
| an embedded vocabulary | [runtime metadata as data](docs/techniques/advanced-and-obscure/runtime-metadata-as-data.md) |
| a local-event simulation | [a conservation-law calculation](docs/problem-solving/patterns/conservation-law-counting.md) |

The [Exceptional leverage](docs/techniques/exceptional-leverage.md) selection
explains the measured gains, applicable domains, and evidence behind these
mechanisms. Foundational transformations remain part of the same reference.

<details>
<summary>A small example: why assumptions matter even for two bytes</summary>

```csharp
a=a+1;  // 6 bytes
a++;    // 4 bytes
```

The easy saving is two bytes. The useful knowledge is why the two statements
are equivalent here, and why they are not interchangeable in every expression.

</details>

> [!IMPORTANT]
> This is an advanced, documentation-first reference. `syntax-reviewed` means
> the example was checked against C# rules but may not have been compiled in the
> repository. Every assumption is part of the technique.

## Choose your route

Start with the question you have now. Each route reveals more detail only when
you need it.

| Your goal | Start here |
|---|---|
| learn the rules and build a correct baseline | [Getting started](docs/getting-started/README.md) |
| shorten an algorithmically difficult solution | [Problem-solving map](docs/problem-solving/README.md) |
| find the most unusual structure-removing techniques | [Exceptional leverage](docs/techniques/exceptional-leverage.md) |
| look up a specific C# shortening mechanism | [Technique map](docs/techniques/README.md) |
| study several techniques working together | [Combinations and solution studies](docs/combinations/README.md) |

<details>
<summary><strong>More focused routes</strong></summary>

- [Project roadmap](ROADMAP.md)
- [Reproduce technique evidence](verification/README.md)
- [Complete technique catalog](docs/techniques/catalog.md)
- [Advanced and obscure techniques](docs/techniques/advanced-and-obscure/README.md)
- [Expert practice](docs/getting-started/expert-practice.md)
- [Cross-language transfer](docs/getting-started/cross-language-transfer.md)
- [Pitfalls and false optimizations](docs/pitfalls/README.md)
- [Current code.golf platform profile](docs/reference/code-golf-platform-profile.md)
- [Reference and editorial rules](docs/reference/README.md)
- [Research program and evidence queue](research/README.md)

</details>

## From challenge to short program

```text
contract → problem signature → algorithm or representation
         → C# techniques → combinations → verification
```

The [problem-solving map](docs/problem-solving/README.md) covers the structural
half of this route. The [technique map](docs/techniques/README.md) covers the
C#-specific half.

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
multi-technique solution studies, and an active research queue. A compact
[verification module](verification/README.md) now reproduces the first measured
Baseline/Golfed comparisons; the next evidence layer expands that registry and
adds generated reports and broader coverage. The existing CI runs the
registered comparisons; it does not verify every example in the encyclopedia.

## Reproduce a comparison

With the .NET 10 SDK installed, run from the repository root:

```sh
dotnet run --project tools/Caddie.Verify -- verify
```

Read the [verification guide](verification/README.md) for measurement commands
and the limits of differential testing. Development priorities are recorded in
the [roadmap](ROADMAP.md). Editorial requirements, source handling, and citation
information are available in [Contributing](CONTRIBUTING.md),
[Source policy](docs/reference/source-policy.md), and [CITATION.cff](CITATION.cff).

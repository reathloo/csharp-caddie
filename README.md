# C# Caddie

**A practical encyclopedia of C# code-golf techniques, problem-solving patterns, and reproducible byte savings.**

[![Verify](https://github.com/reathloo/csharp-caddie/actions/workflows/verify.yml/badge.svg)](https://github.com/reathloo/csharp-caddie/actions/workflows/verify.yml)

[Start learning](getting-started/README.md) ·
[Browse techniques](techniques/README.md) ·
[Rethink a problem](problem-solving/README.md) ·
[Explore the catalog](techniques/catalog.md) ·
[Reproduce evidence](verification/README.md)

C# Caddie explains why short C# works: the language rule or structural idea
behind a saving, its exact measurement scope, and the boundary where it stops
being correct. Everything is readable directly on GitHub; the .NET SDK is only
needed to reproduce registered comparisons.

## Start with your goal

| I want to… | Go to |
|---|---|
| learn the measurement rules and build a correct baseline | [Getting started](getting-started/README.md) |
| find a C# syntax, API, compiler, or runtime technique | [Techniques](techniques/README.md) |
| change the algorithm, representation, or search strategy | [Problem solving](problem-solving/README.md) |
| combine several mechanisms in one measured example | [Combination studies](combinations/README.md) |
| reject attractive but invalid shortcuts | [Pitfalls](pitfalls/README.md) |
| inspect open hypotheses and tooling ideas | [Research](research/README.md) |

## Browse techniques by depth

| Collection | What you will find |
|---|---|
| [Foundations](techniques/foundations/README.md) | broadly useful C# golf mechanics: types, operators, loops, strings, LINQ, formatting, and I/O |
| [Advanced](techniques/advanced/README.md) | structural encodings, packed representations, synthesis, modern APIs, and proof-sensitive rewrites |
| [Obscure](techniques/obscure/README.md) | rare compiler, runtime, exception, `dynamic`, unsafe, and environment-dependent techniques |

Difficulty and obscurity are not the same. **Advanced** entries usually demand
more involved reasoning; **Obscure** entries are separated because they are
unusual, counterintuitive, or especially environment-sensitive.

## From challenge to short program

```text
contract → correct baseline → problem signature → representation
         → C# techniques → combinations → verification
```

The [problem-solving map](problem-solving/README.md) covers the structural half
of this route. It also gives unconventional approaches their own visible home:
[Flaky solutions](problem-solving/flaky-solutions.md) measures deliberate
partial-success candidates, while [Cheeses](problem-solving/cheeses.md) records
generator, judge, runtime, and contract shortcuts.

> [!IMPORTANT]
> Every assumption is part of the technique. A shorter fragment is evidence of
> a saving only when both variants have the same scope and declared behavior.

## How entries are organized

Each technique page aims to provide:

1. an exact **Baseline** and **Golfed variant**;
2. the C#/.NET or mathematical reason the rewrite works;
3. constraints and a concrete failure boundary;
4. character and UTF-8-byte counts at the same scope;
5. an evidence status and links to related mechanisms.

Use the [complete catalog](techniques/catalog.md) when you want to filter by
mechanism, status, risk, or topic instead of browsing by depth.

## Reproduce the checked examples

The reference profile is **C# 14 on .NET 10**, with UTF-8 source without a BOM.
Run the registered differential checks from the repository root:

```sh
dotnet run --project tools/Caddie.Verify -- verify
```

The [verification guide](verification/README.md) explains measurement, generated
reports, documentation checks, and the limits of the current evidence. Shared
terminology and platform assumptions live in the [reference desk](reference/README.md).

# Obscure techniques

[C# Caddie](../../README.md) · [Techniques](../README.md) · [Catalog](../catalog.md)

Obscure techniques are unusual, counterintuitive, or tightly coupled to a
compiler, runtime, wrapper, or execution environment. They are separated for
discoverability, not presented as universally better than ordinary C#.

| Technique | Unusual leverage | Primary risk |
|---|---|---|
| [`dynamic` declarations and phase-typed state](dynamic-declaration-compression.md) | share a declaration across unrelated runtime types | runtime binding changes semantics and failures |
| [Exception-terminated iteration](exception-terminated-iteration.md) | replace a loop bound with a deterministic failure | exception timing and judge observation |
| [LINQ terminal operators as loop shells](linq-terminal-operators-as-loop-shells.md) | use enumeration and a writable lambda parameter without needing the result | empty input, overload, and side-effect order |
| [Numeric-domain abuse](numeric-domain-abuse.md) | carry state through NaN, overflow, masks, or signed behavior | narrow numeric and environment domain |
| [Runtime metadata as data](runtime-metadata-as-data.md) | use framework-resident names as a dictionary | version, localization, and runtime stability |
| [Unsafe pointer sentinels](unsafe-pointer-sentinels.md) | remove indices and bounds through terminated pointer traversal | unsafe context and memory assumptions |
| [`void` calls as false predicates](void-calls-as-false-predicates.md) | turn a side effect into a compiler-specific predicate shape | Roslyn implementation dependence |

> [!WARNING]
> Treat every environment assumption as part of the submission. A local pass
> does not establish that another compiler, runtime, culture, or judge exposes
> the same behavior.

Prefer [Foundations](../foundations/README.md) or
[Advanced techniques](../advanced/README.md) when they remove the same source
without the additional dependency.

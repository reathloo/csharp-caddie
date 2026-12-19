# Obscure techniques

[C# Caddie](../../README.md) · [Techniques](../README.md) · [Catalog](../catalog.md)

Obscure techniques are rare, counterintuitive, or unusual, especially when they
depend on compiler details, runtime behavior, exceptional language mechanisms,
unsafe code, or a specific environment. This classification has precedence over
difficulty: an unusual technique belongs here even when applying it is simple.

| Technique | Unusual leverage | Primary risk |
|---|---|---|
| [Algebraic state encodings](algebraic-state-encodings.md) | relabel a finite machine until its table becomes arithmetic | proof, decoding, and narrow state-space assumptions |
| [ASCII low-bit projections](ascii-low-bit-projections.md) | use accidental low-bit structure as a parser or classifier | exact alphabet and collision boundaries |
| [Base conversion as decompression](base-conversion-decompression.md) | make numeric formatting expand embedded data | restricted alphabets and complete decoder cost |
| [BigInteger digit-vector DP](big-integer-digit-vectorization.md) | update many logical lanes through one integer operation | carry separation, sign, and import cost |
| [Compound-assignment conversions](compound-assignment-conversions.md) | combine mutation, single evaluation, and implicit narrowing | type- and evaluation-order semantics |
| [Conservation-law counting](conservation-law-counting.md) | replace event simulation with a fixed potential difference | domain proof and overflow |
| [`dynamic` declarations and phase-typed state](dynamic-declaration-compression.md) | share a declaration across unrelated runtime types | runtime binding changes semantics and failures |
| [Exception-terminated iteration](exception-terminated-iteration.md) | replace a loop bound with a deterministic failure | exception timing and judge observation |
| [LINQ terminal operators as loop shells](linq-terminal-operators-as-loop-shells.md) | use enumeration and a writable lambda parameter without needing the result | empty input, overload, and side-effect order |
| [Numeric-domain abuse](numeric-domain-abuse.md) | carry state through NaN, overflow, masks, or signed behavior | narrow numeric and environment domain |
| [Next fixed-popcount mask](next-fixed-popcount-mask.md) | jump to the next same-size subset through low-bit arithmetic | zero input, overflow, and ordering constraints |
| [Pattern captures as temporaries](pattern-captures-as-temporaries.md) | bind an expression-local value through pattern matching | definite assignment and expression shape |
| [Runtime metadata as data](runtime-metadata-as-data.md) | use framework-resident names as a dictionary | version, localization, and runtime stability |
| [Side-effect expression weaving](side-effect-expression-weaving.md) | make one expression perform state, control, and output roles | evaluation order and skipped effects |
| [State-role fusion](state-role-fusion.md) | make one carrier preserve several live obligations | collisions, liveness, and recovery cost |
| [Tuple expression sequencing](tuple-expression-sequencing.md) | sequence effects and select one tuple field | evaluation order and tuple overhead |
| [Unicode character packing](unicode-character-packing.md) | store several payload values per source scalar | source encoding, lexical validity, and byte expansion |
| [Unsafe pointer sentinels](unsafe-pointer-sentinels.md) | remove indices and bounds through terminated pointer traversal | unsafe context and memory assumptions |
| [`void` calls as false predicates](void-calls-as-false-predicates.md) | turn a side effect into a compiler-specific predicate shape | Roslyn implementation dependence |

> [!WARNING]
> Treat every environment assumption as part of the submission. A local pass
> does not establish that another compiler, runtime, culture, or judge exposes
> the same behavior.

Prefer [Foundations](../foundations/README.md) or
[Advanced techniques](../advanced/README.md) when they remove the same source
without the additional dependency.

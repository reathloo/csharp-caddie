# Technique catalog

[C# Caddie](../README.md) · [Techniques](README.md) · [Exceptional leverage](exceptional-leverage.md)

This is the complete lookup table. Folder placement supports browsing; the
level and evidence columns describe each entry independently.

## Foundations

| Entry | Primary topic | Level | Status |
|---|---|---|---|
| [Declarations and types](foundations/declarations-and-types.md) | inference and target typing | Foundational | `syntax-reviewed` |
| [Operators and Boolean logic](foundations/operators-and-booleans.md) | value-producing operators | Foundational | `syntax-reviewed` |
| [Control flow and loops](foundations/control-flow-and-loops.md) | loop structure and state | Intermediate | `syntax-reviewed` |
| [Arithmetic and numerics](foundations/arithmetic-and-numerics.md) | bounded identities | Intermediate | `syntax-reviewed` |
| [Bitwise operations](foundations/bitwise-operations.md) | masks, shifts, packed state | Advanced | `syntax-reviewed` |
| [Characters and Unicode](foundations/characters-and-unicode.md) | encoding and character arithmetic | Intermediate | `syntax-reviewed` |
| [Strings and text](foundations/strings-and-text.md) | slicing and construction | Intermediate | `syntax-reviewed` |
| [Data packing and lookups](foundations/data-packing-and-lookups.md) | representation and decoding | Advanced | `syntax-reviewed` |
| [Collections and LINQ](foundations/collections-and-linq.md) | pipelines and method groups | Intermediate | `syntax-reviewed` |
| [Input and output](foundations/input-and-output.md) | parsing and streaming | Foundational | `syntax-reviewed` |
| [Formatting](foundations/formatting.md) | format strings | Intermediate | `syntax-reviewed` |
| [Functions, lambdas, and recursion](foundations/functions-lambdas-and-recursion.md) | signatures and recurrence | Intermediate | `syntax-reviewed` |
| [Pattern matching](foundations/pattern-matching.md) | tests and value selection | Advanced | `syntax-reviewed` |
| [Compiler and language rules](foundations/compiler-and-language-rules.md) | parsing and inference | Advanced | `syntax-reviewed` |
| [Runtime and project configuration](foundations/runtime-and-project-configuration.md) | environment overhead | Advanced | `syntax-reviewed` |
| [Bounded recurrence state](foundations/bounded-state-recurrences.md) | fixed-history state compression | Intermediate | `tested` |
| [Grid linearization](foundations/grid-linearization.md) | rectangular traversal encoding | Intermediate | `tested` |
| [Gray-code traversal](foundations/gray-code-traversal.md) | single-bit-change state ordering | Intermediate | `tested` |
| [Pass fusion and streaming](foundations/pass-fusion-and-streaming.md) | storage and traversal removal | Intermediate | `tested` |
| [Symmetry and periodicity](foundations/symmetry-and-periodicity.md) | canonical reduction and formula | Intermediate | `tested` |

## Advanced

| Entry | Primary mechanism | Level | Status |
|---|---|---|---|
| [Algorithmic transformations](advanced/algorithmic-transformations.md) | structural rewrites | Advanced | `syntax-reviewed` |
| [Break-even aliasing](advanced/break-even-aliasing.md) | fixed versus repeated cost | Expert | `compiled` |
| [Equivalent-output search](advanced/equivalent-output-search.md) | accepted representative selection | Advanced | `tested` |
| [Finite-domain behavior](advanced/finite-domain-behavior.md) | computation to bounded behavior map | Advanced | `tested` |
| [Inverse string lookups](advanced/inverse-string-lookups.md) | inverse map and finite state | Advanced | `compiled` |
| [Modern language shortcuts](advanced/modern-language-shortcuts.md) | recent compiler features | Expert | `compiled` |
| [Modern LINQ operators](advanced/modern-linq-operators.md) | selector and grouping removal | Advanced | `compiled` |
| [Packed bitset lookups](advanced/packed-bitset-lookups.md) | integer truth tables | Expert | `compiled` |
| [Primitive generic math](advanced/primitive-generic-math.md) | static abstract numeric APIs | Expert | `compiled` |
| [Regex transducers](advanced/regex-transducers.md) | matching, traversal, and rebuilding | Expert | `draft` |
| [Search-synthesized hashes](advanced/search-synthesized-hash-lookups.md) | finite-domain synthesis | Expert | `compiled` |
| [Telescoping state differences](advanced/telescoping-state-differences.md) | state cancellation inside an aggregate | Expert | `tested` |

## Obscure

| Entry | Primary mechanism | Level | Status |
|---|---|---|---|
| [Algebraic state encodings](obscure/algebraic-state-encodings.md) | state relabeling and modular recurrence | Expert | `tested` |
| [ASCII low-bit projections](obscure/ascii-low-bit-projections.md) | encoding and bit projection | Expert | `compiled` |
| [Base conversion as decompression](obscure/base-conversion-decompression.md) | numeric carrier and library decoder | Expert | `compiled` |
| [BigInteger digit-vector DP](obscure/big-integer-digit-vectorization.md) | packed parallel state update | Expert | `tested` |
| [Compound-assignment conversions](obscure/compound-assignment-conversions.md) | conditional narrowing and single evaluation | Advanced | `tested` |
| [Conservation-law counting](obscure/conservation-law-counting.md) | fixed-delta potential | Expert | `tested` |
| [`dynamic` declarations and phase-typed state](obscure/dynamic-declaration-compression.md) | mixed declarations and runtime binding | Expert | `compiled` |
| [Exception-terminated iteration](obscure/exception-terminated-iteration.md) | exception sentinel | Expert | `compiled` |
| [LINQ terminal operators as loop shells](obscure/linq-terminal-operators-as-loop-shells.md) | terminal enumeration and writable lambda state | Expert | `tested` |
| [Numeric-domain abuse](obscure/numeric-domain-abuse.md) | floating sentinels and overflow | Expert | `compiled` |
| [Next fixed-popcount mask](obscure/next-fixed-popcount-mask.md) | constant-size subset successor | Expert | `tested` |
| [Pattern captures as temporaries](obscure/pattern-captures-as-temporaries.md) | expression-local binding | Expert | `tested` |
| [Runtime metadata as data](obscure/runtime-metadata-as-data.md) | framework-resident dictionary | Expert | `compiled` |
| [Side-effect expression weaving](obscure/side-effect-expression-weaving.md) | evaluation order and state | Expert | `compiled` |
| [State-role fusion](obscure/state-role-fusion.md) | several obligations in one carrier | Expert | `draft` |
| [Tuple expression sequencing](obscure/tuple-expression-sequencing.md) | left-to-right evaluation and result selection | Expert | `tested` |
| [Unicode character packing](obscure/unicode-character-packing.md) | multi-value Unicode carrier | Expert | `compiled` |
| [Unsafe pointer sentinels](obscure/unsafe-pointer-sentinels.md) | pointers and terminators | Expert | `compiled` |
| [`void` calls as false predicates](obscure/void-calls-as-false-predicates.md) | compiler-specific expression classification | Expert | `environment-dependent` |

## Combination studies

| Entry | Mechanisms combined |
|---|---|
| [Reverse digits while writing](../combinations/reverse-digits-while-writing.md) | loop state, arithmetic, streaming output |
| [String lookup table](../combinations/string-lookup-table.md) | character representation, target typing, direct indexing |
| [Packed alphabet lookup](../combinations/packed-alphabet-lookup.md) | character offsets, bit packing, branch removal |
| [Inverse-map packed lookup](../combinations/inverse-map-packed-lookup.md) | `IndexOf`, finite-domain encoding, packed output |
| [Flatten a grid while writing](../combinations/flatten-grid-while-writing.md) | flattened loops, string data, postfix state |
| [Fold ASCII digits with LINQ](../combinations/ascii-digit-fold.md) | character arithmetic, `Sum`, expression body |

For open or unverified ideas, continue to the [research program](../research/README.md).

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

## Advanced

| Entry | Primary mechanism | Level | Status |
|---|---|---|---|
| [Algorithmic transformations](advanced/algorithmic-transformations.md) | structural rewrites | Advanced | `syntax-reviewed` |
| [Algebraic state encodings](advanced/algebraic-state-encodings.md) | state relabeling and modular recurrence | Expert | `tested` |
| [ASCII low-bit projections](advanced/ascii-low-bit-projections.md) | encoding and bit projection | Expert | `compiled` |
| [Base conversion as decompression](advanced/base-conversion-decompression.md) | numeric carrier and library decoder | Expert | `compiled` |
| [BigInteger digit-vector DP](advanced/big-integer-digit-vectorization.md) | packed parallel state update | Expert | `tested` |
| [Break-even aliasing](advanced/break-even-aliasing.md) | fixed versus repeated cost | Expert | `compiled` |
| [Compound-assignment conversions](advanced/compound-assignment-conversions.md) | conditional narrowing and single evaluation | Advanced | `tested` |
| [Inverse string lookups](advanced/inverse-string-lookups.md) | inverse map and finite state | Advanced | `compiled` |
| [Modern language shortcuts](advanced/modern-language-shortcuts.md) | recent compiler features | Expert | `compiled` |
| [Modern LINQ operators](advanced/modern-linq-operators.md) | selector and grouping removal | Advanced | `compiled` |
| [Packed bitset lookups](advanced/packed-bitset-lookups.md) | integer truth tables | Expert | `compiled` |
| [Pattern captures as temporaries](advanced/pattern-captures-as-temporaries.md) | expression-local binding | Expert | `tested` |
| [Primitive generic math](advanced/primitive-generic-math.md) | static abstract numeric APIs | Expert | `compiled` |
| [Regex transducers](advanced/regex-transducers.md) | matching, traversal, and rebuilding | Expert | `draft` |
| [Search-synthesized hashes](advanced/search-synthesized-hash-lookups.md) | finite-domain synthesis | Expert | `compiled` |
| [Side-effect expression weaving](advanced/side-effect-expression-weaving.md) | evaluation order and state | Expert | `compiled` |
| [Telescoping state differences](advanced/telescoping-state-differences.md) | state cancellation inside an aggregate | Expert | `tested` |
| [Tuple expression sequencing](advanced/tuple-expression-sequencing.md) | left-to-right evaluation and result selection | Expert | `tested` |
| [Unicode character packing](advanced/unicode-character-packing.md) | multi-value Unicode carrier | Expert | `compiled` |

## Obscure

| Entry | Primary mechanism | Level | Status |
|---|---|---|---|
| [`dynamic` declarations and phase-typed state](obscure/dynamic-declaration-compression.md) | mixed declarations and runtime binding | Expert | `compiled` |
| [Exception-terminated iteration](obscure/exception-terminated-iteration.md) | exception sentinel | Expert | `compiled` |
| [LINQ terminal operators as loop shells](obscure/linq-terminal-operators-as-loop-shells.md) | terminal enumeration and writable lambda state | Expert | `tested` |
| [Numeric-domain abuse](obscure/numeric-domain-abuse.md) | floating sentinels and overflow | Expert | `compiled` |
| [Runtime metadata as data](obscure/runtime-metadata-as-data.md) | framework-resident dictionary | Expert | `compiled` |
| [Unsafe pointer sentinels](obscure/unsafe-pointer-sentinels.md) | pointers and terminators | Expert | `compiled` |
| [`void` calls as false predicates](obscure/void-calls-as-false-predicates.md) | compiler-specific expression classification | Expert | `environment-dependent` |

## Problem-solving patterns

| Pattern | Structural change | Status |
|---|---|---|
| [Finite-domain behavior](../problem-solving/patterns/finite-domain-behavior.md) | computation to truth table or packed mapping | `tested` |
| [Bounded recurrence state](../problem-solving/patterns/bounded-state-recurrences.md) | stored history to fixed-size state | `tested` |
| [Pass fusion and streaming](../problem-solving/patterns/pass-fusion-and-streaming.md) | intermediate collection to direct consumption | `tested` |
| [Grid linearization](../problem-solving/patterns/grid-linearization.md) | nested traversal to one encoded index | `tested` |
| [Symmetry and periodicity](../problem-solving/patterns/symmetry-and-periodicity.md) | repeated lookup to canonical formula | `tested` |
| [Equivalent-output search](../problem-solving/patterns/equivalent-output-search.md) | canonical output to cheapest accepted representative | `tested` |
| [Conservation-law counting](../problem-solving/patterns/conservation-law-counting.md) | event simulation to fixed potential difference | `tested` |
| [State-role fusion](../problem-solving/patterns/state-role-fusion.md) | several obligations to one recoverable representation | `draft` |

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

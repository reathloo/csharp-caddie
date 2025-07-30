# Technique catalog

Use the catalog as a lookup table. Status describes evidence, not difficulty;
`compiled` does not imply that every boundary has been exhaustively tested.

## Foundation and language mechanics

| Entry | Primary mechanism | Level | Status |
|---|---|---|---|
| [Declarations and types](declarations-and-types/README.md) | inference and target typing | Foundational | `syntax-reviewed` |
| [Operators and Boolean logic](operators-and-booleans/README.md) | value-producing operators | Foundational | `syntax-reviewed` |
| [Control flow and loops](control-flow-and-loops/README.md) | loop structure and state | Intermediate | `syntax-reviewed` |
| [Arithmetic and numerics](arithmetic-and-numerics/README.md) | bounded identities | Intermediate | `syntax-reviewed` |
| [Bitwise operations](bitwise-operations/README.md) | masks, shifts, packed state | Advanced | `syntax-reviewed` |
| [Characters and Unicode](characters-and-unicode/README.md) | encoding and character arithmetic | Intermediate | `syntax-reviewed` |
| [Strings and text](strings-and-text/README.md) | slicing and construction | Intermediate | `syntax-reviewed` |
| [Data packing and lookups](data-packing-and-lookups/README.md) | representation and decoding | Advanced | `syntax-reviewed` |
| [Collections and LINQ](collections-and-linq/README.md) | pipelines and method groups | Intermediate | `syntax-reviewed` |
| [Input and output](input-and-output/README.md) | parsing and streaming | Foundational | `syntax-reviewed` |
| [Formatting](formatting/README.md) | format strings | Intermediate | `syntax-reviewed` |
| [Functions and recursion](functions-lambdas-and-recursion/README.md) | signatures and recurrence | Intermediate | `syntax-reviewed` |
| [Pattern matching](pattern-matching/README.md) | tests and value selection | Advanced | `syntax-reviewed` |
| [Compiler and language rules](compiler-and-language-rules/README.md) | parsing and inference | Advanced | `syntax-reviewed` |
| [Runtime and project configuration](runtime-and-project-configuration/README.md) | environment overhead | Advanced | `syntax-reviewed` |
| [Algorithmic transformations](algorithmic-transformations/README.md) | structural rewrites | Advanced | `syntax-reviewed` |

## Advanced and obscure

| Entry | Primary mechanism | Level | Status |
|---|---|---|---|
| [ASCII low-bit projections](advanced-and-obscure/ascii-low-bit-projections.md) | encoding and bit projection | Expert | `compiled` |
| [Break-even aliasing](advanced-and-obscure/break-even-aliasing.md) | fixed versus repeated cost | Expert | `compiled` |
| [Compound-assignment conversions](advanced-and-obscure/compound-assignment-conversions.md) | implicit cast and single evaluation | Advanced | `compiled` |
| [Exception-terminated iteration](advanced-and-obscure/exception-terminated-iteration.md) | exception sentinel | Expert | `compiled` |
| [Inverse string lookups](advanced-and-obscure/inverse-string-lookups.md) | inverse map and finite state | Advanced | `compiled` |
| [Modern language shortcuts](advanced-and-obscure/modern-language-shortcuts.md) | recent compiler features | Expert | `compiled` |
| [Modern LINQ operators](advanced-and-obscure/modern-linq-operators.md) | selector and grouping removal | Advanced | `compiled` |
| [Numeric-domain abuse](advanced-and-obscure/numeric-domain-abuse.md) | floating sentinels and overflow | Expert | `compiled` |
| [Packed bitset lookups](advanced-and-obscure/packed-bitset-lookups.md) | integer truth tables | Expert | `compiled` |
| [Primitive generic math](advanced-and-obscure/primitive-generic-math.md) | static abstract numeric APIs | Expert | `compiled` |
| [Search-synthesized hashes](advanced-and-obscure/search-synthesized-hash-lookups.md) | finite-domain synthesis | Expert | `compiled` |
| [Side-effect expression weaving](advanced-and-obscure/side-effect-expression-weaving.md) | evaluation order and state | Expert | `compiled` |
| [Unsafe pointer sentinels](advanced-and-obscure/unsafe-pointer-sentinels.md) | pointers and terminators | Expert | `compiled` |

## Complete combinations

| Entry | What it combines | Status |
|---|---|---|
| [Reverse digits while writing](../combinations/reverse-digits-while-writing.md) | loop state, arithmetic, streaming output | `syntax-reviewed` |
| [String lookup table](../combinations/string-lookup-table.md) | data representation and direct indexing | `syntax-reviewed` |
| [Packed alphabet lookup](../combinations/packed-alphabet-lookup.md) | character offsets and two-bit packing | `syntax-reviewed` |
| [Inverse-map packed lookup](../combinations/inverse-map-packed-lookup.md) | `IndexOf` and packed output | `syntax-reviewed` |
| [Flatten a grid while writing](../combinations/flatten-grid-while-writing.md) | flattened loops, string data, postfix state | `syntax-reviewed` |
| [Fold ASCII digits with LINQ](../combinations/ascii-digit-fold.md) | character arithmetic, `Sum`, expression body | `syntax-reviewed` |

## Choose by constraint

- **Finite input domain:** start with [packed bitsets](advanced-and-obscure/packed-bitset-lookups.md),
  [inverse maps](advanced-and-obscure/inverse-string-lookups.md), and
  [synthesized hashes](advanced-and-obscure/search-synthesized-hash-lookups.md).
- **Repeated long calls:** use [break-even aliasing](advanced-and-obscure/break-even-aliasing.md).
- **ASCII-only text:** compare [character arithmetic](characters-and-unicode/README.md)
  with [low-bit projections](advanced-and-obscure/ascii-low-bit-projections.md).
- **New runtime available:** inspect [modern language shortcuts](advanced-and-obscure/modern-language-shortcuts.md)
  and [modern LINQ](advanced-and-obscure/modern-linq-operators.md).
- **Environment permits unsafe behavior:** read [exception sentinels](advanced-and-obscure/exception-terminated-iteration.md)
  and [pointer sentinels](advanced-and-obscure/unsafe-pointer-sentinels.md) with their failure modes first.

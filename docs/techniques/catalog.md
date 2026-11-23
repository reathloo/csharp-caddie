# Technique catalog

Use the catalog as a lookup table. Status describes evidence, not difficulty;
`compiled` does not imply that every boundary has been exhaustively tested.

For a curated route through the most unusual structure-removing mechanisms,
use [Exceptional leverage](exceptional-leverage.md).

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
| [Algebraic state encodings](advanced-and-obscure/algebraic-state-encodings.md) | state relabeling and modular recurrence | Expert | `tested` |
| [ASCII low-bit projections](advanced-and-obscure/ascii-low-bit-projections.md) | encoding and bit projection | Expert | `compiled` |
| [Base conversion as decompression](advanced-and-obscure/base-conversion-decompression.md) | numeric carrier and library decoder | Expert | `compiled` |
| [BigInteger digit-vector DP](advanced-and-obscure/big-integer-digit-vectorization.md) | packed parallel state update | Expert | `tested` |
| [Break-even aliasing](advanced-and-obscure/break-even-aliasing.md) | fixed versus repeated cost | Expert | `compiled` |
| [Compound-assignment conversions](advanced-and-obscure/compound-assignment-conversions.md) | conditional narrowing and single evaluation | Advanced | `tested` |
| [`dynamic` declarations and phase-typed state](advanced-and-obscure/dynamic-declaration-compression.md) | mixed declarations, phase reuse, and runtime binding | Expert | `compiled` |
| [Exception-terminated iteration](advanced-and-obscure/exception-terminated-iteration.md) | exception sentinel | Expert | `compiled` |
| [Inverse string lookups](advanced-and-obscure/inverse-string-lookups.md) | inverse map and finite state | Advanced | `compiled` |
| [LINQ terminal operators as loop shells](advanced-and-obscure/linq-terminal-operators-as-loop-shells.md) | terminal enumeration and writable lambda state | Expert | `tested` |
| [Modern language shortcuts](advanced-and-obscure/modern-language-shortcuts.md) | recent compiler features | Expert | `compiled` |
| [Modern LINQ operators](advanced-and-obscure/modern-linq-operators.md) | selector and grouping removal | Advanced | `compiled` |
| [Numeric-domain abuse](advanced-and-obscure/numeric-domain-abuse.md) | floating sentinels and overflow | Expert | `compiled` |
| [Packed bitset lookups](advanced-and-obscure/packed-bitset-lookups.md) | integer truth tables | Expert | `compiled` |
| [Pattern captures as temporaries](advanced-and-obscure/pattern-captures-as-temporaries.md) | expression-local binding | Expert | `tested` |
| [Primitive generic math](advanced-and-obscure/primitive-generic-math.md) | static abstract numeric APIs | Expert | `compiled` |
| [Regex transducers](advanced-and-obscure/regex-transducers.md) | matching, traversal, and rebuilding in one library operation | Expert | `tested` |
| [Runtime metadata as data](advanced-and-obscure/runtime-metadata-as-data.md) | framework-resident dictionary | Expert | `compiled` |
| [Search-synthesized hashes](advanced-and-obscure/search-synthesized-hash-lookups.md) | finite-domain synthesis | Expert | `compiled` |
| [Side-effect expression weaving](advanced-and-obscure/side-effect-expression-weaving.md) | evaluation order and state | Expert | `compiled` |
| [Telescoping state differences](advanced-and-obscure/telescoping-state-differences.md) | old/new state cancellation inside an aggregate | Expert | `tested` |
| [Tuple expression sequencing](advanced-and-obscure/tuple-expression-sequencing.md) | left-to-right evaluation and result selection | Expert | `tested` |
| [Unicode character packing](advanced-and-obscure/unicode-character-packing.md) | multi-value Unicode carrier | Expert | `compiled` |
| [Unsafe pointer sentinels](advanced-and-obscure/unsafe-pointer-sentinels.md) | pointers and terminators | Expert | `compiled` |
| [`void` calls as false predicates](advanced-and-obscure/void-calls-as-false-predicates.md) | compiler quirk and terminal enumeration | Expert | `environment-dependent` |

## Complete combinations

| Entry | What it combines | Status |
|---|---|---|
| [Reverse digits while writing](../combinations/reverse-digits-while-writing.md) | loop state, arithmetic, streaming output | `syntax-reviewed` |
| [String lookup table](../combinations/string-lookup-table.md) | data representation and direct indexing | `syntax-reviewed` |
| [Packed alphabet lookup](../combinations/packed-alphabet-lookup.md) | character offsets and two-bit packing | `syntax-reviewed` |
| [Inverse-map packed lookup](../combinations/inverse-map-packed-lookup.md) | `IndexOf` and packed output | `syntax-reviewed` |
| [Flatten a grid while writing](../combinations/flatten-grid-while-writing.md) | flattened loops, string data, postfix state | `syntax-reviewed` |
| [Fold ASCII digits with LINQ](../combinations/ascii-digit-fold.md) | character arithmetic, `Sum`, expression body | `syntax-reviewed` |

## Solution autopsies

| Challenge | Transformation route | Status |
|---|---|---|
| [Look-and-Say](../combinations/look-and-say-regex-autopsy.md) | explicit run scanner → regex transducer → loop-state packing | `tested` |
| [Topological Sort](../combinations/topological-sort-peeling-autopsy.md) | sink peeling → raw string state → marker/output fusion | `tested` |
| [Nim](../combinations/nim-telescoping-autopsy.md) | ASCII projection → telescoping difference → signed maximum → decimal payload | `tested` |

## Algorithmic patterns

| Pattern | Structural change | Status |
|---|---|---|
| [Finite-domain behavior](../problem-solving/patterns/finite-domain-behavior.md) | computation to truth table or packed mapping | `tested` |
| [Bounded recurrence state](../problem-solving/patterns/bounded-state-recurrences.md) | stored history to fixed-size state | `tested` |
| [Pass fusion and streaming](../problem-solving/patterns/pass-fusion-and-streaming.md) | intermediate collection to direct consumption | `tested` |
| [Grid linearization](../problem-solving/patterns/grid-linearization.md) | nested traversal to one encoded index | `tested` |
| [Symmetry and periodicity](../problem-solving/patterns/symmetry-and-periodicity.md) | repeated lookup to canonical formula | `tested` |
| [Equivalent-output search](../problem-solving/patterns/equivalent-output-search.md) | canonical output to cheapest accepted representative | `tested` |
| [Conservation-law counting](../problem-solving/patterns/conservation-law-counting.md) | event simulation to fixed potential difference | `tested` |
| [State-role fusion](../problem-solving/patterns/state-role-fusion.md) | several live obligations to one recoverable representation | `tested` |

For selection by visible challenge properties, begin with the
[problem-signature index](../problem-solving/problem-signatures.md).

## Choose by constraint

- **Finite input domain:** start with [packed bitsets](advanced-and-obscure/packed-bitset-lookups.md),
  [inverse maps](advanced-and-obscure/inverse-string-lookups.md), and
  [synthesized hashes](advanced-and-obscure/search-synthesized-hash-lookups.md).
- **Repeated long calls:** use [break-even aliasing](advanced-and-obscure/break-even-aliasing.md).
- **Mixed runtime types, phase-local representations, or long return types:**
  test [`dynamic` declarations and phase-typed state](advanced-and-obscure/dynamic-declaration-compression.md).
- **A computed value repeats inside one expression:** compare [pattern captures](advanced-and-obscure/pattern-captures-as-temporaries.md).
- **Several effects must fit into one expression:** compare [tuple sequencing](advanced-and-obscure/tuple-expression-sequencing.md)
  with [side-effect weaving](advanced-and-obscure/side-effect-expression-weaving.md).
- **A scan sums old-to-new state differences:** test [telescoping state differences](advanced-and-obscure/telescoping-state-differences.md)
  before retaining an explicit previous-state local and accumulator.
- **A loop needs a writable element or useful terminal result:** compare
  [LINQ terminal loop shells](advanced-and-obscure/linq-terminal-operators-as-loop-shells.md)
  with an explicit loop at complete scope.
- **Scanning and rebuilding dominate a text transformation:** test a
  [regex transducer](advanced-and-obscure/regex-transducers.md) against the
  direct scanner, including pattern, evaluator, and qualification cost.
- **ASCII-only text:** compare [character arithmetic](characters-and-unicode/README.md)
  with [low-bit projections](advanced-and-obscure/ascii-low-bit-projections.md); for long embedded data on a
  character-counted leaderboard, measure [Unicode packing](advanced-and-obscure/unicode-character-packing.md).
- **New runtime available:** inspect [modern language shortcuts](advanced-and-obscure/modern-language-shortcuts.md)
  and [modern LINQ](advanced-and-obscure/modern-linq-operators.md).
- **Environment permits unsafe behavior:** read [exception sentinels](advanced-and-obscure/exception-terminated-iteration.md)
  and [pointer sentinels](advanced-and-obscure/unsafe-pointer-sentinels.md) with their failure modes first.

# Advanced techniques

[C# Caddie](../../README.md) · [Techniques](../README.md) · [Catalog](../catalog.md)

Advanced entries change representation, state, traversal, or library shape to
remove more than local syntax. Their savings usually depend on a precisely
declared domain and a complete-source break-even calculation.

## Algorithms and representations

| Technique | Main leverage |
|---|---|
| [Algorithmic transformations](algorithmic-transformations.md) | replace a phase, traversal, or stored intermediate result |
| [Algebraic state encodings](algebraic-state-encodings.md) | relabel states until a table becomes arithmetic |
| [BigInteger digit-vector DP](big-integer-digit-vectorization.md) | update many bounded state lanes with one integer operation |
| [Packed bitset lookups](packed-bitset-lookups.md) | encode finite membership as integer bits |
| [Inverse string lookups](inverse-string-lookups.md) | reverse a finite mapping to shorten the carrier |
| [Search-synthesized hashes](search-synthesized-hash-lookups.md) | synthesize a finite-domain index and table together |
| [Base conversion as decompression](base-conversion-decompression.md) | let a short library call expand structured digit data |
| [Unicode character packing](unicode-character-packing.md) | store several values per source scalar under character scoring |

## Expressions, APIs, and state

| Technique | Main leverage |
|---|---|
| [ASCII low-bit projections](ascii-low-bit-projections.md) | replace parsing or classification with bounded bit arithmetic |
| [Compound-assignment conversions](compound-assignment-conversions.md) | combine mutation, narrowing, and single evaluation |
| [Pattern captures as temporaries](pattern-captures-as-temporaries.md) | bind a reusable value inside an expression |
| [Tuple expression sequencing](tuple-expression-sequencing.md) | sequence effects and select one result |
| [Side-effect expression weaving](side-effect-expression-weaving.md) | make state changes also produce control or output values |
| [Telescoping state differences](telescoping-state-differences.md) | cancel adjacent old/new states inside an aggregate |
| [Regex transducers](regex-transducers.md) | combine recognition, traversal, and rebuilding |
| [Break-even aliasing](break-even-aliasing.md) | compare fixed declaration cost with repeated call savings |
| [Modern language shortcuts](modern-language-shortcuts.md) | use newer syntax forms that replace larger structures |
| [Modern LINQ operators](modern-linq-operators.md) | remove selectors, grouping, or manual joins with newer APIs |
| [Primitive generic math](primitive-generic-math.md) | access short numeric APIs directly on primitive types |

> [!IMPORTANT]
> Advanced does not mean universally shorter. Follow each page's constraints,
> counterexample, measurement scope, and evidence status before transferring a
> technique to another challenge.

For rare compiler, runtime, unsafe, or exception-driven mechanisms, continue to
[Obscure techniques](../obscure/README.md).

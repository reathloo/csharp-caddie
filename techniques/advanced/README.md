# Advanced techniques

[C# Caddie](../../README.md) · [Techniques](../README.md) · [Catalog](../catalog.md)

Advanced entries are demanding algorithmic transformations, complex language
mechanisms, and sophisticated optimizations based on regular, documented C#
behavior. They are proof- or representation-heavy without primarily depending
on a rare or counterintuitive mechanism.

## Algorithms and representations

| Technique | Main leverage |
|---|---|
| [Algorithmic transformations](algorithmic-transformations.md) | replace a phase, traversal, or stored intermediate result |
| [Equivalent-output search](equivalent-output-search.md) | choose the cheapest representative accepted by the contract |
| [Finite-domain behavior](finite-domain-behavior.md) | replace computation with a complete bounded behavior table |
| [Packed bitset lookups](packed-bitset-lookups.md) | encode finite membership as integer bits |
| [Inverse string lookups](inverse-string-lookups.md) | reverse a finite mapping to shorten the carrier |
| [Search-synthesized hashes](search-synthesized-hash-lookups.md) | synthesize a finite-domain index and table together |

## Expressions, APIs, and state

| Technique | Main leverage |
|---|---|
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

For rare, counterintuitive, compiler/runtime-dependent, unsafe, or otherwise
unusual mechanisms, continue to [Obscure techniques](../obscure/README.md), even
when the technique is not difficult.

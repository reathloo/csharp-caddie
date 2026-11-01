# Algorithmic transformations

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Advanced · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

Changing the algorithm can save more source than shortening individual tokens.
If you are starting from the shape of a challenge rather than a known mechanism,
use the [problem-solving map](../../problem-solving/README.md) first.
Verified structural patterns are indexed under
[Algorithmic patterns](../../problem-solving/patterns/README.md).


<details>
<summary>On this page</summary>

- [Merge passes](#merge-passes)
- [Replace iteration with a formula](#replace-iteration-with-a-formula)
- [Construct from the cheaper end](#construct-from-the-cheaper-end)
- [Stream instead of store](#stream-instead-of-store)
- [Replace a table with structure](#replace-a-table-with-structure)
- [Reuse state](#reuse-state)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Merge passes

### Baseline

```csharp
for(int i=0;i<n;i++)A(i);for(int i=0;i<n;i++)B(i);
```

### Golfed variant

```csharp
for(int i=0;i<n;i++){A(i);B(i);}
```

or move one call into the iterator. The original order is all `A` calls followed by all `B` calls; the merged order alternates them. The transformation is valid only when that reordering is unobservable.

## Replace iteration with a formula

Arithmetic series, parity, modular cycles, closed recurrences, and combinatorial identities can eliminate loops. The formula must match the full input domain, including overflow and rounding behavior under the chosen numeric type.

## Construct from the cheaper end

The contract may fix the final order without requiring the program to discover
it in the same direction. Compare the cost of selecting and removing the next
item from both ends, then prepend or reverse only if that reconstruction is
cheaper than forward traversal.

This is especially useful when a guaranteed unique terminal item is easier to
recognize than the first item. The [Topological Sort autopsy](../../combinations/topological-sort-peeling-autopsy.md)
uses a Hamiltonian-path guarantee to make the current sink unique, removes its
incoming edges directly from the raw input string, and prepends each sink to
the answer. The guarantee is essential: a general directed acyclic graph can
have several sinks, and choosing an arbitrary one may not reproduce a required
order.

## Stream instead of store

When the contract observes only output, generate elements directly rather than constructing a collection or final string. This can remove source for declarations, allocation, conversion, and joining.

## Replace a table with structure

Look for:

- arithmetic progressions;
- repeated differences;
- symmetry;
- bit patterns;
- modular mappings;
- shared prefixes;
- a compact hash with collision-free behavior on the declared domain.

Include decoder cost and collision constraints in the comparison.

## Reuse state

A variable can sometimes serve multiple roles at different points in the algorithm. This reduces declarations but can force conversions, complicate evaluation order, and prevent other transformations. Measure the final combined form rather than the isolated reuse.

For the stronger case where input, working structure, visited information,
current state, delimiter, or output share one recoverable representation, use
the [state-role fusion pattern](../../problem-solving/patterns/state-role-fusion.md).

## Boundaries and related techniques

- A fused pass may change observable ordering even when both calls still occur.
- Closed forms must preserve integer division, rounding, and overflow behavior.
- Reverse construction requires a proof that the chosen terminal item is valid
  and that reconstruction restores an accepted forward result.
- Streaming is valid only when later work does not need the stored value.
- A packed table wins only after its decoder and constants are counted.

Continue with [control-flow transformations](../control-flow-and-loops/README.md),
[packed representations](../data-packing-and-lookups/README.md), and the
[combination and solution studies](../../combinations/README.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Merge two passes | statement | 50 | 32 | 18 |

## Entry metadata

- **Entry title:** Algorithmic transformations
- **Status:** `syntax-reviewed`
- **Categories:** `algorithmic-transformations`
- **Mechanisms:** `algorithm`, `arithmetic`, `control-flow`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`, `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements>
  - <https://learn.microsoft.com/dotnet/csharp/linq/>

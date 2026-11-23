# Combinations and solution studies

[C# Caddie](../../README.md) · [Reference desk](../reference/README.md)

Top-level golf gains usually come from interactions: a representation change
enables shorter arithmetic, which changes the loop, which makes another value
reusable. These pages preserve the intermediate reasoning and the full scope.

## Combination studies

| Case study | Mechanisms combined |
|---|---|
| [Reverse digits while writing](reverse-digits-while-writing.md) | streaming output, remainder, loop-header state |
| [String lookup table](string-lookup-table.md) | character representation, target typing, direct indexing |
| [Packed alphabet lookup](packed-alphabet-lookup.md) | character arithmetic, bit packing, branch removal |
| [Inverse-map packed lookup](inverse-map-packed-lookup.md) | `IndexOf`, finite-domain encoding, packed table |
| [Flatten a grid while writing](flatten-grid-while-writing.md) | loop flattening, string data, postfix increment |
| [Fold ASCII digits with LINQ](ascii-digit-fold.md) | expression body, LINQ aggregation, character arithmetic |

## Full solution autopsies

| Challenge | Transformation route | Status |
|---|---|---|
| [Look-and-Say](look-and-say-regex-autopsy.md) | explicit run scanner → regex transducer → loop-state packing → qualification break-even | `tested` |
| [Topological Sort](topological-sort-peeling-autopsy.md) | sink peeling → raw string as graph state → marker/output fusion → exception termination | `tested` |
| [Nim](nim-telescoping-autopsy.md) | ASCII projection → telescoping XOR difference → signed maximum → decimal output payload | `tested` |

The first table contains compact studies of one useful interaction. A
**solution autopsy** is deeper: it records the complete route from a correct
baseline through major algorithm and representation changes to the final
measured program. New autopsies use the
[solution-autopsy template](../../templates/solution-autopsy-template.md) and
are added only after their intermediate stages and verification are available.

> [!IMPORTANT]
> A combination is valid only on the intersection of every participating
> technique's assumptions. Recount the complete combined source.

For choosing a structural direction before combining techniques, use the
[problem-solving map](../problem-solving/README.md).

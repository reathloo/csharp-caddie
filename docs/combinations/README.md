# Combinations and case studies

Top-level golf gains usually come from interactions: a representation change
enables shorter arithmetic, which changes the loop, which makes another value
reusable. These pages preserve the intermediate reasoning and the full scope.

## Case studies

| Case study | Mechanisms combined |
|---|---|
| [Reverse digits while writing](reverse-digits-while-writing.md) | streaming output, remainder, loop-header state |
| [String lookup table](string-lookup-table.md) | character representation, target typing, direct indexing |
| [Packed alphabet lookup](packed-alphabet-lookup.md) | character arithmetic, bit packing, branch removal |
| [Inverse-map packed lookup](inverse-map-packed-lookup.md) | `IndexOf`, finite-domain encoding, packed table |
| [Flatten a grid while writing](flatten-grid-while-writing.md) | loop flattening, string data, postfix increment |
| [Fold ASCII digits with LINQ](ascii-digit-fold.md) | expression body, LINQ aggregation, character arithmetic |

> [!IMPORTANT]
> A combination is valid only on the intersection of every participating
> technique's assumptions. Recount the complete combined source.

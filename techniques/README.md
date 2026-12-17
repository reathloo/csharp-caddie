# Techniques

[C# Caddie](../README.md) · [Catalog](catalog.md) · [Problem solving](../problem-solving/README.md)

Browse by depth when you want to discover techniques, or use the
[catalog](catalog.md) when you already know the mechanism, topic, or evidence
level you need.

## Choose a collection

| Collection | Best for | Typical contents |
|---|---|---|
| [Foundations](foundations/README.md) | building a compact, correct baseline | declarations, operators, control flow, strings, LINQ, formatting, I/O |
| [Advanced](advanced/README.md) | removing larger structures or encoding more state | algebraic encodings, packed data, synthesis, modern APIs, regex transducers |
| [Obscure](obscure/README.md) | investigating rare or environment-sensitive leverage | exceptions, `dynamic`, runtime metadata, unsafe pointers, compiler quirks |

These folders are browsing routes, not correctness grades. Every page states
its own applicability, risk, obscurity, environment, and evidence status.

## Choose by the cost you want to remove

| Dominant cost | Start with |
|---|---|
| declarations, casts, or construction | [Declarations and types](foundations/declarations-and-types.md) |
| branches, loops, or repeated state updates | [Control flow and loops](foundations/control-flow-and-loops.md) |
| parsing, slicing, or rebuilding text | [Strings and text](foundations/strings-and-text.md) |
| arrays, tables, or fixed mappings | [Data packing and lookups](foundations/data-packing-and-lookups.md) |
| a whole algorithmic phase | [Algorithmic transformations](advanced/algorithmic-transformations.md) |
| a large structural opportunity | [Exceptional leverage](exceptional-leverage.md) |
| a compiler or runtime edge case | [Obscure techniques](obscure/README.md) |

> [!TIP]
> If the algorithm itself is still the dominant cost, begin with the
> [problem-solving map](../problem-solving/README.md) before applying local C#
> shortening techniques.

## Keep comparisons honest

- Compare the same expression, statement, function, or program scope.
- Count imports, declarations, decoders, casts, and output adaptation.
- Treat input and environment assumptions as part of the technique.
- Read negative savings and counterexamples as reusable evidence.

Measured interactions are collected under
[Combination studies](../combinations/README.md); recurring failures are in
[Pitfalls](../pitfalls/README.md).

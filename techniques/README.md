# Techniques

[C# Caddie](../README.md) · [Catalog](catalog.md) · [Problem solving](../problem-solving/README.md)

Browse by depth when you want to discover techniques, or use the
[catalog](catalog.md) when you already know the mechanism, topic, or evidence
level you need.

## Choose a collection

| Collection | Best for | Typical contents |
|---|---|---|
| [Foundations](foundations/README.md) | broadly applicable fundamentals | language mechanics plus simpler algorithmic techniques such as bounded state, pass fusion, linearization, and symmetry |
| [Advanced](advanced/README.md) | demanding but regular C# optimization | complex algorithmic transformations, representations, synthesis, overloads, and advanced APIs with documented semantics |
| [Obscure](obscure/README.md) | rare, counterintuitive, or unusual leverage | compiler quirks, runtime behavior, exceptional representations, side-effect encodings, unsafe code, and environment dependencies |

The primary folder describes the technique, not merely its difficulty.
**Obscure takes precedence:** a rare, counterintuitive, or unusual mechanism
belongs under Obscure even when it is easy to apply. Advanced is reserved for
demanding techniques that still use regular, explainable C# behavior.
Every page separately states applicability, risk, environment, and evidence.

## Choose by the cost you want to remove

| Dominant cost | Start with |
|---|---|
| declarations, casts, or construction | [Declarations and types](foundations/declarations-and-types.md) |
| branches, loops, or repeated state updates | [Control flow and loops](foundations/control-flow-and-loops.md) |
| parsing, slicing, or rebuilding text | [Strings and text](foundations/strings-and-text.md) |
| arrays, tables, or fixed mappings | [Data packing and lookups](foundations/data-packing-and-lookups.md) |
| an avoidable pass, collection, or simple traversal shape | [Algorithmic foundations](foundations/README.md#algorithmic-foundations) |
| a demanding but regular algorithmic phase | [Algorithmic transformations](advanced/algorithmic-transformations.md) |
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

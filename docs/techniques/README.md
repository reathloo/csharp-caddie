# Technique map

[C# Caddie](../../README.md) · [Reference desk](../reference/README.md)

Use this page when you know which part of the solution is expensive. Use the
[catalog](catalog.md) when you want to filter by level, status, or mechanism.

If you do not yet know which mechanism you need, begin with the
[problem-solving map](../problem-solving/README.md). It starts from properties
of the challenge rather than C# terminology.

## Advanced route

> [!NOTE]
> Start with [Exceptional leverage](exceptional-leverage.md) for the curated
> shortlist of mechanisms that can remove whole tables, loops, data structures,
> algorithms, or literals. Continue to
> [Advanced and obscure techniques](advanced-and-obscure/README.md) for the
> complete specialist collection.

## Foundations

| Area | Look here when… |
|---|---|
| [Declarations and types](declarations-and-types/README.md) | type names, construction, or temporary variables dominate |
| [Operators and Boolean logic](operators-and-booleans/README.md) | assignments, conditions, or value-producing side effects can merge |
| [Control flow and loops](control-flow-and-loops/README.md) | loop scaffolding, branches, or multiple dimensions cost bytes |
| [Arithmetic and numerics](arithmetic-and-numerics/README.md) | a bounded domain permits a shorter identity |
| [Bitwise operations](bitwise-operations/README.md) | state, masks, powers of two, or packed fields are involved |

## Text and data

| Area | Look here when… |
|---|---|
| [Characters and Unicode](characters-and-unicode/README.md) | ASCII arithmetic or source encoding matters |
| [Strings and text](strings-and-text/README.md) | slicing, construction, reversal, or concatenation dominates |
| [Data packing and lookups](data-packing-and-lookups/README.md) | arrays or fixed mappings can become literals or formulas |
| [Collections and LINQ](collections-and-linq/README.md) | a pipeline can replace indexing or explicit iteration |

## Program shape

| Area | Look here when… |
|---|---|
| [Input and output](input-and-output/README.md) | parsing and printing dominate the submission |
| [Formatting](formatting/README.md) | format strings can replace control flow or padding |
| [Functions and recursion](functions-lambdas-and-recursion/README.md) | signatures, lambdas, or repeated calls are expensive |
| [Pattern matching](pattern-matching/README.md) | testing and value selection can share syntax |
| [Compiler and language rules](compiler-and-language-rules/README.md) | inference, precedence, or token boundaries remove syntax |
| [Runtime and project configuration](runtime-and-project-configuration/README.md) | wrappers, imports, aliases, or compilation options matter |
| [Algorithmic transformations](algorithmic-transformations/README.md) | the representation or algorithm should change first |

## Keep the comparison honest

- Compare the same expression, statement, function, or program scope.
- Treat input and environment assumptions as part of the technique.
- Read negative savings as useful evidence, not a failed page.
- Follow [combinations](../combinations/README.md) for interactions and
  [pitfalls](../pitfalls/README.md) for recurring failure modes.

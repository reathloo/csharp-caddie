# Foundations

[C# Caddie](../../README.md) · [Techniques](../README.md) · [Catalog](../catalog.md)

Foundations are basic, relatively broadly applicable techniques. They include
ordinary language and library mechanics as well as simpler algorithmic
transformations that should be checked before specialized representations or
unusual runtime behavior.

## Language and control

| Area | Use it when… |
|---|---|
| [Declarations and types](declarations-and-types.md) | type names, inference, construction, or temporaries dominate |
| [Operators and Boolean logic](operators-and-booleans.md) | conditions, assignments, and value-producing effects can merge |
| [Control flow and loops](control-flow-and-loops.md) | loop scaffolding, branches, or multiple dimensions cost bytes |
| [Arithmetic and numerics](arithmetic-and-numerics.md) | a bounded domain permits a shorter identity |
| [Bitwise operations](bitwise-operations.md) | masks, shifts, powers of two, or packed state fit the domain |
| [Pattern matching](pattern-matching.md) | testing, binding, and value selection can share syntax |
| [Compiler and language rules](compiler-and-language-rules.md) | inference, precedence, conversion, or tokenization changes the cost |

## Text, data, and program shape

| Area | Use it when… |
|---|---|
| [Characters and Unicode](characters-and-unicode.md) | ASCII arithmetic or source encoding matters |
| [Strings and text](strings-and-text.md) | slicing, construction, reversal, or concatenation dominates |
| [Collections and LINQ](collections-and-linq.md) | a pipeline can replace indexing or explicit iteration |
| [Data packing and lookups](data-packing-and-lookups.md) | arrays or fixed mappings can become literals or formulas |
| [Input and output](input-and-output.md) | parsing and printing dominate the submission |
| [Formatting](formatting.md) | format strings can replace padding or control flow |
| [Functions, lambdas, and recursion](functions-lambdas-and-recursion.md) | signatures, delegates, helpers, or repeated calls are expensive |
| [Runtime and project configuration](runtime-and-project-configuration.md) | wrappers, imports, aliases, or compiler options affect the score |

## Algorithmic foundations

| Technique | Main leverage |
|---|---|
| [Bounded recurrence state](bounded-state-recurrences.md) | retain only the fixed history that future steps need |
| [Pass fusion and streaming](pass-fusion-and-streaming.md) | remove an intermediate collection and traversal |
| [Grid linearization](grid-linearization.md) | replace rectangular nested loops with one encoded index |
| [Gray-code traversal](gray-code-traversal.md) | enumerate binary states while toggling exactly one bit |
| [Symmetry and periodicity](symmetry-and-periodicity.md) | reduce repeated behavior to a canonical range or formula |

After the baseline is compact, continue with [Advanced techniques](../advanced/README.md)
or inspect unusual environment-dependent options under
[Obscure techniques](../obscure/README.md).

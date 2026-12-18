# Problem solving

[C# Caddie](../README.md) · [Techniques](../techniques/README.md) · [Getting started](../getting-started/README.md)

Use this section when the largest saving still depends on *how the problem is
modeled*, not on a particular C# spelling.

## Choose a route

| What you notice | Start with |
|---|---|
| the input or output has a recognizable shape | [Problem signatures](problem-signatures.md) |
| a table, literal, array, or constant dominates the source | [Representation strategies](representation-strategies.md) |
| the baseline contains several passes, collections, or state values | [Algorithmic patterns](patterns/README.md) |
| you want a repeatable end-to-end process | [Systematic solving workflow](../getting-started/solving-workflow.md) |
| you want to train search rather than memorize tricks | [Expert practice](../getting-started/expert-practice.md) |
| you want to manage a difficult human/model-assisted search | [Search discipline](search-discipline.md) |

## Conventional structural work

**Problem-solving patterns** begin with a recurring problem shape and explain
how to recognize a reusable strategy. **Algorithmic transformations** begin
with an existing solution and show a concrete way to remove or replace part of
its implementation.

- Browse [patterns](patterns/README.md) for finite domains, recurrence state,
  pass fusion, linearization, symmetry, equivalent outputs, conservation laws,
  and state-role fusion.
- Use [algorithmic transformations](../techniques/advanced/algorithmic-transformations.md)
  when you already have a baseline and need to change its traversal,
  representation, storage, or construction direction.

The two collections should cross-link when they describe the same mechanism;
they should not repeat the same explanation.

## Alternative acceptance strategies

These approaches are intentionally separate from universally correct patterns:

| Topic | What it covers |
|---|---|
| [Flaky solutions](flaky-solutions.md) | deliberately partial-success candidates, whole-run probabilities, fixed failures, and experiment design |
| [Cheeses](cheeses.md) | generator, contract, judge, runtime, and finite-test shortcuts that remove otherwise required work |

A cheese may be deterministic, and a flaky result may be an ordinary bug rather
than a useful cheese. Each page records its own objective and evidence boundary.

## Structural route

```text
freeze the contract
  → identify the dominant source cost
  → generate different algorithms or representations
  → preserve the strongest valid candidate
  → apply C# techniques
  → verify and recount the complete submission
```

After the structure is competitive, continue with the
[technique catalog](../techniques/catalog.md), measured
[combinations](../combinations/README.md), and
[common false optimizations](../pitfalls/common-false-optimizations.md).

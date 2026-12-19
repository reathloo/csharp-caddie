# Problem solving

[C# Caddie](../README.md) · [Techniques](../techniques/README.md) · [Getting started](../getting-started/README.md)

Use this section when the largest saving still depends on *how the problem is
modeled*, not on a particular C# spelling.

## Choose a route

| What you notice | Start with |
|---|---|
| the input or output has a recognizable shape | [Problem signatures](problem-signatures.md) |
| a table, literal, array, or constant dominates the source | [Representation strategies](representation-strategies.md) |
| the baseline contains several passes, collections, or state values | [Technique levels](../techniques/README.md) |
| you want a repeatable end-to-end process | [Systematic solving workflow](../getting-started/solving-workflow.md) |
| you want to train search rather than memorize tricks | [Expert practice](../getting-started/expert-practice.md) |
| you want to manage a difficult human/model-assisted search | [Search discipline](search-discipline.md) |

## From recognition to technique

Problem solving retains the routing and search guidance: recognize the problem
shape, identify the dominant source cost, compare representations, and preserve
counterexamples. Reusable transformations themselves live under Techniques:

- [Foundations](../techniques/foundations/README.md) contains broadly applicable
  language mechanics and simpler algorithmic transformations.
- [Advanced](../techniques/advanced/README.md) contains demanding but regular
  C# transformations and optimizations.
- [Obscure](../techniques/obscure/README.md) contains rare, counterintuitive, or
  unusual mechanisms and takes precedence for primary placement.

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

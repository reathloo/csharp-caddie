# Technique name

> **Level:** Foundational · **Applicability:** General · **Risk:** Safe · **Obscurity:** Familiar

One paragraph describing the reusable shortening principle.

## Recognition signal

For structural or algorithmic techniques, describe the observable problem
property that should make a reader consider this transformation. Remove this
section only when the technique is purely local syntax.

## Baseline

```csharp
// Exact source being compared
```

## Golfed variant

```csharp
// Exact shorter source
```

## Transformation

For structural techniques, explain the changed algorithm, representation,
state, or traversal independently of local minification.

## Why it works

Explain the C# language rule, API behavior, mathematical identity, or algorithmic transformation.

## Constraints

- State every condition required for equivalence.

## Invariant and equivalence domain

- For structural techniques, state what remains true through the transformation.
- Explain effect ordering, numeric behavior, and termination where relevant.

## Cost ledger

For structural techniques, identify what was removed, what was introduced, and
the complete-source break-even point, including carrier, decoder, helper,
import, and adaptation costs.

## Trade-offs

- Explain side effects, exceptions, overflow, allocation, runtime cost, readability, or environment dependence where relevant.

## Counterexample

Show at least one input or context in which the transformation is invalid or no longer shorter.

## Combinations

- Link techniques that reinforce or conflict with this one.

## Related techniques

- Link conceptually related entries.

## Measurement summary

Place the comparison table after the explanation, constraints, trade-offs, counterexample, combinations, and related entries. Label the two code blocks explicitly as **Baseline** and **Golfed variant**. Keep the scope identical in both rows and include all required punctuation and source overhead. The entry metadata remains the final section.

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression/statement/function/program | — | — |
| Golfed variant | same scope | — | — |
| Saving | same scope | — | — |

## Entry metadata

- **Entry title:** Technique name
- **Status:** `draft`
- **Categories:** Not specified
- **Mechanisms:** Not specified
- **Minimum C#:** Not specified
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** Not specified
- **Typical impact:** Local
- **Sources:**
  - Add official language/API documentation and provenance for non-obvious community-derived ideas, or write `None recorded.`

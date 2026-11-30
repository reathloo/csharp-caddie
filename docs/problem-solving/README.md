# Problem-solving map

[C# Caddie](../../README.md) · [Reference desk](../reference/README.md)

Use this section when the solution is correct but the main opportunity is still
algorithmic. It begins with visible properties of the challenge, not with C#
feature names.

## Choose one starting point

| What you notice | Go to |
|---|---|
| the input or output has a recognizable shape | [Problem signatures](problem-signatures.md) |
| a table, array, or constant dominates the source | [Representation strategies](representation-strategies.md) |
| the baseline contains several passes, collections, or state variables | [Systematic solving workflow](../getting-started/solving-workflow.md) |
| you want to develop stronger search habits | [Expert practice](../getting-started/expert-practice.md) |
| you already know the mechanism you need | [Technique map](../techniques/README.md) |

Browse the complete [algorithmic pattern index](patterns/README.md) when more
than one signature seems applicable.

## The structural route

```text
1. Freeze the contract
2. Identify the problem signature
3. Generate different algorithms or representations
4. Choose the smallest promising structure
5. Apply C#-specific techniques
6. Verify and recount the complete submission
```

Do not work through every page in this section. Choose the row that matches the
largest current source cost, test one structural direction, and return only if
that direction stalls.

## Three levels of detail

1. **Maps** route a problem without requiring specialist terminology.
2. **Patterns** explain one [reusable structural transformation](patterns/README.md) and its limits.
3. **Solution studies** show several transformations interacting in measured code.

Current reusable language-level patterns remain in
[Algorithmic transformations](../techniques/algorithmic-transformations/README.md).
Measured interactions are collected under
[Combinations and solution studies](../combinations/README.md).

## Keep structural and local savings separate

A structural change removes a loop, pass, table, collection, or state variable.
A local technique shortens how the remaining structure is written. Both matter,
but applying local tricks too early can make a better algorithm harder to see.

After a structural candidate is stable, continue with the
[technique catalog](../techniques/catalog.md) and
[common false optimizations](../pitfalls/common-false-optimizations.md).

# Algorithmic patterns

[C# Caddie](../../../README.md) · [Problem-solving map](../README.md)

Patterns are reusable structural moves. They remove data, state, passes, or
branches before local C# syntax is optimized.

## Choose by the dominant cost

| Dominant cost | Pattern |
|---|---|
| a complete mapping over a small input set | [Replace computation with finite-domain behavior](finite-domain-behavior.md) |
| a sequence stores values that are no longer needed | [Compress history into bounded recurrence state](bounded-state-recurrences.md) |
| an intermediate collection exists only for the next pass or output | [Fuse passes and stream results](pass-fusion-and-streaming.md) |
| nested loops reconstruct rectangular coordinates | [Linearize rectangular traversals](grid-linearization.md) |
| a lookup repeats through a cycle or mirror | [Reduce periodic and symmetric behavior](symmetry-and-periodicity.md) |
| several different outputs are accepted | [Search the cheapest equivalent output](equivalent-output-search.md) |
| every counted event changes one quantity by a fixed amount | [Count through a conservation law](conservation-law-counting.md) |
| several variables store overlapping live information | [Fuse state roles into one representation](state-role-fusion.md) |

## How to use a pattern

1. Match its recognition signal against the challenge contract.
2. Rebuild the baseline and transformed form at the same scope.
3. Prove the stated invariant over the permitted domain.
4. Apply language-level techniques only after the structural form is stable.
5. Recount the complete program, including any decoder or adaptation cost.

Patterns are not recipes that always shorten code. A negative comparison is
still useful when it establishes a break-even point or exposes an invalid
assumption.

Return to the [problem-solving map](../README.md), browse
[problem signatures](../problem-signatures.md), or study measured
[combinations and solution studies](../../combinations/README.md).

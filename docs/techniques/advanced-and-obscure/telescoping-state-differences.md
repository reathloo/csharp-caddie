# Telescope state transitions inside an aggregate

> **Level:** Expert · **Applicability:** Narrow Structural Fit · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric

When a loop repeatedly mutates one scalar but needs only the sum of each old-to-new difference, the intermediate terms cancel. A value-producing mutation can therefore expose the complete result directly to `Sum`.

## Baseline

```csharp
int f(int c,int[]a){var s=0;foreach(var b in a){var o=c;c^=b;s+=o-c;}return s;}
```

The loop preserves the previous state in `o`, applies one transition, and adds the difference between the old and new states.

## Golfed variant

```csharp
int f(int c,int[]a)=>a.Sum(b=>c-(c^=b));
```

C# evaluates the left operand of subtraction before the right operand. Each selector call therefore observes the current value of `c`, mutates `c` on the right, and returns one old-minus-new difference.

For states `c0,c1,...,cn`, the aggregate is

```text
(c0-c1)+(c1-c2)+...+(c(n-1)-cn)=c0-cn
```

Every intermediate state cancels. The selector simultaneously performs the transition and produces its contribution, so the explicit previous-state local and accumulator disappear.

## What makes the transformation useful

The identity alone would permit computing `c0-cn` after a normal loop. The C# shortening comes from three mechanisms intersecting:

- left-to-right operand evaluation exposes the old state;
- compound assignment performs the transition and returns the stored new state;
- `Sum` supplies both traversal and accumulation.

This can be especially strong when the final state is already produced by a short transition such as XOR, addition modulo a bounded base, or a narrow compound assignment.

## Constraints

- The state transition must occur exactly once per source element and in source order.
- The left operand must be evaluated before the mutation that produces the new state. Reversing the subtraction changes the sign.
- No other observer may require an intermediate state or the final mutated local after the aggregate.
- Every selector result and every partial `Sum<int>` result must fit in `int`; `Enumerable.Sum(IEnumerable<int>)` checks accumulation overflow.
- The source must have the same enumeration and exception behavior as the replaced loop.
- A captured state makes the selector impure. Parallel or reordered evaluation is outside the equivalence domain.

## Counterexamples

This expression does not telescope:

```csharp
a.Sum(b=>(c^=b)-c)
```

Both reads of `c` occur after the assignment, so every term is zero.

Computing only the final state also loses information when the loop needs another quantity that does not cancel, such as the largest intermediate value or the number of sign changes.

## Search procedure

1. Write one iteration as `old -> new`.
2. Check whether the required contribution is `old-new`, `new-old`, or another difference whose adjacent terms cancel.
3. Find an assignment expression that both performs the transition and returns `new`.
4. Compare a terminal aggregate with the explicit loop at complete scope.
5. Test empty input, one transition, repeated neutral transitions, overflow boundaries, and a sequence whose intermediate states differ even though its endpoints match.

## Combinations

- [Side-effect expression weaving](side-effect-expression-weaving.md) supplies the evaluation-order pattern.
- [Compound-assignment conversions](compound-assignment-conversions.md) can keep a narrow state type while returning the stored value.
- [LINQ terminal operators as loop shells](linq-terminal-operators-as-loop-shells.md) explains when `Sum` is a competitive traversal frame.
- [ASCII low-bit projections](ascii-low-bit-projections.md) can turn input characters into transition values without parsing.
- [State-role fusion](../../problem-solving/patterns/state-role-fusion.md) helps when the same scalar must serve as input character, transition state, and candidate score.

The complete [Nim autopsy](../../combinations/nim-telescoping-autopsy.md) combines all five mechanisms. Its selector starts from one candidate character, XOR-folds the whole position, and returns the candidate's removable amount as a telescoped difference.

## Verification

The exact Baseline and Golfed variant are registered in the central verification registry. They were compiled under C# 14 / .NET 10 and compared for initial states `0..15` across all 4-element arrays whose entries are `0..7`. Exit code, stdout, and stderr matched.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 79 | 79 |
| Golfed variant | function | 40 | 40 |
| Saving | function | 39 | 39 |

## Entry metadata

- **Entry title:** Telescope state transitions inside an aggregate
- **Status:** `tested`
- **Categories:** `advanced-and-obscure`, `algorithmic-transformations`, `collections-and-linq`
- **Mechanisms:** `telescoping-sum`, `evaluation-order`, `compound-assignment`, `aggregation`
- **Minimum C#:** 3.0
- **Minimum runtime:** .NET 3.5
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`, `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/>
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.sum>
  - [Nim solution provenance and platform sources](../../combinations/nim-telescoping-autopsy.md#autopsy-metadata)

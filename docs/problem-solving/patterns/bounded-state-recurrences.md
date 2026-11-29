# Compress history into bounded recurrence state

> **Level:** Advanced · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

A sequence implementation often stores every previous value even when the next
step depends on only a fixed-size suffix. Retaining only that suffix can remove
the collection, indexing, and a separate loop counter.

## Recognition signal

Consider this pattern when:

- the next value depends on the last `k` values for fixed small `k`;
- earlier values are not needed after their final use;
- only the final value or streamed sequence is observed;
- mutation order can be stated precisely.

## Baseline

This function computes Fibonacci values by storing the complete prefix.

```csharp
int F(int n){var a=new int[n+2];a[1]=1;for(int i=0;i<n;i++)a[i+2]=a[i]+a[i+1];return a[n];}
```

## Transformation

At the start of every iteration, keep only the current pair `(F(k),F(k+1))`.
The transition is:

```text
(a,b) → (b,a+b)
```

The remaining iteration count can be consumed directly, so a separate index is
unnecessary.

## Golfed variant

```csharp
int F(int n){int a=0,b=1;for(;n-->0;(a,b)=(b,a+b));return a;}
```

Tuple assignment evaluates the right side before assigning the left side. That
preserves the old `a` and `b` for both new values without a temporary.

## Invariant and equivalence domain

Before an iteration with `r` remaining steps, `a` is the Fibonacci value already
reached and `b` is its successor. The transition advances both by one position.
For non-negative `n`, returning `a` after consuming all steps matches the array
baseline.

Both examples use `int` and therefore share overflow behavior only while the
same additions occur in the same unchecked context. Changing the numeric type,
checked context, or requested domain requires a fresh comparison.

## Cost ledger

The transformed function removes:

- allocation and the `n+2` capacity expression;
- three indexed array accesses per recurrence step;
- the independent loop counter `i`.

It introduces a second scalar and tuple-assignment punctuation. For a recurrence
of larger fixed order, tuple syntax may stop winning against indexed storage.

## Counterexample

Negative `n` is outside the stated domain. The array baseline fails during array
creation for sufficiently negative values, while the transformed function can
return immediately. The two forms are not equivalent there.

## Combination routes

- Write the outgoing value before overwriting it.
- Store several narrow state components in one integer when extraction is cheap.
- Move the transition into a `for` iterator when the body becomes empty.
- Replace the recurrence entirely when a short closed form exists and preserves
  the required numeric semantics.
- For transformation groups, search for one separating witness whose value
  returns to its start only for the identity, instead of storing the full
  orientation or permutation.
- Relabel a small state space until its transition becomes a short arithmetic
  recurrence rather than a table.

## Related techniques

- [Functions and recursion](../../techniques/functions-lambdas-and-recursion/README.md)
- [Control flow and loops](../../techniques/control-flow-and-loops/README.md)
- [Tuple expression sequencing](../../techniques/advanced-and-obscure/tuple-expression-sequencing.md)
- [Streamed output](pass-fusion-and-streaming.md)
- [Algebraic state encodings](../../techniques/advanced-and-obscure/algebraic-state-encodings.md)

## Verification

Both functions were compiled with .NET SDK 10.0.400 and C# 14 and compared for
every `n` from `0` through `46`, the largest non-negative Fibonacci index whose
result fits in a signed 32-bit integer.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 91 | 91 |
| Golfed variant | function | 61 | 61 |
| Saving | function | 30 | 30 |

## Entry metadata

- **Entry title:** Compress history into bounded recurrence state
- **Status:** `tested`
- **Problem signatures:** `limited-history`, `sequence`, `final-value-only`
- **Categories:** `problem-solving`, `algorithmic-transformations`, `functions-lambdas-and-recursion`
- **Mechanisms:** `state-compression`, `recurrence`, `destructive-update`, `tuple-assignment`
- **Minimum C#:** 7.0
- **Minimum runtime:** .NET Framework 4.7 or compatible .NET
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/value-tuples>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements>

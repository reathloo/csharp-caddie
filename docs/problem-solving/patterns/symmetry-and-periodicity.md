# Reduce periodic and symmetric behavior

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

A lookup may repeat because its input first enters a cycle and then reflects
around a midpoint. Reducing the input to that canonical position can replace
the table with a short formula.

## Recognition signal

Consider this pattern when:

- outputs repeat with a fixed period;
- the values rise and fall symmetrically within each period;
- mirrored inputs share an output;
- a large domain collapses to a small canonical range.

## Baseline

For non-negative `n`, suppose the required sequence repeats
`0,1,2,3,2,1`.

```csharp
int F(int n)=>new[]{0,1,2,3,2,1}[n%6];
```

## Transformation

First reduce `n` to one six-step period. Its distance from the midpoint `3` is
`Abs(n%6-3)`. Subtracting that distance from the peak produces the triangular
wave.

## Golfed variant

```csharp
int F(int n)=>3-Math.Abs(n%6-3);
```

## Invariant and equivalence domain

For every non-negative integer, `n%6` lies in `0..5`. Reflecting its distance
around `3` yields exactly `0,1,2,3,2,1`, and periodic reduction repeats that
result for the complete non-negative domain.

The table and formula are different representations of the same six-value
behavior. The formula wins here because its constants and operators are cheaper
than array construction and indexing.

## Cost ledger

The transformed form removes six literals, five commas, array construction, and
indexing. It pays for `Math.Abs`, subtraction, and remainder. Shorter periods or
irregular tables may favor a string or packed integer instead.

## Counterexample

C# remainder keeps the sign of the left operand. For `n=-1`, `n%6` is `-1`, so
the formula returns `-1`; the array baseline attempts a negative index and
throws. Neither behavior is the intended triangular wave. Supporting negative
inputs requires normalization whose source cost must be counted.

## Combination routes

- Apply the period reduction before a packed lookup to shrink its table.
- Replace `Math.Abs` only when a shorter bounded identity preserves the domain.
- Exploit power-of-two periods with masks when negative inputs are excluded.
- Use symmetry to store only one half of a larger mapping.

## Related techniques

- [Arithmetic and numerics](../../techniques/arithmetic-and-numerics/README.md)
- [Numeric-domain abuse](../../techniques/advanced-and-obscure/numeric-domain-abuse.md)
- [Packed bitsets](../../techniques/advanced-and-obscure/packed-bitset-lookups.md)
- [Finite-domain behavior](finite-domain-behavior.md)

## Verification

Both functions were compiled with .NET SDK 10.0.400 and C# 14 and compared for
every non-negative input from `0` through `599`, covering one hundred complete
periods. Negative inputs were exercised separately as failure cases.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 38 | 38 |
| Golfed variant | function | 32 | 32 |
| Saving | function | 6 | 6 |

## Entry metadata

- **Entry title:** Reduce periodic and symmetric behavior
- **Status:** `tested`
- **Problem signatures:** `periodicity`, `symmetry`, `repeated-table`
- **Categories:** `problem-solving`, `algorithmic-transformations`, `arithmetic-and-numerics`
- **Mechanisms:** `modular-reduction`, `reflection`, `formula`, `domain-restriction`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/arithmetic-operators>
  - <https://learn.microsoft.com/dotnet/api/system.math.abs>

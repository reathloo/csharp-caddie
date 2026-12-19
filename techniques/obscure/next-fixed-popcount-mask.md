# Generate the next fixed-popcount mask

> **Level:** Expert · **Applicability:** Fixed-Size Subsets · **Risk:** Domain Sensitive · **Obscurity:** Obscure

When set bits represent selected elements, incrementing until the population
count matches again wastes source on a search loop. A bit-arithmetic successor
can move directly to the next larger mask with the same number of set bits.

## Recognition signal

Consider this technique when:

- an `n`-element subset is represented by an integer mask;
- every subset must contain exactly `k` elements;
- masks may be visited in increasing numeric order;
- `v` is positive and the next permutation fits the chosen signed type.

## Baseline

```csharp
int N(int v){for(int n=v+1;;n++)if(int.PopCount(n)==int.PopCount(v))return n;}
```

## Golfed variant

```csharp
int N(int v){var t=(v|v-1)+1;return t|(t&-t)/(v&-v)/2-1;}
```

## Transformation

`v|v-1` fills the low suffix through the least significant set bit. Adding one
then clears that suffix and moves its highest required bit left. The quotient
of the isolated low bits determines how many remaining ones must be packed at
the bottom of the result.

The transformation therefore performs three jobs without iteration:

1. move the rightmost movable `1` one position left;
2. count the displaced low `1` bits through a power-of-two ratio;
3. repack those bits into the smallest possible suffix.

## Why it works

For positive `v`, `v&-v` isolates its least significant set bit. After forming
`t=(v|v-1)+1`, `t&-t` isolates the next higher boundary. Their ratio is a power
of two whose exponent encodes the number of displaced suffix bits. Dividing by
two and subtracting one creates exactly that many low ones. OR combines the new
prefix and suffix.

## Constraints

- `v` must be positive; `v==0` makes `v&-v` zero and the division fails.
- The next same-popcount value must exist within the non-overflowing `int`
  domain used by the submission.
- The ordering is increasing numeric order, not Gray-code order.
- Checked overflow contexts can reject intermediate arithmetic near the sign
  bit even when unchecked code would wrap.
- The formula preserves population count, not a separate subset constraint
  such as adjacency or forbidden positions.

## Invariant and equivalence domain

For every `v` from `1` through `65534`, the result is the smallest integer
larger than `v` with `int.PopCount(result)==int.PopCount(v)`. That domain keeps
all intermediate and final values positive and within `int`.

## Cost ledger

The variant removes the incrementing loop, repeated population counts, branch,
and explicit return from the match. It introduces one local and two divisions.
Runtime cost is irrelevant to the byte comparison, but the divisions and
domain proof must remain part of the technique's correctness assessment.

## Counterexample

At `v==0`, the Baseline eventually returns `1`, while the Golfed variant divides
by zero. At masks near the signed high bit, the next mathematical permutation
may not fit a positive `int`; changing to `uint` alters both source cost and
overload behavior and must be measured separately.

## Combinations

- [Gray-code traversal](../foundations/gray-code-traversal.md) is preferable
  when changing only one selected element per step matters more than numeric
  order.
- [Primitive generic math](../advanced/primitive-generic-math.md) supplies the
  concise `int.PopCount` Baseline and can be shorter when only a test is needed.
- [Packed bitset lookups](../advanced/packed-bitset-lookups.md) can evaluate
  each generated subset through another mask.
- [Numeric-domain abuse](numeric-domain-abuse.md) documents the overflow and
  signed-shift boundaries that must not be hidden.

## Measurement summary

The exact functions are registered in the central verifier. Both variants were
compiled with C# 14 on .NET 10 and compared for every `v` from `1` through
`65534`.

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 78 | 78 |
| Golfed variant | function | 57 | 57 |
| Saving | function | 21 | 21 |

## Entry metadata

- **Entry title:** Generate the next fixed-popcount mask
- **Status:** `tested`
- **Categories:** `obscure`, `bitwise-operations`, `algorithmic-transformations`
- **Mechanisms:** `bit-permutation`, `fixed-popcount`, `least-significant-bit`, `subset-enumeration`
- **Minimum C#:** C# 14 for the shown `int.PopCount` Baseline
- **Minimum runtime:** .NET 10 for the shown `int.PopCount` Baseline
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** Function
- **Typical impact:** Structural
- **Sources:**
  - [Sean Anderson, “Compute the lexicographically next bit permutation”](https://graphics.stanford.edu/~seander/bithacks.html#NextBitPermutation)
  - [Microsoft `Int32.PopCount`](https://learn.microsoft.com/dotnet/api/system.int32.popcount)
  - [Microsoft C# bitwise and shift operators](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators)
